# Vertical Studio engineering handoff

## Product boundaries

The owner wants a fast path from saving a Medal highlight to choosing which accounts receive it. Local editing must still work when social APIs are unavailable. The two games share a portrait canvas but have different crop and HUD requirements. There is no hosted application backend. The GitHub Pages site describes the app and supplies URLs for developer registrations. It does not process footage or hold provider credentials.

One C# WinForms executable contains the editor, internal Auto Export worker and WebView2 TikTok window. The repository captures the working product, including the standalone HTML sharing utility. Earlier experimental binaries, test recordings, account state and personal shortcut files are outside the source tree.

## Start a maintenance session

1. Read the root README and [AGENTS.md](../AGENTS.md). Check the branch and local changes before editing.
2. Build in a fresh checkout with `desktop\build.ps1`. Use Windows x64, the Framework compiler and C# syntax compatible with that compiler. No Visual Studio solution is required. The build writes only to the checkout and creates a disabled startup shortcut for the watcher.
3. Run `desktop\test.ps1`. Read the pass criteria below. Avoid opening a second watcher against a real library. For a manual test, generate a short landscape MP4 and put a game name in its path.
4. Change the sources, rebuild, test and document any changes to saved data or user actions. Do not deploy an untested build over a working installation. Keep a backup of the existing app, WebView2 helper folder, presets and instructions.

## Source and runtime map

| Entry or symbol | Responsibility |
| --- | --- |
| `src/Studio.cs` → `Studio.Main` | Editor, preset controls, drag and drop, preview, batch queue and rendering. `VerticalStudio.exe --publish` opens the publisher. |
| `Studio.Main` → `AppHost` → `AutoQueue` | Single-instance background worker, tray menu, local state and stable-file detection. The watcher and editor call the same render code. |
| `src/Publish.cs` → `Publish` | Clip library, destination checkboxes, preview, accounts, review, history, format selection and recovery. |
| `Social` | HTTP requests, OAuth callbacks, token storage, identity checks and provider-specific transfers. |
| `PostDraft` | Per-clip selection, editable text, history and pending Instagram state. |
| `src/TikTokStudio.cs` → `StudioWindow` | In-process owned window, constructed by Publish.StartStudio with the selected path and caption. The installed build includes this class; standalone fixture entry points are not release executables. |
| `assets/Share Clips.html` | Standalone browser-based sharing aid. The integrated publisher is implemented in C#. |

The single executable shares FindTools and rendering between the editor and worker, preferring a complete local tool pair and then the newest complete Medal recorder folder. WebView2 dependencies live beside the executable. FFmpeg and WebView2 still create their normal runtime subprocesses.

## Clip lifecycle

1. **Discovery.** `GameLayout` scans path components from filename toward the root, normalizes case and punctuation and looks for Valorant or Rocket League. The watcher scans top-level recordings and recognized game folders recursively. It accepts MP4, MOV, MKV and WebM. Batch processing expects a valid 16:9 source with positive duration.
2. **Stability.** The watcher seeds existing files when its ledger is absent. It polls roughly every 2.5 seconds and waits eight seconds for the same path, size and UTC modification time. It opens the source for shared reading, rechecks its identity, renders sequentially and records completion. Busy files retry with exponential backoff up to 15 minutes. Moving a source can cause a new export. Removing an output does not invalidate the ledger.
3. **Layout.** Game indexes are 0 for Valorant and 1 for Rocket League. Saved presets override defaults. Each text file contains eleven ordered integer values parsed from the right of the equals sign. Preserve the order of zoom, blur, darkness, source rectangle (left, top, width, height), HUD width, center X, center Y and automatic rows. Trim controls are per job.
4. **Composition.** `Render` normalizes the source to 1920 × 1080 at 60 fps. It crops, blurs and darkens a background, then centers the scaled gameplay. At 178% the visible Valorant gameplay is 1080 × 1080. At 222% Rocket League shows 1080 × 1350 with no separate boost overlay. Valorant's `Feed` samples the configured source rectangle at 148 × 50, detects colored row accents and generates a temporary mask and position commands. Check this logic against HUD scale or color changes before modifying thresholds.
5. **Output.** FFmpeg tries AMF, NVENC, QSV and then software x264 for GPU-enabled jobs. The master targets H.264, 18 Mbps video, 60 fps and AAC from the first audio stream when available. The app renders to a unique scratch file and moves a successful result into place. `FriendlyName` uses the recording timestamp when available and falls back to the file timestamp. `OutputName` adds numeric suffixes on collisions.

For a local command-line render, run this from the repository root after building. Supply an existing input and a fresh destination. The last argument forces the software path. Omit it to allow hardware encoders. Use layout 1 and zoom 222 for Rocket League.

```powershell
.\desktop\out\VerticalStudio.exe 0 C:\Clips\Valorant.mp4 0 5 C:\Clips\preview.mp4 178 cpu
```

The arguments are layout, input, start seconds, duration seconds, output, optional zoom, optional CPU flag. A PNG destination requests one frame. WinForms executables may return control to an interactive shell before processing completes.

## Publishing and recovery

The platform indexes in `Publish.cs` are 0 YouTube, 1 Instagram and 2 TikTok. These indexes are unrelated to the game indexes. Changing the order would affect stored arrays, checkbox columns and provider dispatch.

- **Review.** Select one clip and one platform. Checkboxes record intent, not permission to submit all selected destinations. Direct API paths verify the saved identity before review. `FormatFor`, `NeedsCopy` and `PrepareCopy` determine what is sent. Compatible YouTube and TikTok exports pass through. Other inputs are scaled and padded. Instagram gets a temporary 720p/30 H.264 copy with CRF 23, a 3 Mbps cap, a 6 Mb buffer, AAC stereo and fast-start metadata. The cap is not a guaranteed average.
- **YouTube.** Desktop OAuth uses a loopback callback, state and PKCE. The app checks channel identity and requests read and upload access. The resumable upload carries the title, caption, visibility and audience. Scheduling requires private visibility and a local time more than ten minutes ahead. Acceptance does not establish public playback.
- **Instagram.** The main account path uses a numeric Instagram ID and Meta token. The code uses Graph v25 for the saved profile and v27 for the unified upload. Check the version constants when upgrading. The legacy Instagram path uses a different host. After confirmation, create one Reel container and send the bytes to the validated upload URL. A specific `ProcessingFailedError` can precede successful processing. Poll the same container at one-minute intervals up to five times. Only `FINISHED` permits publication. If still pending, save the ID, account, caption, format and next allowed check. Manual recovery verifies the account and requests confirmation. Do not reupload blindly. Old test drafts must remain unpublishable. Access block 200/5258005 is distinct from processing delay. Check the provider dashboard before changing credentials.
- **TikTok Studio.** The primary action starts a real upload to the account signed into the separate browser window. It is independent of the inbox API account. The helper checks the origin and upload path, selects a single file input and attempts to replace only empty or filename-derived descriptions. It verifies the caption twice and leaves custom edits alone. The user checks the account and audience and clicks Post. Browser fallback and manual paste remain available. A successful selection is not proof of a public post.
- **Inbox draft.** The secondary action uses TikTok OAuth and the video.upload permission. It starts an inbox upload, sends chunks, and copies the caption for the user. Finish in TikTok. No public Direct Post integration is configured.
- **Uncertain results.** A failed response after publication was requested can leave the result unknown. Check the provider before repeating an upload. The app cannot infer browser publication from a window closing. Use Mark posted to record it manually.

See [Publishing.txt](docs/Publishing.txt) for provider registration, callbacks and account setup. Follow current provider documentation when changing permissions.

## State and privacy

| Location | Purpose and migration notes |
| --- | --- |
| App folder, game subfolders | Writable preset files. Copy custom versions before upgrading. |
| App folder, Exports | Personal videos. The watcher writes one subfolder per game. Manual export can use another parent. |
| App folder, Auto Export | Processed.txt and Activity.txt contain local paths. Preserve the ledger when migrating the same library. The tray moves an existing shortcut between this folder and Windows Startup. |
| %LOCALAPPDATA%\heyjesse\Vertical Studio | Windows current-user protected account files, status data, browser profile and Posts. Different builds under the same Windows user share this location. |
| Posts | Plain JSON drafts and history. The draft key hashes filename, size and UTC modification time. Two folders with identical file metadata can share a draft. Clip replacement can create a new draft. |
| Temporary directory | Render intermediates and prepared web copies. The browser path cleans up matching old copies on later preparation. Check available disk space for large clips. |

Never attach raw account files, screenshots containing tokens, browser profiles or activity logs to a public issue. Disconnecting the API account does not sign the embedded browser out. Revoke access at the provider when required. The owner must supply independent developer credentials on a new machine.

## Tests and limits

The test runner generates two seconds of synthetic video and audio and works inside a fresh ignored cache directory. The watcher test creates a new queue, locks one file, verifies retry, restarts the queue and expects exactly two outputs. Probes verify the per-game frame sizes and rates. The format test verifies Instagram conversion and matching master pass-through. The compiled local WebView2 fixture checks filename replacement, one selected file and zero clicks on Post.

The publishing tests replace the HTTP handler with fake responses and use a separate account storage directory. A disposable test assembly accelerates the clock. It exercises the three transfer paths, a late Instagram result, five pending checks and saved-ID recovery. The release build keeps the one-minute interval. Test artifacts can be removed from the ignored cache after inspection.

Tests cannot establish live account access, provider approval, public playback quality, actual TikTok page compatibility, or whether the Valorant detector handles every HUD theme. Review real footage visually and use a separate account only with explicit authorization. Recheck provider policies and web selectors before a rollout.

## Where to extend

- New game support touches detection, labels, preset defaults, export folders, editor controls, watcher discovery, rendering and fixtures. Keep existing game indexes stable.
- A format change touches both direct upload and browser preparation. Update the review label, cache naming, pending-format guard, tests and operator guide together.
- A new destination needs account lifecycle, explicit review, error handling, draft migration, transfer tests and corresponding public privacy disclosures.
- Watcher activity, recovery guidance and synthetic visual regression coverage are available as described below. Additional private real-footage checks remain useful. Avoid silently expanding access to user data.

## Folder configuration · 2026-12-22

FolderSettings in Studio.cs loads ignored Folders.json beside the executables. Missing settings use the original paths. Save validates absolute paths, rejects overlapping source/export folders, checks source access and probes destination write access before atomically replacing settings. EditFolders holds the watcher mutex while editing and requires a running watcher to quit first. Settings are per installation. Restart other open editor instances after changing them.

The editor export destination, Open clips dialog, publisher entry points and watcher use the selected folders. Existing files stay in place. Auto Export startup validates folders before seeding. The default clips path retains Auto Export/Processed.txt. Other sources use Auto Export/Sources plus a SHA-256 directory name derived from the normalized uppercase absolute source path. This is a local naming key. Each new source is seeded on first watcher start, ignoring existing clips. Returning sources resume their ledger, including clips added while away. Changing only the destination does not change the ledger.

FindTools requires ffmpeg7.exe and ffprobe.exe in the same directory. Both entry points prefer app-local tools, then the newest complete Medal recorder directory. The editor shows an actionable missing-tool message and remains usable for settings. Render operations retry discovery. Auto Export shows setup failures visibly and exits. VerticalStudio.exe --settings opens folder recovery without requiring video tools. Malformed settings prompt recovery without silently overwriting the file on cancellation.

Settings.cs tests defaults, persistence, invalid and overlapping paths, failed-save preservation, source ledger identity and seeding, missing tools, incomplete recorder fallback and local-tool preference using isolated fixtures.

Verification for this update passed with desktop/build.ps1 and desktop/test.ps1 on Windows. Coverage includes both 1080p60 game exports, busy-file retry and restart deduplication, platform conversions, mocked publishing and pending recovery, and the local WebView2 caption fixture with one selected file and zero Post clicks. SettingsUI.cs uses an isolated mutex and temporary app directory to exercise Save, Cancel, malformed-settings recovery and the editor export destination. The captured Settings layout was inspected. No real provider uploads, installed watcher launch or startup changes were performed. Network-drive disconnects and alternate Windows DPI settings were not exercised.

## Deployment workflow · 2026-12-22

desktop/deploy.ps1 reads the owner-configured local Git key verticalstudio.deploypath or an explicit -Destination. It requires an existing installation, checks for running app processes before and after testing, then builds and runs the complete offline suite plus tests/Deploy.ps1. Install-StudioBuild copies only 16 known program and instruction files. It leaves presets, media, Folders.json, watcher history and shortcuts untouched. Backups remain under the installation's Update Backups directory. Copy hashes are verified, and copy failures trigger an attempted rollback. If a file lock also blocks rollback, use the retained backup after closing the process.

Deployment fixtures use synthetic files to verify replacement, backups, preservation of settings and media, rejection of identical build/install folders, and restoration of an earlier file after a later locked-file failure. The deployment command does not launch installed apps or change startup configuration. Such actions remain explicit maintenance operations when authorized. Keep the deployment destination and local audit reports out of commits.

The first owner-authorized deployment passed the Windows build, complete offline suite and deployment fixtures. All 16 installed program files were hash-verified and all eight audited preserved files retained their hashes before the watcher was restarted. Two existing shortcuts were corrected separately following an installation-folder rename. The restored watcher was verified through its process path and startup log. These were local deployment checks, with all provider tests still mocked.

## Preset references · 2026-12-22

ReferenceClip selects the first matching game video, sorted by path, under the app's Source Clips folder. ShowReference renders a still with the selected layout at the sample midpoint, capped at 21 seconds. It never assigns the editor's imported file. Shown and preset selection show references while no clip is imported, and Refresh preview also supports that state. Imported footage retains the existing preview and export path. Missing samples clear the previous image and show guidance. The old startup search for a specific recording suffix was removed.

tests/Reference.cs uses a real WinForms message loop and synthetic samples to verify startup, game selection, missing-sample behavior, prevention of reference export and preservation of an imported clip's preview. The harness uses Application.Run and awaits UI completion so asynchronous rendering resumes on the UI thread. Samples and captured reference frames remain in ignored test output.

The Windows build, full offline suite, reference UI tests and deployment fixtures passed, and the configured installation received hash-verified binaries. Computer-use permission blocked reopening the installed editor for visual inspection of the owner's samples. No provider uploads occurred.

Follow-up verification on 2026-12-22 resolved that outstanding visual check after the owner authorized correction of the local app permission. The installed editor displayed the Rocket League reference at 222% on startup, then displayed the Valorant reference at 178% after selection. Both filled the portrait preview with gameplay over the blurred background. No preset was saved, no clip was exported and no provider upload occurred. Permission files and backups remain local.

## Auto Export activity · 2026-12-22

Studio.cs contains ActivityItem, ActivitySnapshot and ActivityWindow. AutoQueue writes Activity.json beside its source-specific ledger using a temporary file and atomic replacement. State transitions persist immediately, render progress is throttled to once per second, and the loop refreshes the last reported state. Persistence errors are logged without failing the job. Processed.txt remains authoritative. Restart retains completion history, reconciles ledger-confirmed completion after interrupted snapshot writes, and rediscovers unfinished files. Changed or removed source identities leave the pending list. Up to 200 nonpending history entries are retained alongside all pending entries.

The editor opens a modal viewer and the tray reuses one modeless viewer. Neither launches another watcher. The view reads a snapshot every 1.5 seconds with delete sharing for atomic replacement, preserves selected rows, keeps the last readable rows on a read error, and shows an inactivity warning after 30 seconds without a write. That warning does not distinguish a stopped watcher from a long operation. Pause and clean shutdown are recorded explicitly. Historical seeded clips are not imported as completions. Show export uses the stored output path, with an existence check. Text log access remains available.

Watcher.cs covers waiting, live exporting status, locked-file failure with retry details, retry completion, saved output paths, restart history and deduplication, corrupt activity recovery, blocked snapshot writes, history retention and clean shutdown status. Activity.cs uses an isolated WinForms loop to check empty guidance, all four statuses, progress, selected failure details, pause, stale status and recovery from malformed JSON without modifying a processing ledger. The synthetic activity layout is captured for inspection. Activity data contains local filenames and errors and must remain ignored alongside other watcher state.

Final verification passed with desktop/deploy.ps1, including the Windows build, full offline suite and deployment preservation/rollback fixtures. The activity UI test also checks that refresh preserves scrolling through longer history. All 16 installed program files were hash-verified, and six audited settings, preset, sample and ledger files were unchanged. The installed editor's new button opened the activity window with correct empty-state guidance. No installed watcher was running before deployment and none was launched. Live queue status was exercised only with synthetic recordings, social tests remained mocked, and alternate DPI settings were not exercised.

## Publishing recovery and visual regression · 2026-12-22

Publish.RecoveryFor maps existing draft status strings and pending fields into user-facing states and next actions. Keep legacy phrases covered when changing Note messages. No new draft schema or account storage is introduced. The library adds status lines and View recovery, which selects the destination without network access. RecoveryPage prioritises uncertain outcomes and saved Instagram uploads. A local timer updates the check cooldown only. Recover invokes the existing ResumeReel path or opens a plain platform page, never the upload-preparation helper. The original review/start-over path remains available.

ResumeReel now records readiness before confirmation and retains the upload ID for unrecognised status values. Recognised published, expired and error statuses retain their existing resolution. The original identity comparison, one-minute cooldown, format guard, legacy-test guard, explicit confirmation and uncertain-publication record remain. Browser launch records Finish on platform, with no claim that a post succeeded. YouTube acceptance and manual Mark posted remain distinct from confirmed Instagram publication.

RecoveryUI.cs runs the actual recovery method with isolated draft/account storage and a strict mock HTTP handler. tests/recovery-ui.ps1 replaces only modal answers/notices in a disposable assembly so tests can decline and approve explicitly. It checks no resend during processing, cooldown, unknown-state retention, ready-state persistence, confirmation, lost publication response, account mismatch, legacy tests and expiry. Production keeps real dialogs. VisualRegression.cs calls the release renderer with generated colour-marker fixtures and checks pixels, crop limits, silent audio streams, 60 fps output and frame counts. It forces CPU encoding to keep the visual fixture reproducible. See tests/README.md for limits and artifacts.

Deployment verification on 2026-12-22 passed through desktop/deploy.ps1 after the owner confirmed the watcher had quit. The Windows build, full offline suite and deployment fixtures all passed. The configured installation received 16 hash-verified program files with backups. Seven audited local settings, presets, samples and watcher-history files were unchanged before restart. One watcher from the configured installation was restarted and a fresh activity snapshot reported Watching for new clips. Provider outcomes remain simulated, and no installed publisher account actions were performed.

## Layout designer and custom game routing · 2026-12-22

Studio is now partial; Layouts.cs contains CanvasPreset/LayoutElement version 1, LayoutLibrary, LayoutCanvas, LayoutDesigner and RenderLayout. Both executables compile this source and ship it under Instructions. Deployment now replaces 17 program/instruction files and preserves Layouts. Existing quick rendering and game indexes are unchanged. --designer opens the standalone designer; the quick editor passes a copy of its settings and only an actually imported clip.

LayoutLibrary uses GUID filenames, atomic JSON replacement and validated portrait/source rectangles. Images are copied to GUID PNGs under Layouts/Images. Save as creates a new ID; deleting assigned presets is rejected. Unreferenced images are retained for shared presets and undo. A malformed preset currently blocks library loading with an error; restore that local JSON rather than silently overwriting it. Never commit local layouts or assets.

Coordinates are 1080x1920 output and normalized 1920x1080 source. RenderLayout splits video for independent crops, scales/fits, applies effects, composites ordered layers and preserves optional audio. Text is rasterized to temporary PNGs, not interpolated into filters. Output uses scratch-and-move and collision suffixes. Chroma alignment rounds dimensions down to even pixels. GDI editing uses a selected frame and approximate blur; Preview export uses FFmpeg. No playback or keyframes exist. Copied Valorant quick layouts use a fixed HUD crop, not the adaptive feed mask.

AutoQueue snapshots Layouts/AutoExport.json at construction and loads the selected preset at job start. SaveRules takes the watcher mutex. Discovery includes root files and recognized direct game subfolders. Matching normalizes ASCII letters/digits, checks path components from filename upward and prefers the longest name. CustomGamesSeeded.txt beside the source ledger records newly enabled games; existing recordings are marked before processing. Built-in overrides do not seed again. Preset reassignment preserves ledger identity. Quick-editor multi-file batches do not consume custom rules.

Tests/Layouts.cs and layouts.ps1 use synthetic color fixtures, a real WinForms loop and an isolated assignment mutex. Coverage includes persistence, independent copies, validation, failed-save preservation, overlay copies, source crops, text, images, visibility, effects, fit, silent 1080p60 export, non-overwrite, first-game seeding, custom watcher rendering and restart/reassignment deduplication. UI checks exercise dragging, resizing, source reframing, undo/redo, element operations, stacking, locks and saving. Alternate DPI, hardware encoder quality and real-footage usability remain manual checks.

The Windows build and full offline suite passed for this update. Existing reference, visual geometry/feed, activity, settings, watcher, platform-format, mocked publishing/recovery and local WebView2 caption tests passed. No real provider upload occurred. The synthetic designer screenshot was inspected.

Local deployment passed through desktop/deploy.ps1, including the complete offline suite and preservation/rollback fixtures. All 17 program files were hash-verified with backups; eight audited local settings, presets, samples and history files were unchanged before restart. One installed watcher was restarted and reported Watching for new clips. No custom game assignments were added to the owner's installation automatically.

## Shared preset selector and crop templates · 2026-12-22

The main ComboBox preserves built-in indices 0/1 and appends CanvasPreset objects. RefreshPresetChoices preserves GUID selection and rereads the library on dropdown opening and after the modal designer closes. SavedPresetId selects a newly saved copy on return. Deleted selections fall back to a built-in. Front-screen Go/ShowReference route custom layouts through RenderLayout; reference footage remains separate from the imported file. Explicit custom selection survives import. A custom batch captures one layout snapshot for all clips; built-in batches keep game detection and now skip unknown files before indexing labels. Show files resolves the selected custom game's directory.

Detailed legacy controls are hidden on the main screen. Edit opens the designer. For built-ins, its Quick preset settings callback temporarily reparents the original controls into a modal settings form and restores them in finally. Save writes the original preset, Cancel restores it, and Reset defaults remains explicit. No built-in files are migrated or replaced by custom Save as.

LayoutElement adds optional AutoFeed=false, compatible with existing version-1 JSON. CropPreset provides Valorant automatic kill feed and Rocket League boost meter starting rectangles; Add crop... inserts either and supports undo. New FromLegacy Valorant copies preserve the automatic flag. AutoFeed is valid only for Video with Fit off. It scales the entire source HUD to the element box, then applies the detected-row alpha mask. Each visible feed gets temporary mask/command files and a unique overlay target, supporting multiple independent feeds. Hidden feeds do not scan. RenderLayout cleans intermediates on success or failure and retains the existing audio/export pipeline.

Feed accepts optional output-height and command-target arguments; defaults preserve the original renderer. FeedRow centralizes the unchanged accent thresholds for both render scans and approximate GDI editing previews. Active rows are bottom-aligned inside each output box. The live preview omits exact feathering and feed blur; use Preview export. Boost cropping does not read a number or add transparent segmentation. Defaults assume normalized 1920x1080 footage and may need HUD-specific adjustment.

Layouts.cs tests now exercise main-library refresh via the actual Save-as dialog, custom reference export guards, selection preservation, trimmed exports, selected custom batches, unknown-game skipping, deletion fallback, and quick settings cancel/save. HUD fixtures check zero/two/five rows, two differently positioned/resized feeds, independent command targets, exact still seeking, editing-preview rows, persistence/toggle behavior and the boost source crop. Designer tests insert both crop templates and undo them. Synthetic screenshots remain in ignored cache directories.

Delivery verification: desktop/deploy.ps1 passed the Windows build, full offline suite and deployment fixtures. All 17 program files were installed with verified hashes/backups and eight audited local files were preserved before restart. One installed watcher reported Watching for new clips. Front-screen, designer and HUD fixture images were inspected. No installed presets or game assignments were edited, and no live provider upload occurred.

## Built-in library and feed-content check · 2026-12-22

LayoutDesigner uses typed BuiltInLayout entries for games 0/1 ahead of saved CanvasPreset entries. ChoosePreset guards unsaved edits, reads current legacy settings and creates a new GUID copy. Save clears the transient built-in selection; built-ins cannot be deleted. The quick-settings callback takes the selected game, temporarily selects that game's original controls, then restores the main selection. No persistent schema migration is needed.

FeedRow retains the accent thresholds and additionally requires at least six bright neutral pixels in the downscaled row interior (minimum RGB above 170, channel spread below 50). This rejects flat accent bars observed in the owner's private Valorant source. It is shared by legacy export, custom export and approximate editing previews. Faint text, alternate HUD themes and unusual scaling remain potential detection limits.

Local real-footage checks used exact still renders at several timestamps: Valorant empty, one-, two- and four-entry states; Rocket League gameplay with the full boost meter. An additional two-frame-per-second detector scan covered the Valorant sample. These are sampled local checks, not full playback or provider tests. Private media and generated artifacts remain in ignored cache storage.

Deployment follow-up: desktop/deploy.ps1 passed the Windows build, full offline suite and preservation/rollback fixtures. The configured installation received 17 hash-verified program files with backups. All eight audited local preset, settings, sample and watcher-history files were unchanged before restart. One installed Auto Export instance restarted and reported Watching for new clips. No live provider uploads occurred.

## Designer references · 2026-12-22

LayoutDesigner keeps reference separate from clip; PreviewSource chooses the imported clip first. ShowReference uses CustomReferenceClip(model.Game), chooses min(duration/2, 21) seconds like the main reference, and reads a 960x540 editing frame. Startup, accepted library selection and NewLayout refresh references; imported footage bypasses this. Busy/Enabled prevent interaction or closing during frame loads. Missing/corrupt references clear images and show recovery guidance. Trim controls are disabled for references. Export permits an exact temporary preview still but requires an explicit clip for MP4. Preset persistence and Auto Export are unchanged.

Verification: the Windows build, complete offline suite and deployment preservation/rollback fixtures passed. All 17 program files were installed and hash-verified with backups. All nine audited local settings, presets, samples and history files retained their hashes before restarting one watcher. Provider tests were mocked; no live upload occurred. Installed visual inspection was not completed because the active full-screen game obscured the editor capture; synthetic UI and renderer checks passed.

Follow-up installed visual verification completed: the designer loaded the Rocket League reference on opening, switched automatically to Valorant, and loaded the saved custom Rocket League boost layout with the full meter visible. Portrait and source-crop panels showed the corresponding local samples, labelled as references with trim controls disabled. No clip was explicitly imported, no preset was modified and no export or upload was performed. This documentation-only follow-up did not require another build or deployment.

## Moving designer preview · 2026-12-22

LayoutPlayback owns one FFmpeg process per active preview, reading paced 30 fps 960x540 BGR24 frames on a worker task. A lock protects one pending Bitmap, its timestamp and completion/error state. Replaced pending images are disposed. A 33 ms WinForms timer transfers the latest image to the existing canvases, advances Frame/timeline and updates feed detection through LayoutCanvas. Pause kills only that decoder; its worker drains/finishes and disposes the process. No callback from an old decoder can replace the current frame. Form close disposes timer/frame and stops decoding.

Timeline uses 0..10000 normalized positions; dragging pauses and release reads a precise still. Frame input pauses when focused. Preset switches, new layouts, clip loads, refresh, exact preview/export and quick settings stop playback. References keep their MP4 guard; imported source and trim remain separate. Preview is silent and approximate, can drop frames under load, and spans the full source independently of trim. Full audio playback, keyframes and exact moving export preview remain outside this change.

Verification: desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. All 17 program files were hash-verified with backups; nine audited local settings, presets, samples and history files were unchanged before restarting one watcher. Installed local checks confirmed moving Rocket League boost and Valorant kill-feed references, pause and timeline seeking. No preset was changed and no live export/upload occurred during those UI checks. Provider tests remained mocked; alternate DPI and audio playback were not tested.

Test-harness note: earlier full runs stopped on unexpected unsaved edits in the built-in-library fixture; the focused layout group passed. That fixture now asserts clean state before switching and resets its temporary saved snapshot during failure cleanup, avoiding a modal hang. The diagnostic full deployment run passed; the earlier unexpected edit was not reproduced in that run.

## Shared audio/video preview and main controls · 2026-12-22

LayoutPlayback now decodes unpaced 30 fps frames and schedules them against PreviewAudio's Windows output position. With no audio it uses a Stopwatch. PreviewAudio decodes the first audio track with FFmpeg to 48 kHz stereo signed 16-bit PCM, resamples timestamp gaps, queues at most three 40 ms buffers and drains finished headers. Volume uses the opened waveOut handle, never a device ID or system mixer. Audio end continues the clock for remaining video. Pause/seek/close reset audio buffers and stop the owned audio/video decoders. Completion includes audio cleanup. No audio files are written to disk by playback.

Buffer ownership follows Microsoft's [waveOutWrite](https://learn.microsoft.com/en-us/windows/win32/api/mmeapi/nf-mmeapi-waveoutwrite) and [audio block lifecycle](https://learn.microsoft.com/en-us/windows/win32/multimedia/audio-data-blocks) contracts. PreviewSoundControls shares session-only settings, initially 50% and unmuted. No schema or deployment dependency changes are needed. Device removal, driver-specific failures and unusual timestamp discontinuities need further coverage; fallback guidance does not claim audio is audible.

The main screen keeps separate reference path/duration/game metadata, with its imported file still the export authority. A non-interactive LayoutCanvas overlays the exact still while playing/seeking. Preset changes, exact preview/export, batch, designer entry and close stop playback. Main sound controls refresh on returning from the designer. ReadPreviewBitmap is shared for still seeking. The exact legacy/custom renderers and export audio filters are unchanged.

Verification: desktop/deploy.ps1 passed the Windows build, full offline suite and deployment preservation/rollback fixtures. All 17 installed program files were hash-verified with backups, and nine audited local settings, presets, reference clips and history files were unchanged. One installed Auto Export process was restarted and reported Watching for new clips. Audio timing/output-handle tests used muted synthetic fixtures; provider tests were mocked. Audible output and hands-on installed UI checks are left to the owner under their current verification preference.

## Unified editor entry point · 2026-12-22

Studio.Main now calls CreateWorkspace for normal launch and --designer. This constructs LayoutDesigner with the Rocket League built-in and a quick-settings callback. The legacy Studio form remains an internal adapter for its original settings dialog and regression fixtures; it is not shown as a second editing window. Command-line renders, --settings, --publish and the watcher entry point remain intact.

LayoutDesigner owns the full edit/preview/export workflow and exposes publisher, Settings and activity toolbar actions. Preview export owns a PictureBox overlay on the existing canvas, disposed/hidden on source/layout/frame changes, Play and close. Unedited built-ins use Render and OutputName; edited/saved layouts use RenderLayout and LayoutLibrary.Output. Reference MP4 guards remain intact. LoadClip now reads/validates the frame before committing source state, preserving a previous valid source and trim on failure.

ImportClips serves Open clips and drag/drop. ExportBatch snapshots the current layout and destination, disables editing and shortcuts while working, and uses a same-window queue with stop-after-current-clip. Clean built-ins retain per-file detection; edited/custom layouts apply the snapshot. Per-file errors leave later jobs available. Completing/cancelling a batch preserves the imported source, trim and model. No watcher or preset schema changes. Publishing is still a separate explicit review workflow, never linked to batch export.

UnifiedWorkspace uses the production startup factory with isolated synthetic footage. It checks one editor window, toolbar access and minimum-size bounds, import recovery, preset saving, inline exact previews, trimmed export, batch routing/cancellation and preservation of editing state. Existing designer reference tests now assert an inline exact image and no extra window. The synthetic workspace screenshot was inspected. Alternate DPI and the owner's installed-app usability remain manual checks.

Verification: desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures on the final source. All 17 installed program files were hash-verified with backups; all nine audited local settings, preset, reference and watcher-state files were unchanged before restarting one installed Auto Export instance. Its fresh activity status reported Watching for new clips. Synthetic combined-editor screenshots were inspected; provider tests remained mocked and audio fixtures muted. Installed-app usability, audible output and alternate DPI remain owner/manual checks.

## Game-aware Auto Export · 2026-12-22

FolderSettings adds GameProcesses with default executable names for Valorant and Rocket League. The field initializer preserves compatibility with old folder-only JSON; settings validation accepts distinct executable basenames with optional .exe, rejects empty lists, paths and wildcards, and caps the list at 64 entries. Settings exposes the list alongside folder choices and keeps the existing watcher mutex requirement. Default detection uses Process.GetProcessesByName and disposes query handles without reading game memory or account state.

AutoQueue discovers clips normally while games run. GameWait checks all listed processes before a job and maintains a ten-second cooldown after detected activity or a check failure. WaitForGames records Waiting plus a reason without changing pending identity, retry deadlines, failure counts or the ledger. Retry explanations are retained in Pending when a game temporarily takes precedence. The loop preserves game-wait status in the tray and snapshot. Process query errors fail closed with guidance. Scan remains approximately every 2.5 seconds.

A thread-local AutoRenderGuard exists only around the watcher's synchronous per-clip probe/render. Run registers owned FFmpeg/FFprobe Process objects with the guard; a one-second timer checks games and stops those objects on deferral. No process-name-wide termination or game manipulation occurs. Guard checks also run before child starts and scratch-file promotion. Render and RenderLayout use CommitRender, with scratch cleanup on interruption; legacy Render now has a per-attempt finally for cleanup. The worker classifies a guarded interruption as Waiting and retries from the beginning later. Manual renders/previews have no guard. Disposal clears the thread-local scope and stops its monitor.

GameGate.cs uses isolated settings, generated footage, a uniquely named synthetic process and injected process observations. It covers default migration without rewrite, name validation, real process-name detection, waiting across restart, cooldown, legacy/custom mid-render cancellation and cleanup, resume/deduplication, inspection errors, pause/quit and a timer interrupt that leaves an unowned process alive. Existing watcher/layout fixtures inject no running games so they do not depend on the owner's game session. Settings and activity UI fixtures cover the process list and waiting guidance. Tests do not establish real-game FPS, all possible executable names or zero-latency interruption.

Verification: desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. All 17 program files were installed with verified hashes and retained backups. Eleven audited local settings, presets, media and watcher-state files were unchanged before starting one installed Auto Export process; its fresh snapshot reported Watching for new clips. The synthetic Settings screenshot was inspected. Game detection/interruption used synthetic processes and generated footage; provider tests remained mocked. Actual game FPS and installed-app usability remain owner checks.

## Unified application lifecycle · 2026-12-22

AppHost is the ApplicationContext for Studio.Main. A named application mutex enforces one instance; named AutoReset events Activate, Publish, Settings and Shutdown marshal requests through a UI timer. --background creates the tray and worker without the editor. --shutdown requests graceful exit; busy editor/publication or rejected close prompts can prevent shutdown. Hide to tray stops preview playback and retains the editor and worker. Settings waits for StopWorker, releases the watcher mutex on its owning UI thread, opens configuration, then restarts while preserving pause. The legacy watcher mutex prevents a second worker during migration.

Publish.StartStudio constructs StudioWindow in the same assembly and owns the window. The existing local WebView2 profile is reused; no profile is copied into the repository. Closing an assigned TikTok window warns about unfinished uploads. Publication remains explicit, with account review and no automatic Post click. The build ships one x64 executable plus WebView2 DLLs; renderer/browser subprocesses are expected.

Deployment backs up a fixed current/retired file list, removes obsolete binaries/dependencies with rollback, and redirects only exact matching legacy shortcuts in Desktop, Startup and installation Auto Export directories. Startup is not enabled by migration. Future deployments signal recognized unified installations to shut down and wait up to 60 seconds; unresolved prompts or active work block replacement.

AppHost.cs uses isolated folders and mutex names to test background startup, repeated activation, hide/reopen, configuration coordination, preserved pause, busy/close vetoes, shutdown signaling and waiting for automatic work. IntegratedBrowser.cs tests the real publisher-to-browser construction against a local HTML fixture, checks ownership and verifies one selected file and zero Post clicks. Its FormClosed cleanup is deferred to avoid recursive owner/owned-window closure; the initial test harness stack overflow was fixed and its targeted rerun passed.

Verification: Windows build and complete offline suite passed. Deployment fixtures passed after normalizing their expected shortcut path. The tested deployment functions installed 15 hash-verified program files after the full-suite run; 11 audited local files remained unchanged before restart. Existing startup shortcut now targets the main executable with --background; one installed application reports Watching for new clips. The editor and account windows were left closed for the owner's acceptance checks. No live provider upload was made.

## Simple review view and automatic stills · 2026-12-22

CreateWorkspace calls SetupSimpleUI on the same LayoutDesigner. Primary import/export/publishing controls stay visible; Edit layout toggles the existing library editing controls, interactive canvas and inspector column, while More tools expands secondary toolbar actions. View changes do not serialize or mutate presets, selected clips or trim. Direct designer fixtures retain their full-control view.

The 180 ms frameRefreshTimer coalesces paused numeric seeks and in-progress timeline dragging. AutoRefreshFrame allows one read at a time and validates revision, source, playback and disposal before adopting the bitmap; stale bitmaps are disposed. CancelFrameRefresh invalidates pending reads for playback, imports, references, exports and closing. Playback-driven Time updates do not queue still refreshes. The existing explicit exact-preview renderer remains under More tools.

Verification: desktop/deploy.ps1 completed the Windows build, full offline suite and deployment fixtures. All 15 installed program files matched build hashes. Numeric-time/drag refresh and simple/full view state tests passed; a synthetic screenshot was reviewed. Owner-authorized local cleanup verified backup contents against the program allowlist and executable .bak signatures, rejected linked directories, and removed only confirmed obsolete copies. One newest recovery backup remains; all 13 audited local user files were unchanged before background restart. No recordings or account windows were opened for manual acceptance.

## TikTok native caption input · 2026-12-22

FillCaption no longer selects a DOM Range or dispatches a synthetic paste. The selected state requests browser-native Ctrl+A, and the next script pass verifies focus, selection containment and full text before returning clear. Empty contenteditables request Input.insertText; textareas keep their native value setter/input event. Ctrl+A is excluded from the existing human-key stop detector alongside the automated Backspace. Unknown text, pointer/paste edits, ambiguous fields and navigation still stop replacement. Two matching checks remain required; Post is never automated.

The local HTML regression collapses programmatic selection to the caret on Backspace unless a trusted Ctrl+A occurred, reproducing the reported one-character deletion. It records trusted insertion and verifies one selected file and zero Post clicks. Live account/upload interaction is not part of this test.

Verification: desktop/deploy.ps1 completed the Windows build, complete offline suite and deployment fixtures. The native-input caption fixture passed with one selected file and zero Post clicks. Fifteen installed files were hash-verified; 13 audited user files stayed unchanged before background restart. The screenshot informed the failure hypothesis; the live TikTok editor was not inspected or uploaded to during this fix.

## Combined publishing · 2026-12-23

PublishSelectedAsync freezes the publisher UI, saves captions and preflights selected destinations into PublishTarget snapshots. PrepareSelected validates limits/audience, skips any status/history or pending Instagram container, and checks direct-account identities without sending footage. ReviewSelected presents the filename, ready/skipped targets, per-platform text and concrete publication behavior; Cancel sends nothing. Task.WhenAll runs only ready targets after explicit confirmation. RunSelected rechecks clip and direct-account identity, calls the existing format conversion and Social.Transfer, and persists independent results through Note. WaitingReel retains its caption, account, format, container and cooldown for existing recovery. Any attempted-but-unconfirmed transfer is Outcome unknown.

TikTok uses PrepareStudioVideo plus the existing in-process StartStudio; its caption and final Post boundary are unchanged. Its window remains interactive while the publisher awaits other destinations. Converted browser copies follow the existing temporary web-copy naming convention. The combined action has no automatic retry and skips prior actions on subsequent clicks; deliberate retries and YouTube scheduling stay in individual flows.

PublishAll.cs tests the actual combined review and orchestration with isolated account/draft storage, mocked HTTP and a stubbed browser handoff. It covers cancel, caption routing, outcomes, repeated clicks, pending recovery, partial failure, account changes, missing setup and changed clips. IntegratedBrowser.cs separately checks the real local WebView2 handoff while the publisher is disabled, with one selected file and zero Post clicks.

Verification: desktop/deploy.ps1 passed the Windows build, full offline suite and deployment fixtures. Combined review/result screenshots were inspected using synthetic data. All 15 installed program files matched build hashes, and 13 audited local user files remained unchanged before background restart. The newest recovery backup was retained. Provider results are mocked; real account posting was not performed.

## Close-to-tray lifecycle · 2026-12-23

LayoutDesigner.ConnectApp now accepts hide/toggle callbacks and stores hideToTray. FormClosing intercepts only UserClosing when hosted and not AppClosing, cancels closure and calls HideEditor before the busy/unsaved-close checks. This retains the editor instance, stops preview and leaves manual/background exports intact. Standalone test/designer forms, non-user close reasons and AppClosing are not intercepted. The AppHost close handler sees the cancelled user close and does not call Quit. The desktop Exit app button is removed. Explicit tray Exit and --shutdown keep their existing coordinated Quit path.

AppHost.cs verifies X with unsaved layout state, restoration of the same instance, X during synthetic busy editing, absence of the desktop exit button, and existing busy/worker shutdown protections. No real Task Manager termination or Windows sign-out is performed by the fixture.

Verification: the targeted AppHost fixture and desktop/deploy.ps1 Windows build/full offline/deployment suite passed. All 15 installed program files were hash-verified; 13 audited user files were unchanged before background restart. One current recovery backup remains. Task Manager termination and Windows sign-out were not exercised.

## Sign-in startup and YouTube defaults · 2026-12-23

The existing per-user Startup shortcut launches the installed VerticalStudio.exe with --background. The owner opted in; builds and tests must still avoid enabling startup in development checkouts. Publishing initializes and resets privacy/audience on SelectClip to Public / Not made for kids. Explicit overrides and private scheduling remain available. PublishAll checks initial/selection defaults, the mocked YouTube request body, cancel and explicit overrides.

Verification: desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment fixtures. The new default/request-body and explicit-override checks passed; the first fixture attempt placed its override check after intentionally changing the clip identity, and was corrected to run before that invalidation. All 15 installed program files matched the build and all 12 audited local files remained unchanged before background restart. The existing sign-in shortcut targets the installed executable with --background and has no disabled StartupApproved override. No reboot/sign-out or live upload was performed.

## Caption variation · 2026-12-23

CaptionSuggestions.Next selects unused opening/follow-up IDs from a finite pool and stores captionIdeas plus captionHooks in PostDraft. Recent per-draft and session openings are avoided when possible; all combinations must be used before resetting. suggestedTitle tracks generated YouTube titles independently of other platforms. Legacy variant/Hook are retained only to recognize old generated titles. Existing saved text is not regenerated on load. NextCaption saves edits, generates the selected platform, updates controls under loading and persists the result. New drafts start with distinct suggestions. No HTTP or footage analysis is involved.

Captions.cs checks entire pools, JSON round trips, no duplicate wording until exhaustion, bounds, game/platform tags, legacy null fields, other platform preservation and edited-title protection. PublishAll exercises the actual New suggestion handler and persisted draft. Hashtags are curated rather than claimed trending; TikTok's trend guide describes region/time-sensitive analytics: https://ads.tiktok.com/resources/help/article/how-to-use-trends .

Verification: focused caption checks and desktop/deploy.ps1 Windows build, full offline suite and deployment fixtures passed. Tests exercised all 1,792 game/generic wording combinations without repeats inside each pool, JSON history round trips and the actual suggestion button's persisted changes. The initial tag-count test was corrected to split all whitespace. Fifteen installed program files match build hashes; all 12 audited local files stayed unchanged before background restart. Retained the newest recovery backup. All provider tests were mocked or local fixtures; no live upload or installed-account UI acceptance was performed.

## Public distribution planning · 2026-12-23

Future release packaging should support downloading and running from GitHub without separate developer/AI setup. Current Medal video-tool discovery and WebView2 prerequisites still need a distribution audit; this goal does not mean today's build is already standalone. AI clip analysis is pending provider/hosting/funding decisions. Prefer a server-held provider credential over a key embedded in the public desktop client; plan server-enforced quotas, request limits and explicit media disclosure. Worldwide trends must retain source, time window and actual geographic coverage, with relevant-only suggestions when global trend evidence is unavailable. This is planning only; no backend or new upload path exists yet.

## AI planning stopped · 2026-12-23

The owner prefers no ongoing service costs and permits abandoning footage-based AI captions. The hosted-service proposal above is no longer active work. Keep the current local caption suggestions; no backend, provider credentials, AI uploads or new runtime dependencies were added. Reconsider AI only with an acceptable cost/setup approach and a new owner decision.

## Local highlight review · 2026-12-23

Layouts.cs contains HighlightDetector, HighlightWindows, ScanHighlights, SelectedHighlights, ExportHighlights and HighlightWindow inside Studio. The main toolbar opens the modal tool through ConfigureApp; the internal watcher finishes/stops and resumes after review closes. The editor's state remains intact. ScanHighlights holds the source read-only, validates identity/16:9 duration, and streams a 148x50 RGB kill-feed crop at 2 fps. FeedRow rejects flat accent bars; neutral-detail signatures detect changed rows and require a second stable sample, with a two-second event cooldown. HUD sensitivity is heuristic, no OCR/player identity. Padding merges overlaps; candidates split at 90 seconds and start Keep=false.

Review reuses LayoutPlayback and PreviewSoundControls, with full-source and approximate portrait tabs, a whole-VOD timeline, manual moments and numeric trims. Results are session-only and guarded on close. Export snapshots kept ranges, validates bounds/source identity, sorts and merges overlaps, renders matching software-encoded segments through existing Render/RenderLayout, then concatenates video and normalizes AAC audio. A unique destination scratch file is moved under AutoRenderGuard, preserving existing outputs. Temporary segments/masks are cleaned. Cancellation and configured game checks share the existing thread-local process guard, so only this task's video processes are stopped. No watcher ledger, publishing method or account data is used.

Verification: focused Highlights.cs checks and desktop/deploy.ps1 Windows build, complete offline suite and deployment fixtures passed. Synthetic tests cover scan timing/negative cues, padding/deduplication, explicit Keep, trim edits, playback, manual additions/removal, selected-only 1080p60 reel with audio, silent custom-layout output, cancellation before/during work, game gating and changed source. The review screenshot was inspected and a cramped splitter fixed before the final suite. Fifteen installed program files match build hashes; all 12 audited local files were preserved before background restart. Retained the latest recovery backup. No personal VOD accuracy test or live social upload was performed; installed UI acceptance remains with the owner.

## Banner-first highlight scanning · 2026-12-23

ScanHighlightCues now owns the guarded streaming path. ScanHighlights remains the feed wrapper; existing FeedRow/exported crop behavior is unchanged. Personal kill banner uses 4 fps, 96x96 RGB frames and the adjustable normalized 1080p rectangle from HighlightBannerCrop. KillBannerDetector uses per-channel local edge contrast, 2/3/4-frame persistence with one-pixel tolerance, central detail/sector coverage and centre-versus-surrounding density. Sensitivity changes thresholds; no skin-specific artwork is loaded. Two absent samples rearm, changed structure can retrigger after a two-second cooldown, and cue counts are not kill totals. Keep the 20,000-event bound and existing identity, cancellation, game-running and selected-only export guards.

HighlightWindow defaults to Personal kill banner and Balanced. The feed fallback restores the saved legacy feed rectangle. Edits survive mode switches within this window only; reset restores the selected mode's starting area. Controls are disabled during work; output-preset settings remain independent of scan crop. No new dependency, background service, account access or app-wide setting was added. See the research note for sources and known false positives/misses. Do not equate synthetic coverage with universal real-skin support.


Verification: focused highlight checks and desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. Banner coverage includes 144 synthetic shape/colour/scale combinations, animation/negative cues, 1080p/720p decoding, adjusted crop and cancellation. Reviewed the synthetic review-window screenshot. All 15 installed program files match the build and all 12 audited local files were preserved before background restart. Personal VOD/real-skin accuracy and alternate DPI remain unverified; provider tests used mocks/local fixtures, with no real social uploads.

## Section navigation and visual editor · 2026-12-23

SetupSimpleUI now calls SetupModernUI on the production LayoutDesigner. Legacy direct-constructor fixtures keep their original controls. A left sidebar and shell host the existing editor panels plus embedded TopLevel=false Publish and HighlightWindow forms; NavigateSection preserves instances, pauses preview, guards IsWorking and resizes/scrolls fixed content. Publishing is recreated after an export-folder change, saving drafts through its existing close handler. Full exit calls CloseSections; AppHost also honours close vetoes from hidden embedded forms. Ctrl shortcuts apply only in Editor; parent file drops route to Editor. Existing TikTok confirmation/WebView2 windows remain separate, with their close protections unchanged. StartStudio uses the top-level workspace as its owner when Publish is embedded. Disposed sections are recreated on navigation, including after an exit attempt closes one section but another vetoes shutdown.

AppHost.SuspendForHighlights waits for its worker to finish and releases its mutex; ResumeAfterHighlights restarts only when it had been running and restores manual pause. ToggleWorker explains the highlight pause. Tray settings reject busy embedded work. Tests cover retained review instances, busy navigation/exit and pause restoration. No second watcher is introduced; the constructor path alone does not start one.

PresetCard draws schematic geometry without reading recordings. Search/filter/grouping share the existing preset list and ChoosePreset guard. PresetFavourites atomically stores only favourite IDs in local Layouts/Library.json; preset filenames/schema and assignment IDs stay unchanged. Rename uses the same saved ID. The inspector reuses existing controls and event handlers in type-specific panels; coordinates and video adjustments sit in Advanced. LayoutCanvas.SnapPosition aligns drag translations to canvas/visible-element edges and centres with a screen-scaled tolerance; gold guides show alignment. Alt and the checkbox bypass snapping. Resizing/nudging and exact renderers remain unchanged.

Clips browsing runs off the UI thread, avoids descendant reparse directories and bounds traversal to 500 folders/5,000 media entries, displaying up to 200 by modification time. It never edits media. Sessions are retained only in memory; full project autosave/recovery is deferred. Narrow publishing panels scroll rather than dropping controls. Alternate DPI and installed-account acceptance still require manual evaluation.


Verification: focused workspace/lifecycle checks and the final desktop/deploy.ps1 run passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. Added coverage includes navigation state retention, favourite search/filter/persistence, contextual properties, snapping, closed-section reopening, blocked interaction during watcher handoff, busy publication/scan protection and restored manual pause. The local WebView2 fixture verified top-level ownership with the publisher embedded, one synthetic selected file and zero posts; the combined-publishing mock hook was updated for that ownership change. Reviewed synthetic UI screenshots and minimum-size bounds. All 15 installed program files match the current build; all 12 audited local files were preserved before restarting one background app. Installed-account acceptance and alternate DPI remain untested. No real provider upload occurred.
