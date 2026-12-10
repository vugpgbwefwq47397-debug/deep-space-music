using System.Windows.Automation;
namespace DeepSpaceMusic;

// Read only. UI providers run on one background worker and never block the pipe.
public sealed class PlayerAccessibilityTimeline(string platform) : IDisposable {
    static readonly string[] qqBrands=["QQ音乐","QQ 音乐","QQMusic"];
    bool IsQq=>platform=="qq";
    string PlayerName=>IsQq?"QQ 音乐":"酷狗";
    internal sealed class Query(string title,string artist,string album) {
        public string Title=>title;
        public string Artist=>artist;
        public bool Matches(string name,string performer,string release)=>Title==name && Artist==performer && album==release;
    }
    sealed record Sample(Query Query,string Artist,ClockReading Clock);
    internal sealed record ClockReading(long Position,long Duration,long At,long Changed,bool ObservedMovement) {
        public static ClockReading Observe(long position,long duration,long now,ClockReading? previous) {
            if(previous==null || previous.Duration!=duration || now-previous.At>1500)
                return new(position,duration,now,now,false);
            long changed=position==previous.Position?previous.Changed:now;
            bool moved=previous.ObservedMovement && now-previous.Changed<=2200 ||
                position>previous.Position && position-previous.Position<=2000;
            return new(position,duration,now,changed,moved);
        }
    }
    sealed record Notice(Query Query,string Text,long At);
    sealed record Binding(AutomationElement First,AutomationElement? Second=null,bool Value=false) {
        public bool Read(out long position,out long duration) {
            string text=Value && First.TryGetCurrentPattern(ValuePattern.Pattern,out var value)?((ValuePattern)value).Current.Value:First.Current.Name;
            if(Second!=null)text+=" / "+Second.Current.Name;
            return KugouClock.Parse(text,out position,out duration);
        }
    }
    Query? requested;
    Sample? sample;
    Notice? notice;
    volatile bool stopped;
    bool started;
    public string Diagnostic {
        get {var q=Volatile.Read(ref requested);var n=Volatile.Read(ref notice);return q!=null && n?.Query==q?n.Text+(Environment.TickCount64-n.At>8000 && n.Text.StartsWith("正在")?"；客户端读取超过 8 秒，暂不滚动歌词。桥接仍可响应，可稍后重试。":""):"正在后台检测"+PlayerName+"播放时钟";}
    }
    void Notify(Query query,string text)=>Volatile.Write(ref notice,new(query,text,Environment.TickCount64));
    internal Query SelectTrack(string title,string artist,string album) {
        var current=Volatile.Read(ref requested);
        if(current!=null && current.Matches(title,artist,album))return current;
        var query=new Query(title,artist,album);
        Volatile.Write(ref requested,query);
        return query;
    }

    public bool TryApply(Snapshot state,string album="") {
        var query=SelectTrack(state.title,state.artist,album);
        if(!started){started=true;Task.Factory.StartNew(Worker,CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);}
        var value=Volatile.Read(ref sample);long now=Environment.TickCount64;
        if(value==null || value.Query!=query)return false;
        return ApplyClock(state,value.Clock,value.Artist,now,message=>Notify(query,message));
    }

    internal bool ApplyClock(Snapshot state,ClockReading clock,string artist,long now,Action<string> notify) {
        if(now<clock.At || now-clock.At>1500)return false;
        if(IsQq && state.playback is not ("playing" or "paused"))return false;
        if(state.playback=="playing" && (now-clock.Changed>2200 || IsQq && !clock.ObservedMovement)) {
            notify(now-clock.Changed<=2200?"正在确认 QQ 音乐播放栏的进度变化":PlayerName+"时钟未随播放更新，暂不滚动歌词。请确认使用普通主界面；无需反复重新匹配歌词。");
            return false;
        }
        if(IsQq && state.durationMs>0 && Math.Abs(state.durationMs-clock.Duration)>2000) {
            notify("QQ 音乐播放栏与系统媒体提供的时长不一致，暂不使用该进度。");
            return false;
        }
        long duration=IsQq && state.durationMs>0?state.durationMs:clock.Duration;
        long advance=state.playback=="playing"?Math.Clamp(now-clock.Changed,0,1000):0;
        state.positionMs=Math.Min(duration,clock.Position+advance);state.durationMs=duration;
        if(state.artist.Trim().Length==0)state.artist=artist;
        state.positionConfidence=platform+"_accessibility";return true;
    }
    static List<Binding> DiscoverKugou(AutomationElement root) {
        // Search shallow containers first, without entering playlist/web content.
        // KuGou's embedded pages can make a whole-window Descendants query take
        // minutes even though the native playback bar has only a few texts.
        var cache=new CacheRequest {TreeScope=TreeScope.Element};
        cache.Add(AutomationElement.NameProperty);cache.Add(AutomationElement.ControlTypeProperty);cache.Add(AutomationElement.BoundingRectangleProperty);
        using var active=cache.Activate();
        var queue=new Queue<(AutomationElement Element,int Depth)>();queue.Enqueue((root,0));
        AutomationElement? playbar=null;long deadline=Environment.TickCount64+8000;int visited=0;
        while(queue.Count>0 && visited<256 && Environment.TickCount64<deadline) {
            var (parent,depth)=queue.Dequeue();var children=parent.FindAll(TreeScope.Children,Condition.TrueCondition);
            var containers=new List<AutomationElement>();
            foreach(AutomationElement child in children) {
                visited++;var type=child.Cached.ControlType;string name=child.Cached.Name;
                if(type==ControlType.Slider && (name=="进度" || name=="播放进度" || name.Equals("progress",StringComparison.OrdinalIgnoreCase))) {playbar=parent;break;}
                if(depth<7 && (type==ControlType.Custom || type==ControlType.Pane || type==ControlType.Group || type==ControlType.Tab || type==ControlType.ToolBar))containers.Add(child);
            }
            if(playbar!=null)break;
            foreach(var container in containers.OrderByDescending(x=>x.Cached.BoundingRectangle.Top))queue.Enqueue((container,depth+1));
        }
        if(playbar==null)return new();
        var condition=new OrCondition(new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.Text),new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.Slider),new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.ProgressBar));
        var elements=playbar.FindAll(TreeScope.Descendants,condition);var found=new List<Binding>();var groups=new HashSet<string>();
        for(int i=0;i<Math.Min(elements.Count,512);i++) {
            var e=elements[i];
            string name=e.Cached.Name;
            if(KugouClock.Parse(name,out _,out _)){found.Add(new(e));continue;}
            if((name.Length==0 || e.Cached.ControlType!=ControlType.Text) && e.TryGetCurrentPattern(ValuePattern.Pattern,out var value) && KugouClock.Parse(((ValuePattern)value).Current.Value,out _,out _))found.Add(new(e,Value:true));
            // Some skins split the two times. Accept only two sibling clocks
            // grouped with a progress control, never unrelated playlist durations.
            if(!KugouClock.Part(name,out _))continue;
            var parent=TreeWalker.ControlViewWalker.GetParent(e);if(parent==null)continue;
            if(!groups.Add(string.Join(".",parent.GetRuntimeId())))continue;
            var children=parent.FindAll(TreeScope.Children,Condition.TrueCondition);
            if(children.Count>16)continue;
            bool progress=false;var times=new List<AutomationElement>();
            foreach(AutomationElement child in children) {
                var type=child.Current.ControlType;
                progress|=type==ControlType.Slider || type==ControlType.ProgressBar;
                if(type==ControlType.Text && KugouClock.Part(child.Current.Name,out _))times.Add(child);
            }
            if(progress && times.Count==2) {
                times=times.OrderBy(x=>x.Current.BoundingRectangle.Left).ToList();
                var binding=new Binding(times[0],times[1]);if(binding.Read(out _,out _))found.Add(binding);
            }
        }
        return found;
    }

    internal static bool QqWindowArtist(string window,string title,string artist,out string singer) =>
        KugouClock.WindowArtist(window,title,artist,qqBrands,out singer);

    bool WindowArtist(string window,Query query,out string singer) => IsQq
        ?QqWindowArtist(window,query.Title,query.Artist,out singer)
        :KugouClock.WindowArtist(window,query.Title,query.Artist,out singer);

    static List<Binding> DiscoverQq(AutomationElement root) {
        // QQ Music 22.5 exposes the two clocks as separate text nodes near
        // the bottom of its main window. Playlist durations are labelled.
        var frame=root.Current.BoundingRectangle;
        if(frame.IsEmpty || frame.Height<=0 || frame.Width<=0)return [];
        double playbarTop=frame.Bottom-Math.Min(180,frame.Height/3);
        var cache=new CacheRequest {TreeScope=TreeScope.Element};
        cache.Add(AutomationElement.NameProperty);
        cache.Add(AutomationElement.ControlTypeProperty);
        cache.Add(AutomationElement.BoundingRectangleProperty);
        using var active=cache.Activate();
        var queue=new Queue<(AutomationElement Element,int Depth)>();
        queue.Enqueue((root,0));
        var clocks=new List<AutomationElement>();
        long deadline=Environment.TickCount64+8000;
        int visited=0;
        while(queue.Count>0 && visited<512 && Environment.TickCount64<deadline) {
            var (parent,depth)=queue.Dequeue();
            foreach(AutomationElement child in parent.FindAll(TreeScope.Children,Condition.TrueCondition)) {
                if(++visited>512)return [];
                var type=child.Cached.ControlType;
                var bounds=child.Cached.BoundingRectangle;
                if(type==ControlType.Text && !bounds.IsEmpty && frame.Contains(bounds) &&
                    bounds.Top>=playbarTop && KugouClock.Part(child.Cached.Name,out _)) {
                    clocks.Add(child);
                } else if(depth<12 && (bounds.IsEmpty || bounds.Bottom>=playbarTop) &&
                    (type==ControlType.Custom || type==ControlType.Pane || type==ControlType.Group ||
                     type==ControlType.Document || type==ControlType.ToolBar || type==ControlType.Window)) {
                    queue.Enqueue((child,depth+1));
                }
            }
        }
        if(queue.Count>0 || clocks.Count!=2)return [];
        var pair=clocks.OrderBy(clock=>clock.Cached.BoundingRectangle.Left).ToArray();
        var first=pair[0].Cached.BoundingRectangle;var second=pair[1].Cached.BoundingRectangle;
        if(first.Right>second.Left || first.Top>=second.Bottom || second.Top>=first.Bottom)return [];
        var binding=new Binding(pair[0],pair[1]);
        return binding.Read(out _,out _)?[binding]:[];
    }

    void Worker() {
        Query? previousQuery=null;List<Binding>? bindings=null;IntPtr window=IntPtr.Zero;long nextDiscovery=0;string artist="";
        while(!stopped) {
            var query=Volatile.Read(ref requested);
            if(query!=null && query.Title.Trim().Length>0)try {
                if(query!=previousQuery){previousQuery=query;bindings=null;nextDiscovery=0;Volatile.Write(ref sample,null);}
                if(bindings==null && Environment.TickCount64>=nextDiscovery) {
                    nextDiscovery=Environment.TickCount64+3000;
                    Notify(query,"正在识别"+PlayerName+"播放窗口");
                    var candidates=new List<(IntPtr Handle,string Artist)>();
                    foreach(var p in PlayerWindows.Find(IsQq?"QQMusic.exe":"KuGou.exe"))
                        if(WindowArtist(p.Title,query,out string singer))candidates.Add((p.Handle,singer));
                    if(candidates.Count==1) {
                        window=candidates[0].Handle;artist=candidates[0].Artist;
                        Notify(query,"正在读取"+PlayerName+"无障碍播放时钟");
                        var root=AutomationElement.FromHandle(window);
                        bindings=IsQq?DiscoverQq(root):DiscoverKugou(root);
                        if(bindings.Count==0)bindings=null;
                        Notify(query,bindings==null?PlayerName+"窗口已匹配，但未读到播放时钟。请使用普通主界面；迷你模式可能不支持。":"已读取"+PlayerName+"播放时钟（秒级）");
                    } else Notify(query,candidates.Count>1?"多个"+PlayerName+"窗口匹配当前歌曲，暂不使用有歧义的进度。":"未找到与当前歌名、歌手一致的"+PlayerName+"窗口。请打开普通主界面播放歌曲；桥接不会主动调出客户端。");
                }
                if(bindings!=null) {
                    if(!WindowArtist(PlayerWindows.Title(window),query,out string currentArtist) || !MetadataMatch.Artists(artist,currentArtist))throw new InvalidOperationException();
                    var readings=new List<(long Position,long Duration)>();
                    foreach(var binding in bindings)if(binding.Read(out long pos,out long dur))readings.Add((pos,dur));
                    if(readings.Count==0)throw new InvalidOperationException();
                    if(IsQq && (!WindowArtist(PlayerWindows.Title(window),query,out currentArtist) || !MetadataMatch.Artists(artist,currentArtist)))throw new InvalidOperationException();
                    var reading=readings[0];
                    if(readings.Any(x=>!KugouClock.Same(reading,x))) {
                        Volatile.Write(ref sample,null);bindings=null;
                        Notify(query,PlayerName+"返回多个不同的播放时钟，暂不采用，避免歌词错位。");
                    } else {
                        long now=Environment.TickCount64;var previous=Volatile.Read(ref sample);
                        var clock=ClockReading.Observe(reading.Position,reading.Duration,now,previous?.Query==query?previous.Clock:null);
                        Volatile.Write(ref sample,new(query,artist,clock));
                    }
                }
            } catch(Exception e) when(e is ElementNotAvailableException or InvalidOperationException or System.Runtime.InteropServices.COMException or System.ComponentModel.Win32Exception or ArgumentException or UnauthorizedAccessException) {
                bindings=null;Volatile.Write(ref sample,null);
                Notify(query,PlayerName+"播放时钟暂不可访问（"+e.GetType().Name+"）。请使用普通主界面，并让游戏、桥接和客户端以相同权限运行。");
            }
            Thread.Sleep(250);
        }
    }
    public void Reset(){
        if(Interlocked.Exchange(ref requested,null)==null)return;
        Volatile.Write(ref sample,null);
        Volatile.Write(ref notice,null);
    }
    public void Dispose(){stopped=true;Reset();}
}
