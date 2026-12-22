# Vertical Studio

Vertical Studio is a Windows desktop app for turning landscape Medal clips into portrait videos and sharing selected highlights. It includes two quick presets and a visual layout designer for other games. Valorant gets a square gameplay view with the kill feed repositioned above it. Rocket League gets a taller view of the action. Both sit over a blurred version of the same footage, so the output fills a phone screen.

**Saving a clip can trigger a local export. It never triggers a social post.** The creator chooses a clip, destination and caption before sharing. No account is needed to edit or export.

Open **Auto Export activity** in the editor or **View activity** in the tray menu to see waiting, exporting, completed and failed clips. The view refreshes automatically and shows progress, retry times, failure details and saved-file locations. It keeps up to 200 recent historical entries plus the current queue. History starts with this update, and opening the view does not start Auto Export.

[Developer and AI handoff](desktop/HANDOFF.md) · [Code map and maintenance rules](AGENTS.md) · [Website](https://heyjessegg.github.io/vertical-studio/)

## Continuing development

Start with [project memory](PROJECT_MEMORY.md), [recent changes](CHANGELOG.md) and [account and device setup](SYNC.md). The sync guide includes a starter prompt for a new AI project and one-time setup for automatic publishing of reviewed commits.

## From a game to a post

1. Start Auto Export from the app folder. On first launch it records existing clips and watches for new ones in the configured clips folder (default `C:\Medal\Clips`). It can run in the tray while the editor is closed.
2. To edit manually, open Vertical Studio. Drop one file to preview, trim and adjust the layout. Drop several to export full clips using game names in their paths. Exports get readable names, separate game folders and numbered suffixes on collisions.
3. Open **Publish clips**. Select a row, tick destinations and review one platform at a time. Suggested titles and hashtags come from local templates. They are editable and do not transcribe speech or analyze the play.
4. Check the video, recipient account, audience and caption. Each destination has its own final action.

| Destination | Prepared video | What sends or publishes it |
| --- | --- | --- |
| Local master | 1080 × 1920, 60 fps | Editor, batch or tray watcher. Originals remain in place. |
| Instagram Reels | 720 × 1280, 30 fps, 3 Mbps video cap | **Publish Reel now** uploads once. The app checks once a minute for up to five minutes and publishes when ready. Pending uploads can be checked later. |
| YouTube | 1080 × 1920, 60 fps | Review title, description, audience and visibility. Private uploads can have a scheduled public release. |
| TikTok Studio | 1080 × 1920, 60 fps | **Upload to TikTok Studio** starts sending the selected file in a separate browser session. The helper attempts to fill the description. The creator clicks **Post** on TikTok. |
| TikTok inbox | 1080 × 1920, 60 fps | Optional API upload sends a draft. Finish in TikTok. |

These are upload targets. Platforms can transcode after submission. Conversion to 60 fps repeats frames from slower sources.

The publishing library shows a status for each destination and **View recovery** beside clips that need attention. Select it to see the next step without contacting a provider. Saved Instagram uploads can be checked without resending the video, with a visible cooldown and another confirmation before publication. **Outcome unknown** means you should verify the original account on the platform before uploading again. Browser uploads and inbox drafts remain **Finish on platform** until you record completion.

Before importing footage, the editor can show a reference for the selected preset from local videos in `Source Clips` beside the app. Use game names such as `RocketLeague.mp4` and `Valorant.mp4`. Selecting a preset updates the reference, and **Refresh preview** applies layout adjustments. Importing your own clip takes over the preview. Reference footage is optional, stays local and is not bundled in this repository or selected for export automatically.

The main screen also has **Play/Pause**, a timeline, **Mute/Unmute** and a preview volume slider. The same sound controls are available in the designer. Preview volume starts at 50%, is shared between these windows for the current app session, and does not change Windows system volume, saved presets or exported audio. Clips without audio still play; if the audio device is unavailable, the preview explains the fallback.

## Design your own presets

The main dropdown contains Valorant, Rocket League and every saved custom layout. Choose a preset there to preview, trim and export. **Edit** or **Layout designer** opens the selected saved layout, or starts a named copy of a built-in preset. **Save as...** creates an independent version. Returning from the designer refreshes the dropdown and selects the saved layout. **Reload** rereads the selected preset.

The designer's **Preset library** also includes permanent **Valorant** and **Rocket League** built-in entries. Selecting either opens an editable copy using your saved quick settings. Save gives the copy its own library entry; the built-in remains available. Only Quick preset settings changes the original. The automatic feed detector requires text/icon detail as well as a coloured row, so a plain red bar is hidden.

The layout designer also loads a local reference automatically on opening and when selecting a built-in or saved preset. It matches the preset game to Source Clips, labels the footage as a reference and lets you reframe elements or use Preview export without importing a recording. Reference footage cannot be exported as MP4. Opening your own clip takes over; switching presets then preserves that clip and its trim times. Missing or unreadable samples show guidance and clear the old image.

Detailed crop and effect controls live in the designer. For original built-in settings, open the designer from that built-in preset and choose **Quick preset settings** in the left panel; Save, Reset defaults and Cancel preserve the original workflow. The front screen keeps clip controls and GPU selection.

Open a 16:9 clip from any game. Add crop, text or image elements; drag them on the portrait and resize with the handles. Select a video element and drag its source crop to choose which part of the recording it shows. The element list controls stacking, visibility, locking, duplication and deletion. Undo/redo and numeric positioning are available. Scroll the side panels for additional controls.

**Preview export** renders an exact still. Use **Play / Pause** and the timeline to watch or seek through a 30 fps editing preview with audio in both the portrait and source-crop panels. Kill-feed visibility updates with each displayed frame; boost crops follow the footage. The editing preview uses approximate blur and feed edges. Export produces a 1080 × 1920, 60 fps MP4 with optional In/Out trimming. Up to 12 elements share one source recording. New Valorant copies retain automatic kill-feed detection when enabled in the built-in preset.

**Add crop...** in the designer offers Free crop, **Valorant automatic kill feed** and **Rocket League boost meter**. Each is an independent element that can be moved, resized, duplicated or deleted. The kill-feed option hides empty rows and keeps active rows against the bottom of its box; its checkbox can turn detection off. The boost option starts with a lower-right HUD source crop. Reframe either source for your HUD scale. These crop presets add elements without replacing the rest of the layout. Existing saved fixed HUD crops remain unchanged; replace them or enable **Hide empty Valorant kill-feed rows** to use detection. Editing preview detection and edge appearance are approximate; Preview export checks the exact result.

For automatic exports, save the preset, open **Auto Export games**, enter the game name and assign it. Quit the watcher after its current clip before saving assignments, then restart it. Place recordings under a matching game folder directly inside the configured clips folder, or include the game name in files at that root. Matching ignores spaces and punctuation. Newly enabled games ignore existing recordings on their first watcher start. Overrides for Valorant and Rocket League use the existing ledger; removing an override restores their quick preset. Saving edits to an assigned preset affects the next clip.

Presets, copied images and assignments live in the ignored `Layouts` folder beside the app. Back up that folder when moving installations. Presets do not store source clips or trim times. Deployment preserves this library. Custom layouts work in the main editor, designer and Auto Export. With a custom layout selected, importing a clip keeps that selection and dropping several clips applies it to every file. With a built-in preset selected, batches retain per-file Valorant/Rocket League detection; unknown games are skipped.

The workflow takes inspiration from StreamLadder's [custom layouts](https://www.streamladder.com/clip-editor/custom-layouts) and [named templates](https://guides.streamladder.com/en/articles/19-how-to-create-a-template), with an original local Windows implementation. Keyframes, captions and platform safe-zone guides remain future work.

## Build and try it

Use a writable checkout on Windows x64 with a desktop session, .NET Framework 4.8, PowerShell, Microsoft Edge WebView2 Runtime and Medal installed. The app looks for both `ffmpeg7.exe` and `ffprobe.exe` together beside the app, then in the newest complete recorder folder under `%LOCALAPPDATA%\Medal`. If neither location has both tools, it explains what is missing and asks you to open or repair Medal. The editor still opens so Settings remains available. The first build downloads the pinned WebView2 SDK from NuGet and checks its SHA-256 digest.

From the repository root in PowerShell, run

```powershell
.\desktop\build.ps1
.\desktop\test.ps1
.\desktop\out\VerticalStudio.exe
```

Open **Settings** in the editor to choose clips and export folders. Defaults remain `C:\Medal\Clips` and `Exports` beside the app. Settings apply to the editor, publisher and Auto Export in this installation. Quit Auto Export after its current clip before saving settings, then restart it. Existing exports stay in place. A newly selected clips folder is seeded on its first watcher start, so recordings already there are ignored. Returning to a previously used folder resumes its ledger.

The build leaves the watcher disabled. To enable local automation, create or use the Medal clips folder, run `desktop\out\AutoExport.exe` and choose the startup option in the tray if wanted. Keep the app folder in its final location before enabling startup. For a working installation, copy the whole output folder to its own writable location. Rebuilding replaces bundled presets in `out`. Back up custom settings before upgrading.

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

The repository contains application source and build inputs. Supply your own provider registrations and credentials through **Accounts**. Media, account files, developer secrets, logs and compiled applications are excluded. This repository has no software license file. Ask the owner before redistributing the code.

The offline suite includes [targeted visual and recovery checks](desktop/tests/README.md). Generated footage tests crop placement, changing Valorant kill-feed rows, silent sources and frame-rate conversion. Mocked recovery tests verify status checks, account matching and explicit publication without sending real clips.
