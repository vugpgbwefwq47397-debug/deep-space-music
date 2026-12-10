# Probably Stolen: Immersive Lyrics / 深空当铺沉浸歌词

## 0.2.10 QQ 音乐进度修复

如果 QQ 音乐已连接，但工具页显示进度未提供或时长 0 秒，请换用本包内独立的 MusicBridge 0.2.10，并在 QQ 音乐普通主界面播放。系统媒体时间轴缺失时，桥接会在后台读取与当前歌曲一致的播放栏，核对时长后继续匹配歌词。进度来源会显示为「QQ 播放栏（秒级）」。只订阅或更新工坊无法更新独立桥接。

工坊用户下载独立桥接包，手动安装用户下载包含 Mod 和桥接的 Windows 完整包。

## 0.2.9 修复

- 本地文件丢失或损坏时清除上一首的歌词和进度，可以用磁带机切到下一首。重新匹配歌词时保留音频错误提示。
- 桥接离线时点击「断开」，恢复后会继续执行断开。字幕只读取当前选择且已连接的来源。
- 单个歌词来源出错时继续等待其他来源。LRC 的空白时间点会清除当前行，保留间奏留白。

本版本请同时更新 Mod 和独立 MusicBridge。

## 0.2.8 修复

- 显示歌词的状态现在包含浮层是否可见。进入存档后，如果不想依赖磁带机，打开字幕页的 **不插磁带也显示**。若曾把歌词移到屏幕外、关掉字幕或调成全透明，点击 **歌词恢复可见**。磁带机控制仍需选中云音乐磁带。
- “打开客户端选歌”无需先建立媒体连接。点击按钮可打开对应客户端，在客户端内换歌。本地模式点击 **选择音乐文件夹** 可直接打开文件夹选择框。
- 网易云原文和目录提供的译名可以匹配同一首歌，同时核对完整歌手和已有时长。仍需找到对应录音的时间歌词和可靠的播放时钟。
- 本版本的 Mod 和独立 MusicBridge 需要一起更新。下面的下载链接指向上一版已发布文件。


## 0.2.7 歌曲匹配修复

兼容尾部 Explicit 内容评级、feat./featuring/ft. 多人署名和中文艺人简繁差异。检索后仍核对全部歌手、原有2秒时长容差，保留 Clean、Radio Edit、Live、混音等版本标识；未标评级的候选不等于已确认其 Explicit 状态。酷狗窗口身份匹配同步改进。旧桥接显示明确升级提示，请先退出旧 MusicBridge，再完整解压并运行新版；工坊不能更新独立桥接。

按公开候选元数据在线取词：Everywhere We Go 84行、Wasted 90行、STAY 58行、Baby 70/100行、I Really Want to Stay at Your House 66行。反馈者当前桥接和实际进度未知，以上不代表其电脑滚动已实测。截图中 Moves Like Jagger 的 Soul 版本名不完整，仍待确认，不能用普通版时间轴代替。

## 本地文件夹音乐与音频要求

F9 / F10 → 连接与工具 → 音乐来源选择“本地文件夹音乐”，再在字幕页或双击磁带的页面点击“选择音乐文件夹”。0.2.8 会同时建立本地连接；0.2.7 需先点击“连接”。仅此操作打开系统文件夹选择框；正常同步在后台进行。桥接直接播放，使用磁带机播放／暂停、上下首、停止；播完按文件名排序循环，最多载入当前层 5000 首，不扫描子文件夹。记住上次文件夹，恢复时保持暂停。仍需独立运行 MusicBridge，无需音乐客户端或 SMTC。

- 扫描 MP3、WAV、FLAC、M4A、AAC、WMA。推荐普通 MP3 或 PCM WAV；其他格式取决于 Windows 媒体组件／解码器，扩展名正确不保证内部编码可解码。Windows N 版可能需要官方媒体功能包。不会自动安装解码器。
- 必须使用完整、未加密、可读取的音频。网易云 NCM、酷狗 KGM/KGG、QQ QMC 等加密下载、DRM 和快捷方式不支持；不能仅改扩展名。
- 同目录放同名 UTF-8 时间歌词，例如 `歌曲.mp3` 对应 `歌曲.lrc`，格式如 `[00:12.50]歌词`。LRC 不超过 2 MB；修改后点“重新匹配歌词”。本地模式只读取同名 LRC，不向线上歌词服务发送本地文件信息。没有有效 LRC 时显示歌名；优先使用音频标签的标题／歌手，无标签时使用文件名。

F9 / F10 的字幕样式里可调“歌词不透明度”（0%–100%，保留原 88% 档）和“面板不透明度”（20%–100%，含面板文字）。100% 为完全不透明；面板不能设为 0%，修改立即应用并自动保存。


Pixel lyrics and desktop music controls for **Probably Stolen**. Windows x64 · **v0.2.10 Preview**.

**[Download v0.2.10 / 下载预览版](https://github.com/vugpgbwefwq47397-debug/deep-space-music/releases/tag/v0.2.10)** · [Windows ZIP](https://github.com/vugpgbwefwq47397-debug/deep-space-music/releases/download/v0.2.10/DeepSpaceMusic-v0.2.10-win-x64.zip) · [SHA-256 checksums](https://github.com/vugpgbwefwq47397-debug/deep-space-music/releases/download/v0.2.10/SHA256SUMS.txt)

**[Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3834309955)** installs the game mod. Download the Windows ZIP above for the required external MusicBridge, and keep it outside Mods.

Use the original cassette player to control your desktop music client. Display draggable, synchronized lyrics with a static mode and 10 continuous pixel effects. The F9/F10 panel uses the game's machinery style; settings apply immediately and save automatically.

v0.2.5 repairs the reproduced KuGou missing-timeline issue by reading the native playback bar in the background. Reloading lyrics now gives explicit feedback and preserves a working clock. Update both the game mod and the external MusicBridge to 0.2.5. The local standard-client test recovered real timing and 67 timed lines for “Always Online”; unknown versions, skins and mini modes are not guaranteed.

v0.2.4 adds **静态 / Static** to the effect selector. It applies immediately, updates lyric lines without animation and saves automatically. Dragging, size, colour and timing remain configurable. MusicBridge is unchanged; existing v0.2.2 bridge users only need the new game mod.

v0.2.3 fixes silent cassette claims: load a save first; the claim result explains delivery, inventory space or errors. MusicBridge remains the compatible v0.2.2 binary, so existing v0.2.2 bridge users only need the updated game mod.

## 简介

在《深空当铺》原版磁带机中放入云音乐磁带，即可控制桌面音乐客户端，并显示可拖动的双行像素歌词。支持静态模式、10 种持续动效、6 档字号和 6 种颜色，所有设置即时应用。默认浮现 150 ms，歌词提前 100 ms。

## Requirements / 运行要求

- Windows x64 and a legitimate installation of Probably Stolen. Tested with game **1.00-REV6**, mod API **0.46D**, Steam build **26337366**.
- For desktop-client sources: QQ Music, NetEase Cloud Music or KuGou with Windows system media controls enabled. Local-folder mode uses the bridge player and requires no client or SMTC. Tested desktop versions: QQ 22.05, NetEase 3.1.42.205594 and KuGou 20.1.61.28014. Start a song before connecting.
- Run the included **MusicBridge** separately. Double-click `Start-MusicBridge.cmd` after extracting the entire ZIP. Its Windows x64 .NET runtime is bundled; installing the .NET SDK is unnecessary for players.

## Install / 安装

1. Exit the game. Extract the download. Copy **`Mods/DeepSpaceMusic`** into the game's **`Mods`** folder.
2. Keep **`MusicBridge` outside the game's Mods folder**, then run `MusicBridge/MusicBridge.exe` and leave it running.
3. In the game's Mods menu, enable Probably Stolen: Immersive Lyrics, review the game's permission prompts yourself, then restart the game.
4. Open your official music client, sign in normally, and play a song. Press **F9 (or F10) → 连接与工具**, then select your platform; it connects immediately.
5. Load your save, use **领取云音乐磁带** in the tools page, and place the cassette in the original cassette player's playback compartment.

只将 `Mods/DeepSpaceMusic` 放入游戏 Mods，不要将桥接、ZIP 或源码放进去。首次连接请手动选平台。双击云音乐磁带后，点击选歌按钮才会调出所选客户端；平时的歌词同步不会抢焦点。


## Workshop users / 工坊用户先看这里

Subscribe to the Workshop mod, then download the **[MusicBridge-only ZIP](https://github.com/vugpgbwefwq47397-debug/deep-space-music/releases/download/v0.2.10/MusicBridge-v0.2.10-win-x64.zip)**. Extract the entire ZIP outside Mods and double-click **Start-MusicBridge.cmd**. Keep its window open until you finish playing. The bridge-only ZIP contains no second game mod, avoiding duplicate installations.

**SMTC 正常不等于本地桥接已经启动。** 订阅工坊后仍需下载、完整解压独立桥接包，双击 `Start-MusicBridge.cmd` 并保持窗口开启。看到“本地管道已就绪”再在游戏中连接。不要只复制 EXE，也不要在 ZIP 内直接运行；桥接不能放进游戏 Mods 或工坊目录。

运行 `Diagnose-MusicBridge.cmd` 可只读检查“本地管道”和“三个平台 SMTC”两层连接，不播放、不切歌、不读取账号凭据。游戏与桥接请使用同一 Windows 账号及相同权限，建议均不要以管理员身份启动。

只有歌名时，在 **F9/F10 → 连接与工具** 查看歌词状态、来源/行数和播放进度：

- **歌词获取失败**：网络请求失败或超时，稍后自动重试，也可点“重新匹配歌词”。
- **暂无匹配歌词**：已返回的来源未找到同一录音的时间歌词，可添加本地 LRC。
- **歌词已匹配，等待可靠播放进度**：已拿到歌词，但客户端未提供可验证的进度；请播放或拖动进度一次。不会猜测进度来伪装同步。
- **等待完整歌曲信息**：客户端尚未提供歌名、歌手或时长，先在客户端实际播放歌曲。

## Controls / 操作

- Original cassette player: play/pause, previous/next, and stop when the chosen client reports support. The game volume knob controls game audio; adjust music volume in your music client.
- F9 by default: open settings or close any of the mod's pages. Rebind in **连接与工具 → 设置快捷键** (F1–F12 and selected Ctrl combinations); changes apply immediately. F10 and Ctrl+F9 remain recovery shortcuts. Tools provide a direct return to subtitle settings.
- Drag visible lyric characters to move subtitles; release to save their position.
- Double-click the cloud cassette, then choose **打开所选平台选歌** to open that client. Queue selection stays in the music client, without rebuilding or reordering your queue.
- Effects, size, color, fade duration, and lyric timing apply immediately. Positive timing values show lyrics earlier; negative values show them later.
- **断开** is remembered across restarts. Use **连接 / 重新检测** or the explicit client picker to enable the connection again. Turning automatic reconnect back on resumes an interrupted enabled connection, while preserving a manual disconnect.
- Rapid playback clicks are limited to one pending operation, with a short debounce for state updates. Stop/eject pauses still take priority. Queued requests from an old platform or a closed picker are cancelled before dispatch; delayed picker completion does not close a newer page.

## Lyrics and network use / 歌词来源与联网

Lyrics are matched from your local LRC files first. NetEase uses its current song ID only after checking it against system-media metadata. Otherwise, the public NetEase catalog, KuGou and LRCLIB are searched concurrently; the first validated timed result is used. A service failure does not block other sources. Title, every artist and recording duration must match; Unicode width, whitespace and collaboration separators may differ. Live/remix/version qualifiers are retained. These are separately matched lyrics. Chinese lyric text is converted to Simplified Chinese for display; timestamps are preserved.

Only the external bridge makes online requests: LRCLIB by title/artist, KuGou's public lyrics service by title/artist/duration, and NetEase's public song search/metadata/lyric endpoints by title/artist or the verified song ID. Requests try a direct connection, then the existing system proxy on failure, within an eight-second per-source budget. Certificate validation remains enabled; no proxy settings are changed. NetEase timing reads local playback events from `cloudmusic.elog`; KuGou timing reads the player's clock through Windows accessibility, without showing or clicking its window. Raw client logs are not saved or uploaded. Game/bridge communication uses a current-user Windows named pipe, with no listening TCP port. The mod does not request passwords, cookies, or account tokens. No music, copyrighted lyric collection, account data, or queue database is included. There is no automatic updater.

Local lyrics folder: `%LOCALAPPDATA%\DeepSpaceMusic\Lyrics`. Add `song.lrc` and `song.json`, then choose **重新匹配歌词** in the tools page:

```json
{"Title":"Exact system media title","Artist":"Exact system media artist","DurationMs":210000}
```

The title and artist must match the system metadata, ignoring case and surrounding whitespace. Duration tolerance is two seconds; `DurationMs: 0` removes the duration constraint for your local file only.

No matching lyrics: the song title is shown. Missing/reliable timeline information cannot be replaced with fabricated synchronization. Effects are decorative character motion, not word-by-word singing timestamps.

## Limits and troubleshooting / 已知限制

- QQ may not expose a usable SMTC session until a song actually plays. Check the client's system-media-control setting if connection fails.
- NetEase: enable **设置 → 系统 → 开启 SMTC**. If the client log was cleared during playback, resume or seek once so it records a new timing anchor.
- KuGou: enable **设置 → 常规设置 → 播放 → 支持系统播放控件**. Keep its standard player available; it may be minimized. Its displayed clock has one-second precision. Unsupported skins/modes that remove the accessible clock cannot provide reliable timing.
- Exact matching cannot find every song, remix, or alternate recording. Supply a matching local LRC when necessary.
- The first entry in a mixed original/cloud cassette compartment follows the game's original selection rules. Keep the cloud cassette first when using external music.
- The cloud cassette must remain in the playback compartment for the overlay to bind.
- The bundled bitmap font uses the game's available UI shader; the legacy glow setting does not add bitmap glow.
- Preview release: automated tests and focused in-game checks passed; every save-state, client version, and gameplay scenario has not been exhaustively tested.

Game log: `%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`.
Bridge configuration and local LRC files: `%LOCALAPPDATA%\DeepSpaceMusic`.

## Uninstall / 卸载

Remove your cloud cassettes from the save first, follow the game's normal save procedure, then exit. Disable the mod, remove `Mods/DeepSpaceMusic`, and stop/remove MusicBridge. Your local LRC files and configuration are kept unless you remove them yourself.

## Source and development / 源码与开发

Install .NET 8 SDK and build against your own game installation:

```powershell
./scripts/build.ps1 -GameDir 'C:\Path\To\Probably Stolen'
dotnet run --project tests/CoreTests.csproj -c Release
```

The game assemblies are build references only and are not distributed. Prebuilt font atlas/metrics and their licenses are included. Historical queue helper classes remain for regression coverage; current runtime entry points reject queue/point-play requests and no QueueReader executable or QQ native library is shipped.

Version 0.2.10 passed **229 core checks**, **37 isolated IPC checks**, and the official Mod scanner checked **213 methods** without findings. Automated tests cover missing timing, pausing, seeking, track changes, stale readings, and the duration check. The QQ songs from user reports still need live playback verification.

In-save verification also passed: real dual-line pixel lyrics from both NetEase and KuGou, original cassette-player play/pause controls, and switching platforms with the same cassette still inserted.

## Credits, permissions and development disclosure

See [CREDITS.md](CREDITS.md) and [COPYRIGHT.txt](COPYRIGHT.txt). Original project code is published for inspection with copyright reserved; no MIT or other open-source license has been granted. Third-party font and runtime materials retain their own licenses.

The implementation and release text were developed with user-directed **OpenAI Codex** assistance. Runtime code is independently implemented; reference projects' code/assets are not included. No AI-generated music, voices, promotional images, or game artwork is bundled.
