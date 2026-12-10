using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
namespace DeepSpaceMusic;

// Elog byte substitution documented by dsh-pet-qqmusic (MIT).
// See THIRD-PARTY-LICENSES/dsh-pet-qqmusic.txt. Only playback events survive parsing.
public sealed class NetEaseTimeline {
    readonly string path;
    long offset,anchorTick,position;
    int pid;
    bool playing,anchored;
    string songId="";
    byte[] carry=[];
    DateTime creation;
    static readonly Regex header=new(@"^\[(\d+):\d+:\d{4}/\d{6}:(\d+):",RegexOptions.Compiled);
    static readonly Regex load=new("\\\"songId\\\"\\s*:\\s*\\\"?(\\d+)",RegexOptions.Compiled);
    static readonly Regex seek=new("\\\"setPlayingPosition\\\"\\s*,\\s*(-?\\d+(?:\\.\\d+)?)",RegexOptions.Compiled);
    static readonly Regex status=new("\\\"native[^\\\"]*state\\\"\\s*,\\s*(\\d+)",RegexOptions.Compiled);
    Task<Track?>? metadata;
    string metadataId="";
    long retryAt;
    Task<PlaybackEvent>? eventRead;
    PlaybackEvent lastEvent;
    public string VerifiedSongId {get;private set;}="";
    public string Diagnostic {get;private set;}="";
    public record Track(string Id,string Title,string Artist,long Duration,string[]? Aliases=null) {
        public bool Matches(Snapshot snapshot) => Duration>0 && MatchesTitle(Title,Aliases,snapshot.title) &&
            MetadataMatch.Artists(Artist,snapshot.artist) &&
            (snapshot.durationMs<=0 || Math.Abs(snapshot.durationMs-Duration)<=2000);
    }
    readonly record struct PlaybackEvent(string Id,long Position,bool Playing,bool Anchored,long ReadAt);
    public NetEaseTimeline(string? file=null) {path=file??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NetEase","CloudMusic","cloudmusic.elog");}
    public static byte DecodeByte(byte value) {
        int high=value>>4,low=value&15;
        return (byte)(((high^((low+8)%16))*16+(value>>6)*4+((~high)&3))&255);
    }
    void Reset() {songId="";pid=0;position=0;playing=anchored=false;carry=[];}
    public void IngestLine(string line,long nowTick,ISet<int> livePids) {
        var h=header.Match(line);
        if(!h.Success || !int.TryParse(h.Groups[1].Value,out int eventPid) || !livePids.Contains(eventPid) || !long.TryParse(h.Groups[2].Value,out long tick))return;
        // The client logs GetTickCount; map its 32-bit rollover to the current boot.
        if(tick<uint.MaxValue && nowTick>uint.MaxValue)tick+=(nowTick/(1L<<32))*(1L<<32);
        if(tick>nowTick+2000)tick-=1L<<32;
        if(nowTick-tick>12*60*60*1000L || tick>nowTick+2000)return;
        // Log writes from different client threads can arrive out of order.
        // A late load event must not erase a newer playback/seek anchor.
        if(songId.Length>0 && tick<anchorTick)return;
        if(line.Contains("\"native",StringComparison.Ordinal) && line.Contains("load",StringComparison.Ordinal)) {
            var id=load.Match(line);
            if(id.Success && id.Groups[1].Length<=20) {songId=id.Groups[1].Value;pid=eventPid;position=0;anchorTick=tick;playing=false;anchored=false;}
            return;
        }
        if(songId.Length==0 || pid!=eventPid || tick<anchorTick)return;
        var move=seek.Match(line);
        if(move.Success && double.TryParse(move.Groups[1].Value,NumberStyles.Float,CultureInfo.InvariantCulture,out double seconds) && double.IsFinite(seconds) && seconds>=0 && seconds<=86400) {
            position=(long)(seconds*1000);anchorTick=tick;anchored=true;return;
        }
        var state=status.Match(line);
        if(state.Success && (state.Groups[1].Value=="1" || state.Groups[1].Value=="2")) {
            if(playing)position+=Math.Max(0,tick-anchorTick);
            playing=state.Groups[1].Value=="1";anchorTick=tick;anchored=true;
        } else if(state.Success) {
            if(playing)position+=Math.Max(0,tick-anchorTick);
            playing=anchored=false;anchorTick=tick;
        }
    }
    void Refresh() {
        try {
            var info=new FileInfo(path);if(!info.Exists){offset=0;Reset();return;}
            bool reset=info.Length<offset || creation!=info.CreationTimeUtc;
            if(reset){offset=0;Reset();creation=info.CreationTimeUtc;}
            if(info.Length==offset)return;
            using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
            const int limit=4*1024*1024;
            bool skip=info.Length-offset>limit;
            if(skip){offset=info.Length-limit;Reset();}
            stream.Position=offset;
            byte[] bytes=new byte[(int)Math.Min(limit,stream.Length-offset)];
            int read=stream.Read(bytes,0,bytes.Length);offset+=read;
            byte[] joined=new byte[carry.Length+read];carry.CopyTo(joined,0);Array.Copy(bytes,0,joined,carry.Length,read);
            var live=new HashSet<int>();foreach(var p in Process.GetProcessesByName("cloudmusic"))using(p)live.Add(p.Id);
            int start=0;
            for(int i=0;i<joined.Length;i++)if(DecodeByte(joined[i])==10) {
                if(!skip) {
                    // Decode one bounded line; never save or emit raw log content.
                    if(i-start<=65536) {byte[] decoded=new byte[i-start];for(int n=start;n<i;n++)decoded[n-start]=DecodeByte(joined[n]);IngestLine(Encoding.UTF8.GetString(decoded),Environment.TickCount64,live);}
                } else skip=false;
                start=i+1;
            }
            carry=joined.Length-start<=65536?joined[start..]:[];
        } catch(IOException) {Reset();offset=0;} catch(UnauthorizedAccessException) {Reset();offset=0;}
    }
    public (string Id,long Position,bool Playing,bool Anchored) ReadEvents() {
        Refresh();
        if(pid!=0)try {using var process=Process.GetProcessById(pid);if(!process.ProcessName.Equals("cloudmusic",StringComparison.OrdinalIgnoreCase))Reset();}catch(ArgumentException){Reset();}
        return StateAt(Environment.TickCount64);
    }
    public (string Id,long Position,bool Playing,bool Anchored) StateAt(long tick)=>(songId,Math.Max(0,position+(playing?Math.Max(0,tick-anchorTick):0)),playing,anchored);
    public bool TryApply(Snapshot snapshot) {
        VerifiedSongId="";Diagnostic="";
        long now=Environment.TickCount64;
        if(eventRead?.IsCompleted==true) {
            lastEvent=eventRead.IsCompletedSuccessfully?eventRead.Result:default;
            _=eventRead.Exception;
            eventRead=null;
        }
        if(eventRead==null && (lastEvent.ReadAt==0 || now-lastEvent.ReadAt>=400))eventRead=Task.Run(()=>{
            var value=ReadEvents();
            return new PlaybackEvent(value.Id,value.Position,value.Playing,value.Anchored,Environment.TickCount64);
        });
        var ev=lastEvent;
        if(ev.Id==null || now-ev.ReadAt>2000) {Diagnostic="正在后台读取网易云播放事件";return false;}
        if(ev.Id.Length==0) {Diagnostic="未读到网易云当前歌曲事件，请在客户端播放或拖动进度一次";return false;}
        if(metadata?.IsFaulted==true)_=metadata.Exception;
        if(metadataId!=ev.Id || metadata==null || (metadata.IsCompleted && (!metadata.IsCompletedSuccessfully || metadata.Result==null) && Environment.TickCount64>=retryAt)) {
            metadataId=ev.Id;metadata=LoadTrack(ev.Id);retryAt=Environment.TickCount64+20000;
        }
        var track=metadata.IsCompletedSuccessfully?metadata.Result:null;
        if(track==null) {Diagnostic=metadata.IsCompleted?"网易云歌曲信息获取失败，将自动重试":"正在校验网易云当前歌曲";return false;}
        if(!track.Matches(snapshot)) {Diagnostic="网易云事件与系统媒体歌曲不一致，请切换或重新播放当前歌曲";return false;}
        VerifiedSongId=track.Id;
        if(snapshot.durationMs<=0)snapshot.durationMs=track.Duration;
        if(snapshot.positionConfidence!="unavailable")return true;
        if(!ev.Anchored || ev.Playing!=(snapshot.playback=="playing") || ev.Position>track.Duration+1500) {Diagnostic="等待网易云播放进度，请在客户端播放或拖动进度一次";return false;}
        long advance=ev.Playing?Math.Clamp(now-ev.ReadAt,0,500):0;
        snapshot.positionMs=Math.Clamp(ev.Position+advance,0,track.Duration);snapshot.durationMs=track.Duration;snapshot.positionConfidence="netease_log";return true;
    }
    static async Task<Track?> LoadTrack(string id) {
        try {
            // Public song metadata only, with no cookies, login or signed audio URL.
            string uri="https://music.163.com/api/song/detail/?id="+id+"&ids=%5B"+id+"%5D";
            using var json=await LyricsHttp.Read(uri);return ParseTrack(json.RootElement,id);
        } catch(Exception e) when(e is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException) {return null;}
    }
    public static Track? ParseTrack(JsonElement root,string id) {
        if(!root.TryGetProperty("songs",out var songs) || songs.ValueKind!=JsonValueKind.Array || songs.GetArrayLength()!=1)return null;
        var song=songs[0];
        if(!song.TryGetProperty("id",out var identifier) || identifier.ToString()!=id || !song.TryGetProperty("name",out var name) || name.ValueKind!=JsonValueKind.String || !song.TryGetProperty("duration",out var duration) || duration.ValueKind!=JsonValueKind.Number || !duration.TryGetInt64(out long ms) || ms<=0 || ms>86400000 || !song.TryGetProperty("artists",out var artists) || artists.ValueKind!=JsonValueKind.Array)return null;
        var names=new List<string>();foreach(var artist in artists.EnumerateArray()) {if(artist.ValueKind!=JsonValueKind.Object || !artist.TryGetProperty("name",out var singer) || singer.ValueKind!=JsonValueKind.String)return null;names.Add(singer.GetString()??"");}
        return new(id,name.GetString()??"",string.Join("/",names),ms,ReadTitleAliases(song));
    }
    public static string[] ReadTitleAliases(JsonElement song) {
        // Only provider-declared translated titles for this same recording.
        var titles=new List<string>();
        foreach(string key in new[]{"transNames","transName","tns"}) {
            if(!song.TryGetProperty(key,out var node))continue;
            if(node.ValueKind==JsonValueKind.String) titles.Add(node.GetString()??"");
            if(node.ValueKind==JsonValueKind.Array)foreach(var entry in node.EnumerateArray())
                if(entry.ValueKind==JsonValueKind.String)titles.Add(entry.GetString()??"");
        }
        return titles.Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
    }
    public static bool MatchesTitle(string primary,string[]? translated,string display) {
        if(string.IsNullOrWhiteSpace(primary) || string.IsNullOrWhiteSpace(display))return false;
        return MetadataMatch.Title(primary,display) || (translated?.Any(title=>
            MetadataMatch.Title(title,display) || MetadataMatch.Title(primary+" ("+title+")",display) ||
            MetadataMatch.Title(title+" ("+primary+")",display))??false);
    }
}
