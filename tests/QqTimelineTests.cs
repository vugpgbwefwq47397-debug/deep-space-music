using DeepSpaceMusic;
using ClockReading = DeepSpaceMusic.PlayerAccessibilityTimeline.ClockReading;

static class QqTimelineTests {
    public static void Run(Action<bool,string> check) {
        check(PlayerAccessibilityTimeline.QqWindowArtist("悟空 - 戴荃   ","悟空","戴荃",out _),
            "QQ Music 22.5 main-window title identifies the current track");
        check(PlayerAccessibilityTimeline.QqWindowArtist("雨终曲 - 宋雨琦（YUQI）（우기） - QQ音乐",
            "雨终曲","宋雨琦 (YUQI) (우기)",out _),
            "mixed-script QQ Music artist and full-width forms identify the same track");
        check(MetadataMatch.Artists("宋雨琦 (YUQI) (우기)","宋雨琦 (YUQI)") &&
            !MetadataMatch.Artists("宋雨琦 (YUQI) (우기) / 林俊杰","宋雨琦 (YUQI)") &&
            !MetadataMatch.Artists("Song Artist (UK)","Song Artist"),
            "verified catalog alias preserves other artists and unrelated artist qualifiers");
        check(!PlayerAccessibilityTimeline.QqWindowArtist("雨终曲 (Live) - 宋雨琦","雨终曲","宋雨琦",out _) &&
            !PlayerAccessibilityTimeline.QqWindowArtist("雨终曲 - 其他歌手","雨终曲","宋雨琦",out _) &&
            !PlayerAccessibilityTimeline.QqWindowArtist("QQ音乐","雨终曲","宋雨琦",out _),
            "unrelated recordings, artists and generic QQ windows cannot supply timing");

        using var timeline=new PlayerAccessibilityTimeline("qq");
        var original=timeline.SelectTrack("茉莉雨","林俊杰","原版专辑");
        check(ReferenceEquals(original,timeline.SelectTrack("茉莉雨","林俊杰","原版专辑")),
            "stable QQ metadata retains the active clock request");
        var otherAlbum=timeline.SelectTrack("茉莉雨","林俊杰","另一张专辑");
        check(!ReferenceEquals(original,otherAlbum) &&
            !ReferenceEquals(original,timeline.SelectTrack("茉莉雨","林俊杰","原版专辑")),
            "a rapid recording switch back to the original track cannot reuse an earlier clock request");
        var beforeReset=timeline.SelectTrack("茉莉雨","林俊杰","原版专辑");
        timeline.Reset();
        check(!ReferenceEquals(beforeReset,timeline.SelectTrack("茉莉雨","林俊杰","原版专辑")),
            "reconnecting the same QQ track starts a fresh clock request");
        var state=new Snapshot {connected=true,platform="qq",bridgeVersion="0.2.7",title="茉莉雨",artist="林俊杰",playback="playing"};
        check(PlaybackPresentation.Details(state).Contains("MusicBridge 0.2.10"),
            "older QQ bridge with unavailable clock shows the bridge upgrade hint");
        var first=ClockReading.Observe(0,230000,1000,null);
        check(!timeline.ApplyClock(state,first,"林俊杰",1000,_=>{}) && state.durationMs==0 && state.positionConfidence=="unavailable",
            "a single zero-second playing sample does not start a fabricated clock");
        var moving=ClockReading.Observe(1000,230000,2000,first);
        check(timeline.ApplyClock(state,moving,"林俊杰",2200,_=>{}) && state.positionMs==1200 && state.durationMs==230000 &&
            state.positionConfidence=="qq_accessibility","verified moving QQ playback bar supplies both missing fields");
        long searchedDuration=-1;
        var lyrics=new AutomaticLyrics(new EmptyLyrics(),(_,_,duration)=> {
            searchedDuration=duration;
            return Task.FromResult(new List<LyricLine> {new(1000,"回归测试")});
        }) {Platform="qq"};
        var lines=lyrics.Get(state.title,state.artist,state.durationMs);
        check(searchedDuration==230000 && Lrc.Find(lines,state.positionMs)==0 &&
            PlaybackPresentation.Details(state).Contains("QQ 播放栏（秒级）"),
            "recovered QQ duration enables strict matching and the observed progress selects a lyric");
        var seek=ClockReading.Observe(42000,230000,2450,moving);
        check(timeline.ApplyClock(state,seek,"林俊杰",2450,_=>{}) && state.positionMs==42000,
            "QQ fallback follows a seek after observing normal playback");
        state.playback="paused";
        check(timeline.ApplyClock(state,seek,"林俊杰",2700,_=>{}) && state.positionMs==42000,
            "QQ fallback holds the reported position during pause");
        state.playback="playing";
        var frozen=ClockReading.Observe(42000,230000,4875,ClockReading.Observe(42000,230000,3650,seek));
        check(!timeline.ApplyClock(state,frozen,"林俊杰",4875,_=>{}) &&
            !timeline.ApplyClock(state,seek,"林俊杰",4100,_=>{}),
            "frozen or stale QQ clock cannot continue synchronizing lyrics");
        var jumpAfterStall=ClockReading.Observe(97000,230000,5100,frozen);
        check(!timeline.ApplyClock(state,jumpAfterStall,"林俊杰",5100,_=>{}),
            "a large jump from a stalled playback bar does not count as advancing playback");
        var resumed=ClockReading.Observe(98000,230000,6100,jumpAfterStall);
        check(timeline.ApplyClock(state,resumed,"林俊杰",6100,_=>{}) && state.positionMs==98000,
            "actual progress after a stalled seek restores synchronization");
        state.durationMs=196000;
        check(!timeline.ApplyClock(state,moving,"林俊杰",2200,_=>{}),
            "QQ playback bar cannot override a conflicting SMTC recording duration");
        var changedRecording=ClockReading.Observe(1000,196000,2300,moving);
        check(!timeline.ApplyClock(state,changedRecording,"林俊杰",2300,_=>{}),
            "duration changes clear movement confirmation before using the new recording");
    }

    sealed class EmptyLyrics : ILyricsProvider {
        public List<LyricLine> Get(string title,string artist,long durationMs)=>[];
    }
}
