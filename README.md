# Vertical Studio

**Windows preview 11:** [download the latest portable ZIP](https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.11).
Extract the ZIP and open VerticalStudio.exe. Free to use; Windows x64 and .NET
Framework 4.8 required. The unsigned preview supports local editing/export;
first-time video-tool download and optional social publishing have separate
setup requirements. Read [the preview guide](desktop/docs/Portable%20release.md)
before installing.

Vertical Studio is a Windows desktop app for turning landscape gaming recordings into portrait videos and sharing selected highlights. One editor combines preset selection, visual layout editing, playback, trimming and export. Valorant gets a square gameplay view with the kill feed repositioned above it. Rocket League gets a taller view of the action with its boost meter repositioned at the lower right. Both sit over a blurred version of the same footage, so the output fills a phone screen.

Launch **VerticalStudio.exe** for the editor, Auto Export and publishing. Auto Export starts inside the app; TikTok Studio opens from publishing in the same application. The main window's **X** (or Alt+F4) and **Hide to tray** keep automatic exports running and retain your editing session. Double-click the tray icon or reopen the shortcut to restore the same window. To fully quit, right-click the tray icon and choose **Exit Vertical Studio**; it protects unsaved layouts and busy tools and finishes the current automatic export.

**Saving a clip can trigger a local export. It never triggers a social post.** The creator chooses a clip, destination and caption before sharing. No account is needed to edit or export.

**Choose games in Settings → Auto Export games.** Only checked games export automatically. The list includes Valorant, Rocket League and custom games with assigned presets. Uncheck every game to stop automatic exports. Existing installations keep their previous choices until this checklist is saved. Clips discovered while unchecked, including waiting clips, are ignored rather than exported later. Manual exports remain available.

**Auto Export waits until your games are closed.** Valorant and Rocket League are recognized by default, including minimized games. Clips remain queued while any listed game is running, then export after a short cooldown. If you reopen a game during an automatic export, its unfinished render stops and restarts from the beginning later. Settings lets you add other games' executable names from Task Manager. Manual exports remain under your control.

**Ready to review** on Home and the sidebar collects completed automatic exports with thumbnails, game, duration and detected events. Select a video to preview it; click a gold timeline marker or use the event jump list. **Edit trim** keeps the rendered layout and original backup; **Review** opens the existing publishing screen without uploading. **Dismiss** hides an item without deleting its video; **Show dismissed** lets you restore it. The first waiting clip is selected automatically; **Next clip** moves through the inbox without dismissing anything. Home shows a prominent waiting-count button. Earlier exports have no invented markers. Keep the local Reviews folder when moving the app.

Open **Auto Export activity** in the editor or **Auto Export activity** in the tray menu to see waiting, exporting, completed and failed clips. The view refreshes automatically and shows progress, retry times, failure details and saved-file locations. It keeps up to 200 recent historical entries plus the current queue. History starts with this update, and opening the view does not start Auto Export.

[Developer and AI handoff](desktop/HANDOFF.md) · [Code map and maintenance rules](AGENTS.md) · [Website](https://heyjessegg.github.io/vertical-studio/)

## Continuing development

Start with [project memory](PROJECT_MEMORY.md), [recent changes](CHANGELOG.md) and [account and device setup](SYNC.md). The sync guide includes a starter prompt for a new AI project and one-time setup for automatic publishing of reviewed commits.

## From a game to a post

1. Start Vertical Studio. Its internal Auto Export records existing clips on first use and watches for new ones in the configured clips folder (default `C:\Medal\Clips`). Use **Hide to tray** while playing, or launch with `--background` to start directly in the tray.
2. To edit manually, open Vertical Studio. Drop one file to preview, trim and adjust the layout. Drop several to export full clips using game names in their paths. Exports get readable names, separate game folders and numbered suffixes on collisions.
3. Choose **Publishing** in the sidebar. Select a row and tick destinations. Use **Review before publishing** for one combined review, or review a platform individually. New suggestion creates varied local captions and game-specific hashtags, remembering combinations already used for that clip across restarts (640 combinations for each built-in game). They are editable and do not transcribe speech or analyze the play.
4. Check the video, recipient account, audience and caption. The combined action starts ready destinations after one confirmation. YouTube uses your chosen visibility, Instagram publishes when ready, and TikTok Studio still requires its final **Post** click.

| Destination | Prepared video | What sends or publishes it |
| --- | --- | --- |
| Local master | 1080 × 1920, 60 fps | Editor, batch or tray watcher. Originals remain in place. |
| Instagram Reels | 720 × 1280, 30 fps, 3 Mbps video cap | **Publish Reel now** uploads once. The app checks once a minute for up to five minutes and publishes when ready. Pending uploads can be checked later. |
| YouTube | 1080 × 1920, 60 fps | New clip selections default to Public and Not made for kids; review and change these when needed. Private uploads can have a scheduled public release. |
| TikTok Studio | 1080 × 1920, 60 fps | **Upload to TikTok Studio** starts sending the selected file in the app's TikTok window. The window attempts to fill the description. The creator clicks **Post** on TikTok. |
| TikTok inbox | 1080 × 1920, 60 fps | Optional API upload sends a draft. Finish in TikTok. |

**Review before publishing** acts on the current clip only. It requires connected YouTube/Instagram accounts, explains missing setup, and skips destinations with prior actions or saved uploads to prevent duplicates. Each platform keeps its own result; a failure does not resend successful destinations. Existing recovery and individual publishing actions remain available.

Publishing adapts to the window width: smaller windows stack the clip list above preview/settings and scroll vertically. Each row has a labelled Review or Recovery action. Choose a platform and **Check connection** to verify its saved account without uploading a video. Status distinguishes a saved but unchecked sign-in, Connected, Reconnect needed, Not configured and a failed check. Checks are explicit, last only for this publishing session and do not guarantee that a later upload will succeed. TikTok inbox authorization is separate from the account in TikTok Studio. Final review and confirmation remain required.

These are upload targets. Platforms can transcode after submission. Conversion to 60 fps repeats frames from slower sources.

The publishing library shows a status for each destination and **View recovery** beside clips that need attention. Select it to see the next step without contacting a provider. Saved Instagram uploads can be checked without resending the video, with a visible cooldown and another confirmation before publication. **Outcome unknown** means you should verify the original account on the platform before uploading again. Browser uploads and inbox drafts remain **Finish on platform** until you record completion.

Before importing footage, the editor can show a reference for the selected preset from local videos in `Source Clips` beside the app. Use game names such as `RocketLeague.mp4` and `Valorant.mp4`. Selecting a preset updates the reference. Importing your own clip takes over the preview. Reference footage is optional, stays local and is not bundled in this repository or selected for export automatically.

The editor has **Play/Pause**, a timeline, **Mute/Unmute** and a preview volume slider below the canvas. Changing **Time** or dragging the timeline automatically refreshes the paused picture; rapid requests are combined without waiting for dragging to stop, and results from cancelled or replaced sources are discarded. Layout changes update immediately. Play remains explicit so editing does not unexpectedly start audio. Preview volume starts at 50% for the current app session and does not change Windows system volume, saved presets or exported audio. Clips without audio still play; if the audio device is unavailable, the preview explains the fallback.

On **Home**, choose **Check for updates** to check official GitHub releases, including previews. **Download and restart** verifies the ZIP and its file manifest, backs up replaced program files, and waits for a safe app exit before installation. Presets, projects, recovery, videos, accounts, settings and managed video tools stay in place. Busy editing or publishing postpones installation; nothing is forced closed. This is an explicit check, with no background update downloads.

## Timeline and projects

The thumbnail timeline shows the whole source. Drag the turquoise start/end handles to choose the export range; the shaded portions are excluded. Click elsewhere to seek. Start/End numbers and the playhead stay synchronized (End 0 means the full recording). Dragging either trim handle refreshes the picture at that boundary while you drag; the final picture settles on your selected cut. The filmstrip keeps source-time positions so trimming does not stretch or misalign its thumbnails. With the timeline focused, Left/Right seeks by 0.1 seconds; Shift adjusts Start and Ctrl adjusts End. Before splitting, playback covers the whole source. Gold/grey bars mark kept/unkept highlight ranges when the editor and Highlights use the same recording. References can be previewed but cannot be trimmed or exported as a clip.

To remove unwanted footage, place the playhead at the first cut and click **Split**, then split at the other end. Click inside the unwanted section and choose **Delete section**. Removed sections stay shaded red on the source timeline with an X; select one and choose **Restore section** to bring it back. **Undo cut**, **Redo cut** and **Reset cuts** are available. With the timeline focused, S splits, Delete toggles removal, and Ctrl+Z/Y undo/redo cuts; layout undo remains separate. You can make up to 200 sections, with at least 0.1 seconds between cuts.

After splitting, Play previews only kept sections inside Start/End and may briefly pause at joins while the next source range opens. Seeking still shows any original section so you can review or restore it. **Export video (MP4)** joins the kept ranges in source order into one 1080p60 video with the current layout and audio. Empty edits cannot export. Multiple separated ranges use consistent CPU encoding for reliable joins; a single retained range keeps the usual GPU option. Opening another clip clears its predecessor's cuts; preset changes preserve them. Projects and recovery save cuts, while preset saves, batch exports and Auto Export remain independent. Older projects open with no cuts; newly saved version 2 projects require this app version or newer.

Use **Project > Save project** (Ctrl+S), **Save project as** (Ctrl+Shift+S), **Open project** or **Start new project**. A project saves the source location, layout snapshot, trims, preview position, built-in render settings and any highlight review/scan settings. Preset-library Save actions still save reusable presets separately. Projects do not change presets, Auto Export assignments or publication history.

The app keeps a separate recovery copy every ten seconds when idle and on a normal full exit. On reopening the editor, **Continue editing > Continue recovered session** restores it; playback, scanning, export and publishing remain stopped. Until you continue, start a new project or explicitly save your current session, the previous recovery is protected from replacement. Named projects are only changed by Save. Failed writes report a message; a last-good backup supports recovery if the latest file is damaged. A crash can lose changes since the last successful save, especially during a long-running task.

Projects default to the local **Projects** folder beside the app and are preserved by updates. They reference recordings and overlay images rather than copying them. Keep Projects and Layouts/Images with your installation backups. Moved recordings can be relinked when opening a project; size and modification time must match the saved original. Missing/changed sources or missing overlay images leave the current session intact. Projects contain private local file locations: do not upload them to GitHub. There is no cloud service or ongoing fee. Audio waveforms, transitions, section reordering and keyframes are not included.

## Design your own presets

Vertical Studio opens into **Home**, with clear starting actions for a clip, Valorant VOD highlights, or a saved/recovered project. Home offers a demo and a three-step first-export guide. Continue editing returns to the current session; when no session is open it offers recovery or a saved project. The sidebar keeps **Home**, **Clips**, **Editor**, **Highlights** and **Publishing** available. Switching sections preserves the current clip, trim, unsaved layout and highlight review in memory. Clips lists up to 200 recent recordings from the configured source folder; double-click one to edit it or use Browse files. Settings, Activity and Auto Export status stay in the sidebar. Busy scans, renders and publication block section switching. Closing to the tray retains these sessions; full exit still checks unsaved work. Use Project to save this editing session or continue the local recovery copy after restarting.

The collapsible preset library uses larger schematic portrait cards grouped by game, with protected built-ins clearly separated from your own presets. Search by name/game, or filter Built-in, My presets and Favourites. Click **Use preset** on a card to load it; the central reference or imported clip provides the footage preview. Cards show layout geometry without reading or copying private recordings. **Save preset** updates a custom preset or asks for a name when saving a built-in copy; **Duplicate...** makes a separately named version. **Manage presets** reveals name/game fields, New, Rename, Delete, Favourite and Auto Export presets. Built-ins cannot be renamed/deleted. The library explains which preset Auto Export currently uses for the selected game; selecting a card does not change that assignment. Preset names and game folders remain editable. Favourites are stored locally in Layouts/Library.json and survive updates.

The editor keeps a large portrait, playback/trim and distinct **Save project** and **Export video (MP4)** actions visible. Save project keeps the editing session; Save preset keeps only a reusable layout; Export video creates the MP4. **Hide presets / Presets** gives the preview more space without changing the layout. **Edit layout** hides the preset library to make room for the element list and contextual properties; **Done editing** returns to review without losing changes. **Add element** offers Gameplay, Facecam, Text, Image, Valorant automatic kill feed and Rocket League boost meter. Only relevant source, text or image controls appear for the selected element. **Advanced positioning** exposes coordinates, dimensions and video blur/darkness. Dragging elements snaps to canvas/other-element edges and centres with gold guides; hold Alt to move freely or disable snapping in Advanced. Resize handles and keyboard nudging remain available. **More tools** contains undo/redo, exact Preview export, Open exports, Auto Export games, safe-area guides and the original Quick preset settings.

The library's permanent **Valorant** and **Rocket League** built-in entries open editable copies using your saved quick settings. Save gives the copy its own library entry; the built-in remains available. Only Quick preset settings changes the original. The automatic feed detector requires text/icon detail as well as a coloured row, so a plain red bar is hidden.

The editor loads a local reference automatically on opening and when selecting a built-in or saved preset. It matches the preset game to Source Clips, labels the footage as a reference and lets you reframe elements or use Preview export without importing a recording. Reference footage cannot be exported as MP4. Opening your own clip takes over; switching presets then preserves that clip and its trim times. Missing or unreadable samples show guidance and clear the old image.

For original built-in settings, choose **More tools > Quick preset settings**; Save, Reset defaults and Cancel preserve the original workflow. Unedited built-ins retain their original exact renderer. Editing an element uses the custom layout renderer, so your changes appear in the export without needing to save first.

Open a 16:9 clip from any game. Add crop, text or image elements; drag them on the portrait and resize with the handles. Select a video element and drag its source crop to choose which part of the recording it shows. The element list controls stacking, visibility, locking, duplication and deletion. Undo/redo and numeric positioning are available. Scroll the side panels for additional controls.

**Preview export** renders an exact still in the same portrait area. Click that still, edit an element or press Play to return to editing. Use **Play / Pause** and the timeline to watch or seek through a 30 fps editing preview with audio in both the portrait and source-crop panels. Kill-feed visibility updates with each displayed frame; boost crops follow the footage. The editing preview uses approximate blur and feed edges. Export produces a 1080 × 1920, 60 fps MP4 with optional In/Out trimming. Up to 12 elements share one source recording. New Valorant copies retain automatic kill-feed detection when enabled in the built-in preset.

**Add element** includes **Valorant automatic kill feed** and **Rocket League boost meter**. Each is an independent element that can be moved, resized, duplicated or deleted. The kill-feed option hides empty rows and keeps active rows against the bottom of its box; its checkbox can turn detection off. The boost option starts with a lower-right HUD source crop. Reframe either source for your HUD scale. These crop presets add elements without replacing the rest of the layout. Existing saved fixed HUD crops remain unchanged; replace them or enable **Hide empty Valorant kill-feed rows** to use detection. Editing preview detection and edge appearance are approximate; Preview export checks the exact result.

For automatic exports, save the preset, open **Auto Export games**, enter the game name and assign it. The app finishes the current automatic export, stops its worker for the dialog, then restarts it with the new assignments. Place recordings under a matching game folder directly inside the configured clips folder, or include the game name in files at that root. Matching ignores spaces and punctuation. Newly enabled games ignore existing recordings on their first watcher start. Overrides for Valorant and Rocket League use the existing ledger; removing an override restores their quick preset. Saving edits to an assigned preset affects the next clip.

Presets, copied images and assignments live in the ignored `Layouts` folder beside the app. Back up that folder when moving installations. Presets do not store source clips or trim times. Deployment preserves this library. Custom layouts work in the editor and Auto Export. Importing a clip keeps the selected layout. Dropping or opening several clips exports them in full: an unedited built-in detects each file's game and skips unknown games; an edited or custom layout applies the current layout to every file. The queue shows completion or failure and supports **Stop after current clip**. **Back to editing** restores the same source, trim and layout.

The workflow takes inspiration from StreamLadder's [custom layouts](https://www.streamladder.com/clip-editor/custom-layouts) and [named templates](https://guides.streamladder.com/en/articles/19-how-to-create-a-template), with an original local Windows implementation. Keyframes, captions and platform safe-zone guides remain future work.

Unchanged built-in presets keep per-file game detection even after long editing sessions or restoring older projects. Differences in JSON field order/formatting do not count as edits. Actual layout changes and saved custom presets still apply the selected layout to every clip in a batch; unknown games are skipped only when using an unchanged built-in.

## Build and try it

Use a writable checkout on Windows x64 with a desktop session, .NET Framework 4.8 and PowerShell. The current full developer suite uses Medal recorder tools for its fixtures; the installed app can use standard FFmpeg without Medal. Tool discovery checks complete app-local tools, managed `Tools/ffmpeg-9.1/bin`, then the newest complete recorder folder under `%LOCALAPPDATA%\Medal`. Missing tools point to Welcome / setup. Editing does not need WebView2 Runtime; TikTok Studio does. The first build downloads the pinned WebView2 SDK from NuGet and checks its SHA-256 digest.

From the repository root in PowerShell, run

```powershell
.\desktop\build.ps1
.\desktop\test.ps1
.\desktop\out\VerticalStudio.exe
```

Open **Settings** in the editor to choose clips and export folders. Defaults remain `C:\Medal\Clips` and `Exports` beside the app. Settings apply to the editor, publisher and Auto Export in this installation. The app coordinates the worker's stop and restart, preserving a manual pause. Existing exports stay in place. A newly selected clips folder is seeded on its first watcher start, so recordings already there are ignored. Returning to a previously used folder resumes its ledger.

Settings also lists the game executable names that pause Auto Export. Defaults are `VALORANT-Win64-Shipping.exe`, `VALORANT.exe` and `RocketLeague.exe`. Add other names separated by semicolons; use Task Manager's **Details** tab, without paths or wildcards. Leave launchers out so Steam or Riot Client can stay open. All queued games wait while any listed game runs. Auto Export activity explains the waiting reason; a process-check error also keeps clips queued. Detection checks about once per second during rendering and about every 2.5 seconds while waiting, with an approximately ten-second cooldown after game activity.

The build does not launch the app or enable Windows startup. Normal app launch starts local automation; `--background` starts with the editor hidden. **Start when I sign in** in the tray controls startup. When enabled, Windows starts the installed app hidden in the tray after you sign in, with Auto Export running and still waiting for games to close. Keep the app folder in its final location before enabling it. Copy the whole output folder for a working installation: the single application executable still needs its WebView2 libraries and other bundled files. Rebuilding replaces bundled presets in `out`; back up custom settings before upgrading. WebView2 and FFmpeg may create runtime subprocesses, but no separate Vertical Studio helper needs launching or closing.

For subsequent updates to an existing installation, configure its path locally using `verticalstudio.deploypath` as described in [SYNC.md](SYNC.md), then run `desktop\deploy.ps1`. It builds, tests, backs up and verifies program updates while keeping installed presets, recordings and history.

**Use a fresh Windows profile for development when possible.** Different checkouts share the same per-user accounts, drafts and browser profile. The test suite uses generated footage, fake API responses, a local HTML editor and isolated test state. It does not send clips to social platforms. Use a separate development account for any explicitly authorized live testing.

## Repository guide

| Area | Start here |
| --- | --- |
| Desktop source | [Studio and watcher](desktop/src/Studio.cs), [publishing and authentication](desktop/src/Publish.cs), [TikTok window](desktop/src/TikTokStudio.cs) |
| Build and verification | [Build script](desktop/build.ps1), [test runner](desktop/test.ps1), [test sources](desktop/tests) |
| Layouts, icon and standalone sharing page | [Assets](desktop/assets) |
| Operator instructions | [Quick start](desktop/docs/Quick%20Start.txt), [auto export](desktop/docs/Auto%20Export%20Guide.txt), [account setup and publishing](desktop/docs/Publishing.txt) |
| Engineering details, known issues and extension points | [Handoff](desktop/HANDOFF.md) |
| Public GitHub Pages site | [Home](index.html), [styles](style.css), [terms](terms.html), [privacy](privacy.html) and the TikTok verification file at the repository root |

The repository contains application source and build inputs. Supply your own provider registrations and credentials through **Accounts**. Media, account files, developer secrets, logs and compiled applications are excluded. Official binaries are free to use, including for commercial video creation; source/code rights remain reserved under [LICENSE.txt](LICENSE.txt). This is not an open-source licence. Share the official download link instead of redistributing the app.

The offline suite includes [targeted visual and recovery checks](desktop/tests/README.md). Generated footage tests crop placement, changing Valorant kill-feed rows, silent sources and frame-rate conversion. Mocked recovery tests verify status checks, account matching and explicit publication without sending real clips.

## Create a Valorant highlight reel

Choose **Highlights**, then **Open Valorant VOD**. The app scans a finished 16:9 recording locally for the bottom-centre personal kill banner. Default windows include eight seconds before a cue and four seconds after; change these and use **Scan again**. Overlapping windows merge, and long activity is split into candidates of at most 90 seconds. There are no AI services, subscriptions or uploads.

Candidates are possible banner appearances, not verified kills. None are selected for export automatically. Select a card, Play to review it with audio, adjust Start/End and choose Apply times, then choose **Keep**. Use the full-VOD timeline and Add moment for events the detector missed, or Remove to discard a candidate. The orange scan area can be adjusted for HUD placement. **Find using** defaults to Personal kill banner; **Kill feed (fallback)** retains the earlier scanner and may include other players. Each mode remembers its crop while the window is open. Choose More candidates for faint banners or Fewer candidates for noisy footage; Reset scan area restores that mode's default. Choose a built-in or saved Valorant output preset and use the Reel layout tab to check the approximate framing.

With **One reel** selected, **Export kept moments** creates one chronological 1080 x 1920, 60 fps reel in your Valorant export folder. Overlapping kept ranges appear once, and source audio is retained when present. Nothing publishes automatically. Cancel stops scanning/export and removes unfinished reel files. Existing exports and the VOD are preserved.

The review stays in memory across section changes and decisions save locally for reopening the unchanged VOD. Unsaved review changes still trigger a close warning. Auto Export finishes its current clip and pauses while Highlights is active, then resumes its prior state when you leave the section. Scanning/export stops if a configured game runs. Banner detection samples four times a second and looks for persistent, centrally concentrated contrast detail without matching a skin image or colour. The feed fallback samples twice a second. Fast/large animations, hidden HUDs, overlays and compression can cause misses; scenery and spectator footage can cause false candidates. Research supports shared HUD placement, not a guarantee for every skin/upgrade. See the [banner research and limitations](desktop/docs/Valorant%20Banner%20Research.md). Adjust the crop for different HUD layouts. Processing long VODs takes local CPU time and temporary disk space; this is a review-first draft tool, not an automatic best-play judge.


## Review, finish and first launch

Highlights now shows thumbnail cards. Click **Keep**, **Skip** or **Replay**; K/S/R do the same for the selected card, and Up/Down select a moment. Decisions and scan settings save locally in **Reviews**, keyed to the recording and checked against its size/modification time. Reopening that VOD restores the review without scanning again; **Scan again** explicitly replaces candidates. New candidates remain unkept. Choose **One reel** to join kept ranges (overlaps merge), or **Separate clips** to save each kept moment independently. Completed separate videos survive cancellation; unfinished output is removed.

The editor's **Safe-area guides** offer approximate TikTok, Instagram Reels and YouTube Shorts margins. They help avoid common controls/captions but vary by device and platform; check the destination preview. Guides never enter the export. **Export video (MP4)** creates a local file. Publishing reviews now include a playable, initially muted preview beside account, caption and audience details. Each platform keeps its own result/recovery action, and TikTok still requires its final Post click.

First foreground launch without folder settings opens **Welcome / setup**, also available in the sidebar. Choose folders and games, check components, and optionally download pinned FFmpeg tools directly from their distributor. Existing tool installations remain supported. **Clips > Open demo** opens an original eight-second test pattern; it is bundled in the portable ZIP or generated locally when needed. No accounts or personal footage are included.

See [portable Windows packaging and prerequisites](desktop/docs/Portable%20release.md) and the [release checks](desktop/docs/Release%20checks.md). `desktop/package.ps1` builds/tests and creates an allowlisted ZIP with a per-file manifest, licence and separate SHA-256 checksum under the ignored cache. Medal is not required when managed FFmpeg tools are installed. The first tool download needs internet; Windows/.NET and optional TikTok WebView2 still apply. The portable demo is silent synthetic footage. Public previews are unsigned; clean-PC/high-DPI acceptance and social-platform onboarding remain outstanding.

## Timeline and export finishing controls

In Editor, choose **Preview finished edit** to play only the trimmed, kept sections, or **Preview whole source** to compare with the original. Seeking and frame stepping always use original source time; export always follows the edit. Use **< frame / frame >** (comma/period outside input fields) to pause and step. Variable-frame-rate recordings use nominal frame timing.

Zoom from 1x to 64x, or use the mouse wheel over the timeline. The pan bar moves the visible range; **Fit timeline** restores the whole recording without changing trims or cuts. Section labels distinguish Keep and Removed; gold marks the selected section. **More tools > Keyboard help** lists shortcuts.

A manual MP4 export shows preparation, rendering and finalising stages, elapsed time, destination, duration and approximate size. **Cancel export** discards unfinished output while preserving completed files. The completion card shows a thumbnail of the saved video, actual file size and location, with **Play video**, **Open folder** and **Edit & share**. Edit & share selects that saved video in Publishing without uploading it. Failures offer a next step, **Retry export**, **Choose folder** and read-only **Show details**; retry is always explicit. Missing or moved outputs are explained rather than silently opened. Size estimates are approximate, not a storage guarantee.

The Rocket League built-in is now **Rocket League w/ Boost**. It replaces the old no-boost built-in in the preset library and is used for default manual, batch and Auto Export rendering. Existing custom presets and per-game assignments remain unchanged. Older saved projects retain their no-boost layout until you explicitly select the current built-in.

### Guided setup and editing

Welcome / setup now walks through folders, Auto Export game selection, and a readiness check. Save and open Studio commits the choices; Cancel leaves saved settings unchanged. FPS protection stays configured separately in Settings. Home explains Auto Export's current state, offers Pause/Resume/Start, and explains closing to the tray. The editor shows a four-step path from opening a clip to export; Trim clip focuses the timeline while Edit layout, Advanced positioning and More tools retain detailed controls. Try the demo on Home after setup.

To advertise your Twitch channel, choose **Edit layout > Add element > Twitch banner** or **Twitch tag**, enter your channel name/URL, and move or resize it on the portrait. Edit the channel, text colour and size in the inspector. Save a preset copy to reuse it; assign that copy in **Auto Export games** for automatic clips. Overlays are static throughout the clip and work locally without a Twitch account connection. Existing presets and assignments stay unchanged.

## Automatic Valorant trims and saved-video trimming

Settings > Auto Export games now includes **Trim new Valorant clips**. This optional local scan uses the personal kill banner, keeps 5 seconds before and 3 seconds after each potential kill, merges overlapping moments and joins them into one video using the assigned preset (including overlays). It respects the existing game-close wait, queue and retry rules. Existing recordings are not reprocessed. With no detected moments, the full clip is exported; Activity explains the result. Detection can miss or misidentify kills, so review the finished video in Publishing before any upload. Posting always requires confirmation.

In **Publishing**, select an unpublished finished video and choose **Trim video**. Scrub the review timeline, use Start here / End here or enter seconds, then **Save trim to this video**. This processes the retained range without applying the layout again, replaces the same file and preserves its previous bytes in a uniquely named `.before-trim.bak` beside it. Cancel or a failed render leaves the current video intact. To restore, close playback and rename the backup to an MP4 (keeping the current video separately if wanted). Backups consume disk space and are not shown as publishing clips. This trim dialog keeps one continuous range; use the source editor for split/delete edits.

Videos with existing upload/publication status or pending recovery cannot be replaced here. Trim before uploading; previously published platform copies do not change. Projects referencing a replaced export will detect its changed identity and need the original backup or a new editing session. Captions and selected destinations carry forward for an unpublished trimmed clip. Preview the result again before sending it. Frame-accurate cutting still re-encodes video/audio locally; there is no extra separately named export to manage.

## Selectable Rocket League auto-trimming

Settings now has independent Goals, Saves and Assists checkboxes for Rocket League. Selected events keep 5 seconds before and 3 seconds after; overlapping ranges merge into one export with the existing game preset and overlays. Uncheck all to keep full clips. These choices are separate from the Auto Export games checklist. Existing installations default to no Rocket League trimming until selected; Valorant keeps its independent kill-trim option.

Detection reads the upper-centre personal stat notifications locally with Windows English OCR. Goal variants, Save/Epic Save and Assist are recognized; Shot on Goal and generic player-scored messages are excluded. Enable visible English game stat notifications in Rocket League. Hidden HUD, other languages, unusual HUD scales, obstructed text or OCR errors can miss or misidentify moments. Review before posting. No detected selected events exports the full clip; OCR unavailability or scan failure keeps the source and uses the existing retry/error path. No cloud service, game hook or ongoing fee is involved.

The Windows OCR helper is one hidden PowerShell process per scan, using built-in WinRT APIs and a single reused cropped PNG in a temporary folder. It does not load user profiles, contact a provider or inspect the game process. Scanning/rendering retains the game-close guard. Cropped scratch frames are removed on normal completion/failure. Missing English OCR is reported with Windows-language setup guidance; no language packs are installed automatically. Same-file finished-video trimming and publication protections are unchanged.
