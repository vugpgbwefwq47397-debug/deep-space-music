using System;
namespace DeepSpaceMusic;

public static class PlaybackPresentation {
    public static bool CanShowOverlay(bool bound,bool cassetteFree,bool inShop,bool enabled,float opacity)=>
        inShop && (bound || cassetteFree) && enabled && VisualOpacity.Lyrics(opacity)>0;
    public static string OverlayHint(bool bound,bool cassetteFree,bool inShop,bool enabled,float opacity,bool ready) {
        if(!inShop)return "浮层：进入存档后显示";
        if(!ready)return "浮层：正在加载，请稍候";
        if(!enabled)return "浮层：字幕已关闭，可点「歌词恢复可见」";
        if(VisualOpacity.Lyrics(opacity)<=0)return "浮层：歌词不透明度为 0%，可点「歌词恢复可见」";
        if(!bound && !cassetteFree)return "浮层：磁带机未选中云音乐磁带，可开启「不插磁带也显示」";
        return "浮层：已启用";
    }
    public static double VisibleCoordinate(double value,double viewport,double before,double after) {
        if(double.IsNaN(value) || double.IsInfinity(value))value=0;
        double min=-viewport/2+before,max=viewport/2-after;
        return min>max?0:Math.Max(min,Math.Min(max,value));
    }
    public static bool NeedsReconnect(Snapshot s,string selected,bool enabled,bool autoReconnect)=>
        enabled && autoReconnect && MusicPlatforms.IsSupported(selected) && (s.bridge=="offline" || s.platform!=selected || !s.connectionEnabled);
    public static bool NeedsDisconnect(Snapshot s,bool enabled)=>
        !enabled && s.bridge=="ready" && s.connectionEnabled && MusicPlatforms.IsSupported(s.platform);
    public static bool HasSelectedMedia(Snapshot s,string selected,bool enabled)=>
        enabled && s.connected && s.platform==selected;
    public static string CurrentText(Snapshot s) {
        if(s.current.Length>0 || s.currentStartMs!=-1)return s.current;
        if(s.title.Length==0 || s.artist.Length==0)return s.title;
        return s.title+" — "+s.artist;
    }
    public static float Reveal(bool playing,bool reducedMotion,float elapsed,int durationMs) =>
        !playing || reducedMotion || durationMs<=0?1:(float)Math.Max(0,Math.Min(1,elapsed/(durationMs/1000f)));
    public static string LyricsStatus(Snapshot s) {
        if(s.positionConfidence=="unavailable" && s.lyricsState=="matched")return "等待播放进度";
        switch(s.lyricsState) {
            case "matched":return "歌词已同步";
            case "no_matching_lyrics":return "暂无匹配歌词，显示歌名";
            case "lyrics_lookup_failed":return "歌词获取失败，可在工具中重试";
            case "timeline_unreliable":return "歌词已匹配，等待可靠播放进度";
            case "waiting_for_metadata":return "等待完整歌曲信息";
            case "loading_lrclib":return "正在匹配歌词";
            default:return "等待歌词";
        }
    }
    public static string Status(Snapshot s,bool enabled=true,string selected="") {
        if(s.bridge=="offline")return "桥接未连接\n请启动 MusicBridge";
        if(!enabled)return "已断开音乐来源\n可在连接与工具重新连接";
        if(selected.Length>0 && s.platform!=selected)return "等待所选音乐来源\n请打开连接与工具";
        if(!s.connected)return s.platform=="local"?"本地音乐尚未就绪\n请选择音乐文件夹并连接":"未连接音乐客户端\n请打开连接与工具";
        if(s.playback=="error")return s.title+"\n音频加载失败，可切歌或查看工具页";
        if(s.playback=="opening")return s.title+"\n正在读取本地音频";
        string playback=s.playback=="playing"?"正在播放":s.playback=="paused"?"已暂停":s.playback=="stopped"?"已停止":"等待播放";
        return s.title+" — "+s.artist+"\n"+playback+" · "+LyricsStatus(s);
    }
    public static string Details(Snapshot s,string overlay="") {
        if(s.error.Length>0)return s.error;
        if(s.bridge=="offline")return "请下载并独立运行 MusicBridge；只订阅工坊、开启 SMTC 还不能连接本地桥接。";
        if(!s.connected)return s.platform=="local"?"选择本地音乐文件夹；支持未加密音频及同名 UTF-8 LRC，不需要 SMTC。":"本地桥接已连接；请先在音乐客户端播放歌曲，再选择平台并连接。";
        string info="桥接 "+(s.bridgeVersion.Length>0?s.bridgeVersion:"旧版")+" · "+LyricsStatus(s);
        if(s.platform=="kugou" && Version.TryParse(s.bridgeVersion,out var version) && version.CompareTo(new Version(0,2,5))<0)
            info="旧桥接缺少酷狗时钟修复：请关闭旧 MusicBridge，完整下载并运行新版；只更新工坊不够。\n"+info;
        string position=s.positionConfidence=="qq_accessibility"?"QQ 播放栏（秒级）":s.positionConfidence=="unavailable"?"未提供":s.positionConfidence;
        info+="\n进度："+position+" · 时长 "+s.durationMs/1000+" 秒";
        if(s.lyricsSource.Length>0)info+=" · 来源 "+s.lyricsSource+" / "+s.lyricLineCount+" 行";
        if(overlay.Length>0)info+="\n"+overlay;
        if(s.positionConfidence=="unavailable")info+="\n"+TimelineHint(s);
        if(s.lyricsDetail.Length>0)info+="\n"+s.lyricsDetail;
        else if(s.lyricsState=="no_matching_lyrics")info+="\n各来源暂无该录音的匹配时间轴，可自备 LRC，或点击重新匹配歌词。";
        return info;
    }
    static string TimelineHint(Snapshot s) {
        if(s.timelineDetail.Length>0)return s.timelineDetail;
        if(s.platform=="qq") {
            if(!Version.TryParse(s.bridgeVersion,out var version) || version.CompareTo(new Version(0,2,10))<0)
                return "QQ 音乐未上报进度。请换用独立的 MusicBridge 0.2.10 或更新版，再在 QQ 音乐普通主界面播放。";
            return "请在 QQ 音乐普通主界面播放，等待桥接读取播放栏。";
        }
        if(s.platform=="kugou")return "酷狗未提供可靠进度。请使用普通主界面；当前皮肤或迷你模式可能不支持，反复拖进度或匹配歌词无法补出时钟。";
        return "请在客户端播放或拖动进度一次；尚无可靠进度时只显示歌名。";
    }
    public static Snapshot Normalize(Snapshot s) {
        if(s==null || s.protocolVersion!=1)throw new InvalidOperationException("桥接返回了无效状态或协议版本");
        s.bridge=s.bridge??"offline";s.platform=s.platform??"";s.playback=s.playback??"unknown";
        s.error=s.error??"";s.result=s.result??"";s.title=s.title??"";s.artist=s.artist??"";
        s.trackId=s.trackId??"";s.sourceApp=s.sourceApp??"";s.current=s.current??"";s.next=s.next??"";
        s.positionConfidence=s.positionConfidence??"unavailable";s.lyricsState=s.lyricsState??"unavailable";
        s.bridgeVersion=s.bridgeVersion??"";s.lyricsSource=s.lyricsSource??"";s.lyricsDetail=s.lyricsDetail??"";s.timelineDetail=s.timelineDetail??"";
        return s;
    }
}
