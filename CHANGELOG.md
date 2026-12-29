# Vertical Studio change history

Read [project memory](PROJECT_MEMORY.md) for product decisions and [the handoff](desktop/HANDOFF.md) for implementation. For exact revisions see [main history](https://github.com/heyjessegg/vertical-studio/commits/main/). New entries go at the bottom. A, M and D mean added, modified and deleted.

## Baseline · 0794112

Published the Windows sources, layout presets, build instructions, synthetic tests and developer guide alongside the existing GitHub Pages site. The release workflow preserves local recordings and credentials.

## Portable project memory and automatic sync

Added project decisions, a cross-account starting prompt, per-clone Git automation, a staged-file privacy check and a change journal. The installed video editor and publishing behavior are unchanged.

## Configurable folders and setup checks · 2026-12-22

Added Settings for clips and export folders shared by the editor, publisher and Auto Export. Defaults retain the existing paths. Settings validate folder access and prevent overlapping inputs and outputs. Folder changes require Auto Export to quit first. New source folders ignore existing recordings on first watcher start, returning sources resume their history, and export-only changes preserve duplicate protection. Existing videos stay in place.

Unified video-tool discovery requires FFmpeg and FFprobe together and skips incomplete Medal recorder folders. Missing tools now produce recovery guidance while editor Settings remains available. Watcher startup reports folder and tool setup errors. Updated the README, operator guides and project memory.

Windows build and the full offline suite passed, including new folder persistence, validation, source-ledger, tool-discovery and Settings UI tests. Existing export, format, retry, duplicate, mocked publishing and local caption tests passed. Settings layout inspected. All social results were simulated. No live upload or installed-app update was performed. Alternate DPI settings and network-drive failures remain untested.

## Tested local deployment · 2026-12-22

Added an owner-configured local deployment workflow for every completed app update. The deployment command builds and runs the full offline suite and synthetic deployment checks, backs up program files, copies a fixed list of binaries and instructions, and verifies installed hashes. Presets, videos, folder settings and watcher history remain in place. The installation path stays in local Git configuration.

Build, offline suite and deployment fixtures passed. Deployed 16 verified program files to the owner's existing installation. All eight files in the preservation audit matched their original hashes before restarting the watcher. Corrected the existing startup and game-export shortcuts after an installation-folder rename, backed up those shortcuts, and verified the restored watcher process and startup log. No live provider upload occurred. Historical workspace contents were left intact.

## Restore preset reference previews · 2026-12-22

Replaced the startup lookup for one historical sample filename with game-based reference selection from local Source Clips. The portrait panel now previews the selected preset before importing a clip, updates when selecting another game, and supports Refresh preview for layout adjustments. Importing footage takes over the preview. Reference samples cannot be exported automatically, and missing samples show guidance.

Windows build, complete offline suite, new synthetic reference UI tests and deployment fixtures passed. Deployed and hash-verified the update while preserving installed samples and presets. Provider tests remained mocked. Computer-use permission blocked reopening the installed editor, so visual verification of the owner's reference footage remains outstanding.

Follow-up verification on 2026-12-22 completed the installed-app visual check after local app access was restored. Rocket League at 222% rendered on startup and selecting Valorant at 178% refreshed the portrait panel correctly. This was a local visual check using existing reference clips, with no exports or uploads. No application code changed and the build suite was not rerun for this documentation update.

## Auto Export activity view · 2026-12-22

Added Auto Export activity in the editor and replaced the tray's text-log shortcut with a live activity window. It shows waiting, exporting, completed and failed clips, progress, attempt counts, next retry times, failure details and saved export locations. The text log remains accessible. Local snapshots retain 200 recent historical entries plus current queued clips and display the last watcher update with an inactivity warning. Existing automatic retries, source stability checks and duplicate ledger remain authoritative. Old seeded recordings and historical exports are not reconstructed into the new view.

Added synthetic checks for status transitions, locked-file failures and recovery, completed output paths, restart history, unreadable and blocked snapshot recovery, bounded history, stopped status and activity-window behavior. Existing game exports, reference previews, folder settings, format conversion, mocked provider flows and local caption checks passed. No live provider uploads occurred.

The final Windows build, complete offline suite and deployment fixtures passed. Deployed and hash-verified all 16 program files in the configured installation. Six audited settings, preset, sample and ledger files retained their hashes. Opened the installed editor and verified the activity button and empty activity window. Queue transitions and failure recovery were tested with synthetic fixtures. The installed watcher was already stopped and was left stopped. Alternate Windows DPI settings remain untested.

## Publishing recovery and visual regression · 2026-12-22

The publishing library now shows destination status labels and View recovery. Saved Instagram uploads have a dedicated check/review action with a visible cooldown and guidance for Processing, Ready for review and Access blocked. Outcome unknown directs the creator to verify the original platform account before another upload. Unknown Instagram status values retain the saved upload ID. Saved-caption review, original-account checks, explicit publication, legacy-test rejection and duplicate warnings remain in place. Browser/inbox workflows show Finish on platform, while YouTube acceptance and manual completion have distinct labels.

Added isolated mocked recovery UI tests for no-resend status checks, cooldown, unknown status, saved readiness, declined/approved publication, lost publication response, account mismatch and expiry. Added generated visual fixtures for both gameplay crops, empty/two/five-row Valorant feeds, valid and invalid crop limits, silent sources and 24/30/59.94 fps input conversion to 60 fps. The Windows build and complete offline suite passed. Captured recovery layout and synthetic feed contact sheet inspected. No personal footage was added and no real provider upload or publication occurred. GPU encoding, variable-frame-rate inputs, alternate DPI settings and all real HUD themes remain outside this new coverage.

Owner-confirmed deployment completed after Auto Export quit. desktop/deploy.ps1 reran the Windows build, full offline suite and deployment fixtures successfully, then backed up and hash-verified all 16 installed program files. Seven audited settings, preset, reference sample and watcher-history files retained their hashes before restart. Restarted the installed watcher and verified one instance with a fresh Watching for new clips activity snapshot. No live provider actions occurred.

## Visual designer, named presets and custom game Auto Export · 2026-12-22

Added an original local Layout designer inspired by reusable crop layers and named templates. It supports independent source crops, drag/resize, numeric positioning, text and image overlays, layer order, visibility, locking, duplication/deletion, undo/redo, named Save/Save as, exact still previews and trimmed 1080p60 exports. Existing quick presets and their reference previews remain available.

Added per-game Auto Export preset assignments, custom game discovery and first-game seeding. Assignment changes require the watcher to quit; saved edits apply to the next clip. Restart and reassignment retain duplicate protection. Custom presets, copied images and rules remain local in Layouts and survive deployment. Updated build, deployment and test integration, operator documentation and project memory.

Windows build and full offline suite passed, including synthetic custom rendering, persistence, source reframing and resize UI checks, custom watcher seeding and restart/reassignment deduplication. Existing settings, reference previews, game geometry/feed, activity, watcher retries, platform formats, mocked recovery/publishing and local caption tests passed. Inspected the synthetic designer screenshot. No real provider uploads occurred. Live canvas blur is approximate, editing uses still frames, and copied Valorant presets have a fixed HUD crop. Playback, keyframes, safe zones, other DPI scales and real-footage usability remain future work or manual checks.

Deployment completed through desktop/deploy.ps1: the full offline suite and preservation/rollback fixtures passed again, all 17 installed program files were hash-verified with backups, and eight audited local files retained their hashes. Restarted one watcher from the configured installation and verified Watching for new clips. No game assignments or existing presets were changed during deployment.

## Shared preset dropdown and reusable HUD crops · 2026-12-22

Connected the main editor and designer to one saved-preset library. Saved and renamed layouts appear in the main dropdown; returning from the designer selects the saved copy. Main preview, reference samples, trimming, exports and custom batches use that layout. Importing footage keeps an explicitly selected custom preset. Built-in batches retain game detection and safely skip unknown games. Moved detailed settings off the front screen; original controls remain under Quick preset settings in the designer.

Added Add crop... templates for Valorant automatic kill feed and Rocket League boost meter. Both are independent elements with editable source/output rectangles. Automatic feed elements reuse the existing detector, hide empty rows and independently bottom-align active rows after movement/resizing. Detection can be toggled, and new Valorant copies preserve it. Existing saved fixed crops and the original Rocket League preset are unchanged. Custom layouts containing these elements also work with assigned Auto Export.

Targeted generated-footage and WinForms checks passed for actual designer Save as returning to the main dropdown, selection preservation, reference export guards, trimmed export pixels, custom batches, deletion fallback and quick-settings cancel/save. HUD fixtures passed zero/two/five-row checks, independent feed positions/sizes, exact still seeking, editing preview, persistence/toggling and boost crop placement. Updated operator guides, README, project memory and engineering handoff. Real HUD scale/theme compatibility still needs private visual review; the editing preview approximates detection/edges and blur. No real provider uploads were used.

Final verification passed through desktop/deploy.ps1: Windows build, the complete offline suite and preservation/rollback fixtures. All 17 installed program files were hash-verified with backups. Eight audited local preset, settings, sample and watcher-history files retained their hashes before restart. One installed watcher restarted and reported Watching for new clips. Synthetic front-screen, designer and HUD outputs were inspected. Provider tests remained mocked; no live social uploads or personal media were added to GitHub.

## Built-in designer presets and real-footage HUD check · 2026-12-22

Added permanent Valorant and Rocket League entries to the designer preset library. Selecting one creates an editable copy of the saved quick settings; saving adds an independent preset while preserving the originals. Quick preset settings follows the game selected in the designer.

Owner-authorized local source review found an empty red bar falsely detected as a Valorant kill entry. Detection now requires bright text/icon detail alongside row colour. Exact sampled stills retain real entries and hide the empty bar. The Rocket League boost crop contained the full meter in sampled gameplay frames and needed no coordinate change. Private footage and review outputs remain local.

Windows build, targeted layout checks and the full offline suite passed, including permanent library entries, switching, independent saves, blank-bar rejection, feed transitions, boost cropping, export geometry, watcher deduplication and mocked publishing. No provider upload occurred. Real-footage checks were sampled stills and a low-rate detector scan, not full playback; other HUD scales/themes remain unverified.

Deployment follow-up: desktop/deploy.ps1 passed the Windows build, full offline suite and preservation/rollback fixtures. The configured installation received 17 hash-verified program files with backups. All eight audited local preset, settings, sample and watcher-history files were unchanged before restart. One installed Auto Export instance restarted and reported Watching for new clips. No live provider uploads occurred.

## Automatic designer reference previews · 2026-12-22

The layout designer now loads a local reference on opening and when selecting a built-in or saved preset, using the preset game to find a Source Clips sample. It displays the reference on the portrait and source-crop panels. Reference frames support editing and exact previews but cannot be exported as MP4 without explicitly opening a clip. Imported footage and trim survive preset changes. Missing or unreadable samples clear the old image and show guidance. Preset JSON and Auto Export behavior are unchanged.

Added synthetic designer checks for startup, built-in/custom reference switching, exact preview, missing/corrupt samples, accidental-export protection and imported clip/trim preservation. Updated operator instructions, project memory and engineering handoff.

Verification: the Windows build, complete offline suite and deployment preservation/rollback fixtures passed. All 17 program files were installed and hash-verified with backups. All nine audited local settings, presets, samples and history files retained their hashes before restarting one watcher. Provider tests were mocked; no live upload occurred. Installed visual inspection was not completed because the active full-screen game obscured the editor capture; synthetic UI and renderer checks passed.

Follow-up installed visual verification completed: the designer loaded the Rocket League reference on opening, switched automatically to Valorant, and loaded the saved custom Rocket League boost layout with the full meter visible. Portrait and source-crop panels showed the corresponding local samples, labelled as references with trim controls disabled. No clip was explicitly imported, no preset was modified and no export or upload was performed. This documentation-only follow-up did not require another build or deployment.

## Designer playback and timeline · 2026-12-22

Added Play/Pause, a seekable timeline and elapsed/total time to the layout designer. Silent 30 fps previews update both the portrait and source panel, including automatic kill-feed visibility and boost crops. Elements remain editable while playing. Scrubbing pauses and reads the selected frame; Play at the end restarts. Reference previews remain protected from MP4 export, and export trim is unchanged.

Playback retains only the latest decoded frame and stops its owned FFmpeg decoder on pause, source/preset changes, exact preview/export and close. Errors return the UI to a paused state. Editing blur and feed edges remain approximate; exact previews and export rendering are unchanged. Audio preview and keyframes are not included.

Added synthetic checks for frame/time advancement, changing feed rows, pause stability, seeking, end/replay, reference safety, decoder failure and cleanup. Updated the operator guide, README, project memory and engineering handoff.

Verification: desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. All 17 program files were hash-verified with backups; nine audited local settings, presets, samples and history files were unchanged before restarting one watcher. Installed local checks confirmed moving Rocket League boost and Valorant kill-feed references, pause and timeline seeking. No preset was changed and no live export/upload occurred during those UI checks. Provider tests remained mocked; alternate DPI and audio playback were not tested.

## Preview audio and main-screen playback · 2026-12-22

Added preview audio, Mute/Unmute and a volume slider to the layout designer, plus Play/Pause, a timeline and the same sound controls on the main screen. Session-only preview volume starts at 50% and does not change system volume, presets, source recordings or exported audio. Audio follows the first track; silent clips still play, and audio startup failures provide fallback guidance.

Both screens use a shared audio-clock-driven preview engine with bounded PCM/video buffers. Pause, seek, preset/source changes, export, designer entry and close stop the owned decoders. The main moving canvas is read-only; references remain protected from MP4 export and imported trim remains intact. Exact renderers and export audio filters are unchanged.

Added muted synthetic audio/video timing, seek-offset, volume and cleanup checks, plus main-screen playback, sound-control, trim/export guard and close tests. Updated operator guides, README, project memory and handoff.

Verification: desktop/deploy.ps1 passed the Windows build, full offline suite and deployment preservation/rollback fixtures. All 17 installed program files were hash-verified with backups, and nine audited local settings, presets, reference clips and history files were unchanged. One installed Auto Export process was restarted and reported Watching for new clips. Audio timing/output-handle tests used muted synthetic fixtures; provider tests were mocked. Audible output and hands-on installed UI checks are left to the owner under their current verification preference.

## One workspace for editing, playback and export · 2026-12-22

Vertical Studio now opens directly into one editor with the preset library, draggable portrait elements, source crop/properties, playback/audio, timeline, trim and export controls. Publish clips, Settings and Auto Export tools are available from the toolbar. Existing --designer shortcuts open the same workspace. Exact still previews appear inside the portrait instead of opening another window.

Saved presets are selected immediately. Original built-ins retain their renderer and output naming; edited layouts export the current arrangement. Multi-file imports retain full-clip batch export with progress, per-file failures and stop-after-current-clip, preserving the current editing source and trim. Failed single imports preserve the previous valid editing state. Presets, recordings, account state and Auto Export rules are unchanged.

Added synthetic integration coverage for startup, controls, sizing, import recovery, saving, inline previews, trimmed exports, batch routing/cancellation and editing-state preservation. Updated README, operator instructions, project memory and handoff.

Verification: desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures on the final source. All 17 installed program files were hash-verified with backups; all nine audited local settings, preset, reference and watcher-state files were unchanged before restarting one installed Auto Export instance. Its fresh activity status reported Watching for new clips. Synthetic combined-editor screenshots were inspected; provider tests remained mocked and audio fixtures muted. Installed-app usability, audible output and alternate DPI remain owner/manual checks.

## Defer automatic exports until games close · 2026-12-22

Auto Export now queues clips while a configured game is running, including minimized games, and resumes after a short cooldown. Valorant and Rocket League are covered by default. Settings accepts additional game executable names; activity and tray status explain why exports are waiting. Existing folder settings inherit defaults without being rewritten.

Reopening a game stops only the watcher's owned video-tool processes and leaves unfinished jobs queued to restart later. Scratch files are cleaned, sources remain intact and deferral does not count as failure or completion. Custom layouts receive the same protection. Manual exports, seeding, retries, pause/quit and duplicate protection remain available. Process-check errors also defer work. Detection is polled and other games require their executable names in Settings.

Added synthetic process/queue coverage for detection, restart, cooldown, interruption, cleanup, resume, deduplication and error recovery, with Settings/activity UI checks. Updated operator guides, README, project memory and engineering handoff.

Verification: desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. All 17 program files were installed with verified hashes and retained backups. Eleven audited local settings, presets, media and watcher-state files were unchanged before starting one installed Auto Export process; its fresh snapshot reported Watching for new clips. The synthetic Settings screenshot was inspected. Game detection/interruption used synthetic processes and generated footage; provider tests remained mocked. Actual game FPS and installed-app usability remain owner checks.

## One application for editing, Auto Export and publishing · 2026-12-22

Replaced the three application executables with VerticalStudio.exe containing the editor, internal Auto Export worker and owned TikTok browser window. Normal launch starts the worker; --background starts in the tray. Reopening restores the existing editor. Hide to tray keeps automatic exports running; Exit app and the main close button coordinate shutdown after the current automatic clip, respecting unsaved layouts and busy publishing. Settings and game assignments stop/restart the worker automatically while preserving pause. Game-aware waiting and explicit publication remain intact.

The updater can request graceful shutdown, backs up/removes known legacy program files and migrates existing matching shortcuts without enabling startup. WebView2 dependencies now live beside the main executable. Local presets, videos, history and account/browser state stay in place. Updated operator guides, architecture notes, project memory and maintenance workflow.

Windows build and the complete offline suite passed, including isolated lifecycle/shutdown checks, playback/audio, both games' crops/exports, game-aware deferral, mocked publishing recovery and the integrated local WebView2 caption fixture (one file, zero Post clicks). An initial test cleanup stack overflow was corrected by deferring owner closure. Deployment fixtures passed after normalizing the expected shortcut path; they cover retirement backups, locked-file rollback, preserved data and shortcut migration. The deployment command completed build/offline checks; after correcting the fixture assertion, its tested install/shortcut functions completed installation. Fifteen installed program files were hash-verified; all eleven audited local files matched before restart. One installed VerticalStudio.exe --background is running with a fresh Watching for new clips status. No live provider upload occurred. Installed editor/account UI acceptance remains with the owner.

## Simpler review screen and automatic preview refresh · 2026-12-22

The default editor now focuses on preset selection, a larger preview, playback/trim and export. Edit layout reveals the existing editing tools; Done editing returns without changing the clip, trim or layout. More tools reveals undo/redo, exact preview, Settings and Auto Export controls. The review canvas ignores accidental layout-edit keys. Preview Time changes and timeline dragging refresh paused frames automatically, coalescing rapid requests and discarding stale frames. Play/audio remain explicit and exact export preview remains available.

Windows build, full offline suite and deployment fixtures passed on the final code. Synthetic checks cover automatic numeric seeks, refresh during dragging, current-frame content, view switching without state changes, review keyboard protection, playback/audio, crop presets, exports, game-aware waiting and mocked publication. The simple-screen screenshot was inspected. Fifteen installed program files match the tested build. Removed 28 verified obsolete backup files/folders (about 26 MiB), retaining one recent recovery backup; only the working executable and that recovery copy remain. All 13 audited user files, including settings, presets, reference images, media and history, were unchanged before background restart. Updated guides and project memory. No live provider upload or manual installed-editor review was performed.

## Replace TikTok filename captions through native input · 2026-12-22

Addressed a reported Description containing the video filename with its final character missing. The caption helper now requests native Ctrl+A, verifies the complete selection, clears it and inserts the intended caption through browser input. This replaces the DOM Range/synthetic-paste sequence that can lose selection in a controlled editor. Unknown descriptions and human edits still stop automatic replacement; bounded attempts, two-match verification and manual Post remain. Added manual recovery guidance without requiring another upload.

The local caption regression simulates lost programmatic selection and requires native selection and trusted insertion. Windows build, full offline suite and deployment fixtures passed; the local browser test verified the intended caption, one selected file and zero Post clicks. Fifteen installed program files were hash-verified and all 13 audited local user files were unchanged before background restart. Kept the latest recovery backup and removed the superseded program backup under the owner's cleanup preference. No live TikTok upload or account interaction was performed; the owner's live caption check remains outstanding.

## Publish selected platforms in one action · 2026-12-23

Added Publish selected platforms beneath the publishing library for the current clip. One review lists each ready account, platform caption, YouTube title/visibility/audience and expected outcome. Confirm starts independent YouTube uploads and Instagram publication through connected accounts, plus TikTok Studio with its existing final Post click as chosen by the owner. Missing setup and previous/saved uploads are shown as skipped. Existing single-platform actions, scheduling and recovery remain available.

Account and clip identity are rechecked before sending. Results remain per destination; a partial failure never resends a successful destination. Pending Instagram processing retains its saved container and recovery data. A browser handoff is labelled Finish on platform, and private YouTube uploads retain their chosen visibility. Auto Export remains local and unrelated to publishing.

Windows build, complete offline suite and deployment fixtures passed. New mocked integration checks cover combined review/cancel, caption routing, partial outcomes, repeat-click duplicate protection, saved uploads, account changes, changed clips, missing setup and busy-close protection. The local WebView2 fixture confirms TikTok stays enabled while the publisher is busy, with one selected file and zero Post clicks. Synthetic review/result screenshots were inspected. Fifteen installed program files match build hashes; all 13 audited user files were unchanged before background restart. Retained the newest recovery backup. Docs and project memory updated. No live provider upload or post was made; installed-account acceptance remains the owner's check.

## Main-window X minimizes to tray · 2026-12-23

Closing the hosted editor with X or Alt+F4 now hides it to the tray, pauses preview playback and keeps Auto Export and the in-memory editing session alive. Reopening the shortcut or double-clicking the tray icon restores the same editor and unsaved layout. Removed the desktop Exit app button; Exit Vertical Studio in the tray remains the normal full-exit action. Explicit tray exit and updater shutdown retain unsaved-work, busy-tool and current-export protections. Secondary windows keep their existing close behavior.

The targeted lifecycle fixture and full Windows build/offline/deployment suite passed. New checks cover user close with unsaved edits, reopening, a synthetic busy editor and absence of the desktop exit button, alongside existing shutdown protections. Fifteen program files were installed with hash verification; all 13 audited user files were unchanged before background restart. Retained one current recovery backup and updated operator/developer guides and project memory. No real Task Manager termination, Windows sign-out or live provider upload was performed.

## YouTube defaults and sign-in startup · 2026-12-23

YouTube Edit and Share now starts each selected clip at Public and Not made for kids. Both settings remain editable before individual or combined review; existing posts are unchanged and Private still supports scheduling. Confirmed the owner's existing Windows sign-in shortcut starts the installed application hidden in the tray with Auto Export; game-aware waiting remains active.

Windows build, full offline suite and deployment fixtures passed, including the new default/reset/request-body and explicit-override checks, existing private scheduling, tray lifecycle and playback/export tests. Deployed 15 hash-verified program files, preserved all 12 audited local files, retained the newest recovery backup and restarted the app in the background. Updated guides and project memory. No reboot/sign-out or live social upload was performed.

## More varied captions and hashtags · 2026-12-23

Replaced the five-caption cycle with 640 wording combinations each for Valorant and Rocket League, and 512 generic combinations. New suggestion remembers combinations per clip across restarts and avoids recent openings where possible. Five game/platform hashtags vary with each suggestion. Edited titles and other platforms' captions are preserved; existing drafts change only on request. Suggestions remain local and editable, without footage analysis or live trend claims.

Focused caption checks, Windows build, complete offline suite and deployment fixtures passed. The actual suggestion handler and saved history were tested alongside existing publishing/recovery, playback, exports and local TikTok caption checks. Deployed 15 hash-verified files and preserved all 12 audited local files. Retained the latest recovery backup and restarted Auto Export in the tray. No live upload occurred.

## Public-release requirements recorded · 2026-12-23

Recorded the owner's download-and-run GitHub distribution goal and Worldwide hashtag targeting for future updates. Documented the proposed hosted AI architecture, unresolved funding/access decisions, and current packaging prerequisites. No application behavior changed and no AI uploads occurred. Documentation diff checked; no desktop build or deployment was needed.

## Withdraw hosted AI caption plan · 2026-12-23

Recorded the preference to avoid ongoing costs and stopped the proposed footage-analysis/trend service work. Existing local caption suggestions remain available. Documentation-only change: diff checks passed; no application rebuild or deployment was needed.

## Local Valorant highlight reel review · 2026-12-23

Added Create highlight reel to the editor. Open a finished Valorant VOD to scan kill-feed activity locally, review candidate moments with audio, adjust trim times, add/remove moments and explicitly tick Keep. Adjustable padding and detection crop help different footage. Built-in/saved Valorant layouts and a portrait preview are available. Export combines only kept ranges into one chronological 1080p60 reel; overlaps appear once. No AI service, account or ongoing fee is involved.

Candidates are heuristic feed activity, not confirmed personal kills. The review is session-only with discard warnings. Auto Export pauses while the tool is open and resumes afterward; configured games block or interrupt scan/render work. Cancellation cleans unfinished reel files; originals and existing exports remain intact.

Focused synthetic highlight checks, Windows build, complete offline suite and deployment fixtures passed. Reviewed the synthetic UI screenshot. Deployed 15 hash-verified program files and preserved all 12 audited local files before restarting Auto Export in the tray. Retained the latest recovery backup and updated guides/project memory. Personal VOD detection accuracy remains unverified; no live provider upload occurred.

## Personal kill-banner highlight detection · 2026-12-23

Create highlight reel now defaults to the bottom-centre personal kill banner. A local contrast/persistence detector handles varying shapes and colours without a skin image library. Added sensitivity choices, an adjustable normalized scan area, reset and the existing kill-feed scanner as an explicit fallback. Each mode retains its own crop during the review session. Review, Keep selection, local reel export and the original automatic-feed crops remain unchanged.

Researched the public banner catalogue, component guide and a banner designer's technical-template examples; sources and limitations are recorded in desktop/docs/Valorant Banner Research.md. Shared placement supports this approach but does not prove every skin/upgrade works. No game artwork, private footage or model download is bundled. Real-skin accuracy remains unverified; scenes, overlays, spectator footage and fast/faint animations can cause misses or false candidates.

Verification: focused highlight checks and desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. Banner coverage includes 144 synthetic shape/colour/scale combinations, animation/negative cues, 1080p/720p decoding, adjusted crop and cancellation. Reviewed the synthetic review-window screenshot. All 15 installed program files match the build and all 12 audited local files were preserved before background restart. Personal VOD/real-skin accuracy and alternate DPI remain unverified; provider tests used mocks/local fixtures, with no real social uploads.

## Clearer navigation and visual preset editing · 2026-12-23

Added a sidebar for Clips, Editor, Highlights and Publishing, keeping editing/review sessions in one application window. Settings, Activity and Auto Export status remain accessible. Highlights coordinates worker suspension/resume; busy work and publication keep their navigation/exit protections.

Replaced the normal preset dropdown with schematic portrait cards grouped by game, search, category/favourite filters and save/copy/rename/delete controls. Added a single Add element menu, properties for the selected element, Advanced positioning and optional edge/centre snapping with guides. Retained built-in/custom rendering, crop presets, source references, audio, trims, batching and explicit publishing. Favourites stay local; media and account data are not included in the repository. This retains sessions across navigation, not across full exit or crashes.

Verification: focused workspace/lifecycle checks and the final desktop/deploy.ps1 run passed the Windows build, complete offline suite and deployment preservation/rollback fixtures. Added coverage includes navigation state retention, favourite search/filter/persistence, contextual properties, snapping, closed-section reopening, blocked interaction during watcher handoff, busy publication/scan protection and restored manual pause. The local WebView2 fixture verified top-level ownership with the publisher embedded, one synthetic selected file and zero posts; the combined-publishing mock hook was updated for that ownership change. Reviewed synthetic UI screenshots and minimum-size bounds. All 15 installed program files match the current build; all 12 audited local files were preserved before restarting one background app. Installed-account acceptance and alternate DPI remain untested. No real provider upload occurred.

## Visual timeline and saved projects · 2026-12-23

Added a thumbnail timeline with draggable start/end handles, shaded excluded footage, numeric/keyboard precision and markers for highlights from the same source. Whole-source playback and reference-only safeguards remain intact. Added separate project Save/Save as/Open/New actions and Ctrl+S shortcuts; preset-library buttons continue to save reusable presets. Projects retain source identity, layout and built-in renderer settings, trims/position and highlight review/scan choices, without copying media or including publishing/account state.

Automatic local recovery checkpoints idle editing every ten seconds, before manual export and on full exit. Continue editing offers restoration without restarting playback, scans or exports. Atomic writes retain a last-good backup; pending recovery is protected until the user chooses a session. Missing/changed recordings can be relinked to matching originals, and missing assets or failed restores leave current work intact. Projects remain private and are explicitly covered by deployment preservation fixtures. Updated operator docs, sync guidance and project memory. Waveforms, split editing and keyframes remain outside this update.


Verification: focused project fixtures and the final desktop/deploy.ps1 run passed the Windows build, complete offline suite and deployment preservation/rollback checks. Coverage includes atomic/locked-file saves, corrupt-primary backup recovery, pending-recovery protection, invalid trim/format rejection, missing sources/assets, restored selected highlight and edit times, renderer settings, handle/keyboard/numeric synchronization, thumbnails and reference safeguards. Existing editor/audio/render/watcher/publishing fixtures passed; provider results used mocks and the local browser fixture, with zero live uploads. Inspected the synthetic timeline screenshot. All 15 installed program files match the final build and all 12 audited local files were preserved; one background app restarted and reported Watching for new clips. Installed UI acceptance remains with the owner; alternate DPI and real crash/power-loss hardware tests were not performed.


## Split clips and remove sections · 2026-12-23

Added Split, Delete/Restore section, Undo/Redo cut and Reset cuts to the timeline. Removed footage remains visibly marked and recoverable; originals stay unchanged. After splitting, playback previews kept ranges within the trim and Export MP4 joins those ranges in source order with the current layout and audio. Single-source cuts are saved in project/recovery version 2; existing version 1 projects remain readable. Presets, batch exports and Auto Export remain independent. Updated guides and project memory, with synthetic colour/tone and UI tests covering the new workflow.


Verification: focused cut fixtures and desktop/deploy.ps1 passed the Windows build, complete offline suite and deployment preservation/rollback checks. Synthetic exports verified retained video colours/audio tones, chronological joining, 1080p60, trimmed duration, silent footage, built-in rendering and existing-file protection; the editor Export MP4 action was exercised with cuts. UI checks covered preview skipping, undo/redo/reset, project/recovery migration and minimum-width controls. Existing playback/audio, presets, highlights, watcher and mocked publishing checks passed. Reviewed the synthetic timeline screenshot. All 15 installed program files match the final build, all 12 audited local files were preserved, and one background app restarted with Watching for new clips. No live provider upload or personal-recording test was performed; alternate DPI and large 200-section real-VOD performance remain unverified.

## Review cards, publishing previews and portable setup · 2026-12-24

Added paged highlight thumbnail cards with Keep/Skip/Replay, keyboard review, automatic local review caches and separate-clip exports alongside joined reels. Reopening an unchanged VOD restores scan results and choices. New candidates stay unkept; cancellation preserves completed separate files.

Added approximate preview-only platform safe-area guides and renamed the editor's local action Save video (MP4). Direct/combined publication reviews now show a playable, initially muted video beside the existing account/caption/audience review. TikTok Studio gets a review before upload and still requires its final Post. Per-platform results, duplicate protection and account checks remain intact.

Added Welcome / setup, folder/game choices, component guidance, explicit checksum-verified FFmpeg 9.1 installation, an original demo and allowlisted portable ZIP packaging. The ZIP excludes account state, recordings, presets, startup shortcuts and FFmpeg/Medal binaries. Updated user guides, handoff, project memory and sync guidance. Public signing/licensing, social OAuth onboarding and clean-machine verification remain outstanding; no claim of a zero-prerequisite public release.

Final Windows build, complete offline suite, focused highlight/workspace checks and deployment preservation/rollback fixtures passed. The genuine pinned FFmpeg archive was verified and exercised in an isolated synthetic-media fixture. Separate-export cancellation retained its completed video. All 15 installed program files matched the final build; all 12 audited local data files were preserved and one background app restarted with Watching for new clips. The portable ZIP contains exactly 17 allowlisted files. All social outcomes were mocked/local fixtures; no real uploads or personal recordings were used. Two intermediate batch-routing assertions required investigation; instrumented final checks passed, with the unexplained intermittent mismatch retained as a handoff/project-memory risk. Clean-machine/high-DPI and public-release onboarding remain unverified.

## Fix intermittent batch preset detection · 2026-12-24

Fixed a reproduced .NET Framework serialization-order bug: unchanged built-in presets could be mistaken for edited layouts after reflection caches changed, causing unknown-game clips to export with the current layout. Stable snapshot encoding and order-independent legacy-baseline comparison restore per-file game detection while preserving real edits, custom presets, layer order and older projects. Single export, unsaved-layout checks and project/recovery comparisons use the same stable representation.

Added a regression that fails against the previous source and passes with the correction, including actual synthetic batch/single exports, legacy project restore, undo, genuine edits and repeated GC/reflection lookups. Updated guides and project memory with the confirmed cause, superseding the earlier unresolved-risk note.

Windows build, complete offline suite and deployment preservation/rollback fixtures passed. Deployed and hash-verified all 15 program files and four source snapshots; all 12 audited local data files retained their hashes. One installed background app restarted with Watching for new clips. Tests used synthetic footage and mocked social services only; no live uploads or personal-recording tests occurred.

## Prepare the first portable public preview - 2026-12-24

Rebuilt the portable distribution with the latest batch fix. Added the owner's free-use binary licence with source rights reserved, a 19-file package allowlist check, per-file manifest, ZIP checksum and negative package tests. The bundled practice video is silent generated footage. Added an extracted-release test and clear download/setup instructions plus the remaining public-release acceptance matrix.

Windows build and complete offline suite passed. Package integrity/negative fixtures and fresh extracted-app setup, verified managed tools without Medal, demo import, three window sizes and a trimmed 1080x1920 export passed; the synthetic screenshot was reviewed. No personal media or live provider actions were used. The preview remains unsigned; clean-PC/actual-DPI testing and public social onboarding remain outstanding. This is a packaging/documentation update; the installed app already contains the runtime fixes and was left running.

## Simpler Home, editor and preset library - 2026-12-24

Added Home with clip/highlight/project starting actions, current-session/recovery guidance and a demo/first-export path. The editor now separates Save project, Save preset and Export video, allows hiding the preset library and gives layout editing more preview space. Preset cards are larger; management fields and actions stay collapsed until needed. Built-ins are labelled protected, cannot be renamed/deleted and save through a named copy. The library explains Auto Export's per-game assignment without changing it when a card is selected. Existing editing, exact preview, settings, timeline, exports and publishing remain accessible.

Added isolated usability regression coverage and updated user guides, project memory and handoff. Tests use synthetic footage and mocked providers; no live publication is part of this update.

Final Windows build, complete offline suite and deployment preservation/rollback fixtures passed. The focused release-assembly check also verified the named built-in copy dialog and scrolled preset-management access at minimum window size; synthetic Home/editor/management screenshots were inspected. All 15 installed program files and source/guide snapshots match the final checkout/build. All 14 audited local data files retained their hashes before one background app restarted with Watching for new clips. Actual high-DPI and clean-machine acceptance remain outstanding.

## Timeline navigation and clearer exports - 2026-12-24

Added timeline zoom/pan/fit, frame-step buttons, Keep/Removed labels and explicit finished-edit versus source playback. Added keyboard help and control tooltips. Manual video export now displays destination, duration, estimated size, progress and cancellation, followed by Play video, Open folder and Review & share for the exact completed file. Existing trims, cuts, presets, saved projects and explicit social review remain supported.

Focused Windows release-assembly checks passed using synthetic footage, including cancellation/retry and the local publishing handoff.

Final Windows build, complete offline suite and deployment preservation/rollback fixtures passed. Updated the legacy UI wait helper to observe busy state while Cancel remains available. Synthetic timeline and completion-panel screenshots were reviewed; the focused tests cover the final-frame margin, panel stacking and cancellation/retry. All 15 installed program files, four source snapshots and Quick Start match the final build/checkout. All 14 audited local data files retained their hashes before one installed background app restarted. No real provider transfers or personal media tests were performed. The public portable ZIP, clean-PC/high-DPI acceptance and public provider onboarding remain separate work.

## Portable preview 2 download - 2026-12-24

Refreshed the portable distribution with all current editor improvements: simpler Home, visual presets, unified editing, timeline zoom/frame stepping, edited/source playback, export progress/cancellation/completion actions and keyboard help. Updated the download link and portable guide; retain preview 1 and publish preview 2 as an unsigned prerelease with a matching ZIP checksum.

Windows build/full offline suite, 19-file package inventory and hashes, four negative archive checks, fresh extracted setup and managed-tool discovery without Medal, three window sizes and trimmed portrait export passed. The extracted executable also passed timeline/export workflow tests, including cancellation/retry and the local review handoff. Synthetic screenshots inspected; no real uploads or private files included. Clean-PC/actual-DPI and public social onboarding remain separate work. Installed app and Auto Export are unchanged.

## Rocket League boost built-in - 2026-12-24

Replaced the no-boost Rocket League built-in with Rocket League w/ Boost. Default previews, manual/batch exports and Auto Export now include the existing lower-right boost-meter crop. Custom presets, assignments and older saved-project layouts remain intact. Added rendered boost placement and no-boost project compatibility regression checks.

Verification: Windows build, focused rendered-placement/old-project checks, complete offline suite and deployment preservation/rollback fixtures passed. Synthetic output was inspected. All 15 installed program files and source/guide snapshots match the final build/checkout; all 17 audited local data files, including saved presets and game rules, retained their hashes before restarting Auto Export. No personal clips or live providers were used. The public preview-2 ZIP is unchanged by this source/install update.

## Portable preview 3: Rocket League boost - 2026-12-24

Refreshed the portable download and guide for the Rocket League boost built-in. Existing custom presets and older saved projects retain their layouts. Windows build/full offline suite, archive allowlist/hashes and negative fixtures passed. Fresh extracted-app setup, managed tools without Medal, demo export, window-size checks, timeline/export workflow and rendered boost/old-project compatibility checks passed using synthetic footage. Publish the clean-revision ZIP with its checksum as preview 3; preserve previous releases. The installed app and Auto Export remain running. Unsigned-build, clean-PC and actual-DPI limitations remain.

## In-app GitHub updates and live trim preview - 2026-12-24

Added Home > Check for updates with explicit Download and restart for official portable releases, including previews. Downloads and manifests are verified, replaced program files are backed up, and safe shutdown preserves ongoing work. Presets, projects/recovery, videos, settings, accounts and managed tools stay in place. Failed installation attempts rollback; no forced shutdown or background update downloads.

Dragging either trim handle now moves the playhead and refreshes the preview throughout the drag, settling on the final cut boundary. The source-time filmstrip and saved edit formats are preserved. Added offline updater preservation/failure/lifecycle coverage and continuous-drag/final-frame regression checks.

Made portable ZIP paths consistent across Windows PowerShell and PowerShell 7 for updater compatibility; added a noncanonical-path package regression check.

Verification: Windows build and complete offline suite passed, with final focused lifecycle checks confirming the pre-exit update hand-off. Updater tests cover mocked downloads, verification, preservation, locked-file rollback, cancelled shutdown and real helper restart using synthetic executable targets. Continuous-drag and final decoded-frame checks passed. The candidate portable passed the 19-file manifest, five negative archive fixtures (both PowerShell runtimes), fresh extracted setup/managed tools, portrait export, timeline workflows and boost/old-project rendering. Synthetic Home/update-dialog screenshots were inspected. No personal footage or live social uploads were used.

Local deployment was attempted but safely refused because the installed app remained open after its shutdown request. No program files were replaced; await the owner closing the app before rerunning desktop/deploy.ps1. The public preview remains unsigned, with clean-PC/actual-DPI checks outstanding.

Preview 4 publication completed: https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.4 targets d70be404bb6ea59d7bf235a5ef31b85b15a77535. The clean final ZIP passed repeated extracted/archive checks and the shipped updater accepted its manifest. GitHub asset digests and a fresh public download matched the tested ZIP (SHA-256 40aaf3dec7fb2aff622f6cdfefc2caba4175c4b7c744c373b40ecd1505ce5bbc). The actual Framework updater successfully queried public GitHub and reported preview 4 current. This was a public metadata/download check, not a social upload. Local deployment remains pending safe app exit; no installed files were replaced.

## Choose games for Auto Export - 2026-12-24

Added Settings > Auto Export games with checkboxes for Valorant, Rocket League and assigned custom games. Only checked games export; selecting none stops automatic exports. Existing installations retain their previous behavior until saving a selection. Clips discovered while unchecked are ignored without later backfill. Preset summaries show when a game is off, and custom-assignment guidance links the two controls. Existing FPS protection and manual export remain available. Added selection, persistence, ignored-clip, custom-game and Settings UI regression checks.

Verification: Windows build, complete offline suite and deployment preservation/rollback fixtures passed. The Settings screenshot was inspected. All 15 installed program files and the updated Quick Start match the build; all 14 audited local data files retained their hashes before restarting one installed background app. No personal footage was exported and no live social provider was used. This successful deployment also resolves the previous pending update-button and trim-preview installation. The public preview-4 ZIP remains unchanged; this feature is in the source and configured local installation.

## Portable preview 5: Auto Export game selection - 2026-12-24

Refresh the public Windows download with selectable Auto Export games and the latest updater, trim-preview and editor fixes. Advance the release version so preview 4 can discover it, update the download guide, and add extracted-game-selection and previous-updater compatibility checks. Preserve previous releases and the owner installation. The release remains an unsigned preview with clean-PC/display-scaling acceptance outstanding.

Verification: Windows build and complete offline suite passed. The candidate ZIP passed its 19-file inventory/hash checks and all five negative archive fixtures. A fresh extraction passed managed-tool setup without Medal, synthetic demo import, three window sizes, portrait export, timeline/export workflows, boost/old-project rendering and game-selection checklist/queue tests against the shipped executable. The synthetic Settings screenshot was inspected. Final packaging must use the clean reviewed revision and repeat these checks plus previous-updater installation compatibility before publication. No personal footage or live social provider actions were used; the owner app remains running.

Preview 5 published: https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.5 targets clean source commit 8ecdd8a4eb211aaae1d43b40e3affdb86a4ecd87. The final 8,111,856-byte ZIP repeated all archive and extracted-app checks successfully. SHA-256: 5508c0957e2eea0b5cb7e3a6b39143d58468172137c60751b3c54311381ebb4e. GitHub confirmed matching uploaded asset size and digest; ZIP and checksum are public, and older releases remain available.

The previous public updater verified and installed the final ZIP in synthetic storage, preserving presets/projects/video/demo fixtures and backing up the old program. Live public metadata checks confirmed preview 4 discovers preview 5 and preview 5 reports itself current. The old updater's live download exceeded its five-minute deadline on this connection; independent public downloads also progressed slowly and were stopped before completion. A complete fresh public-download hash check therefore remains outstanding; do not treat uploaded-asset verification or the successful local upgrade fixture as that check. No owner app shutdown, personal-file transfer or live social action occurred. Clean-PC and actual display-scaling acceptance remain outstanding.

Preview 5 public-download retry completed successfully on 2026-12-24. The previous public preview-4 updater queried live GitHub, discovered preview 5, downloaded the full ZIP and checksum, and verified the GitHub digest and package manifest. The 8,111,856-byte download matched SHA-256 5508c0957e2eea0b5cb7e3a6b39143d58468172137c60751b3c54311381ebb4e. A separate direct public download matched the same hash, and the downloaded archive passed all 19-file inventory/length/hash checks. This closes the earlier incomplete public-download check; no release replacement was needed.

Using that downloaded ZIP, the previous updater installed into an isolated synthetic installation, preserved preset/project/recovery/video/demo fixtures and backed up the old executable. The resulting preview-5 executable queried live GitHub and correctly reported up to date. These were actual public downloads plus a synthetic installation, not a GUI-driven upgrade of the owner's installation. Existing offline lifecycle, safe-exit and rollback results remain applicable; runtime code was unchanged, so the full suite was not rerun. The installed app, worker and personal files were untouched. Clean-PC and actual display-scaling checks remain outstanding.

## Guided setup, Auto Export status and editing path - 2026-12-28

Welcome now separates folders, eligible Auto Export games and component readiness into three steps. It requires an existing readable recordings folder, separate writable exports folder and available video tools before reporting Ready to use; only Finish saves settings. Cancel does not rewrite saved choices. Preserve the existing game-process FPS protection list, custom assignments and saved game selections; do not confuse eligibility with waiting for running games. WebView2 remains optional for editing; demo entry remains on Home.

Home has a prominent friendly Auto Export status and synchronized Pause/Resume/Start action with an explanation of game waits, progress, paused/manual operation and no-game setup. Keep raw activity details available in Activity. The worker loop now retains the no-games-selected status instead of overwriting it with Watching. The editor displays Open > Preset > Trim > Export, with a Trim clip shortcut focusing the timeline and guidance for missing clips. Existing layout editing, advanced controls, saving, publishing and lifecycle behavior remain available. Public preview-5 assets are unchanged by this source/local-install update.

Verification: Windows build and the complete offline suite passed through desktop/deploy.ps1, including deployment preservation/rollback fixtures. Focused setup checks covered missing-folder guidance, readiness, delayed save and retained custom FPS protection; editor checks covered friendly status explanations, action labels, advanced-control visibility and minimum-size controls. Synthetic setup/Home/editor screenshots were inspected. A fresh isolated copy of the build additionally passed managed-tool setup without Medal, the new wizard, demo import, three window sizes and software export. These were same-host tests; clean-PC and actual-DPI acceptance remain outstanding.

The configured installation was updated after graceful shutdown. All 15 installed program files matched the tested build, seven audited settings/preset/project files retained their hashes, and three tracked videos retained their sizes/timestamps. One installed background process was restarted and reported Watching for new clips. No personal footage or real social providers were used in testing. The public preview-5 ZIP remains unchanged; a future portable release needs its own version bump and packaging verification.

## Portable preview 6 - 2026-12-28

Prepare the public download with guided setup, friendly Auto Export status and the four-step editor/Trim clip shortcut. Advance the runtime version to 0.1.0-preview.6 so existing public updaters discover it. Keep the exact portable allowlist, clean source manifest and checksum; retain previous releases. This packaging refresh leaves the already-updated owner installation and worker running.

Release checks include the full Windows offline suite, archive rejection fixtures, fresh extracted setup/managed tools without Medal, demo export, Home/editor polish, timeline/export workflow, game selection and preview-5 updater verification/installation in synthetic storage. Confirm public asset digests and actual public download/update discovery after publication. Do not treat same-host window-size checks as clean-PC or actual-DPI acceptance.

Windows build and the complete offline suite passed for preview 6, including guided setup, Home/editor controls, updater safety, rendering, project recovery, watcher/game gating and mocked publishing. The candidate archive passed its 19-file inventory/length/hash check. Final release packaging must use this clean reviewed revision and pass the extracted-package and previous-updater checks before publication. No personal footage or real social provider actions were used.

Preview 6 published successfully at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.6 from clean commit 9afe3c993c823510e351224e4b54215a32c36f58. The final ZIP is 8,122,835 bytes; SHA-256 6a9736193fbd9e5735624c4b7366ebe1f71ac534faf62c1ae275444ff18fb99f. Final archive inventory/hashes and all five rejection fixtures passed. The extracted release passed setup/managed tools without Medal, demo software export, three window sizes, timeline/export controls, boost/old-project rendering, game selection and Home/editor polish. Synthetic Home/editor screenshots were inspected.

GitHub confirmed matching uploaded ZIP/checksum digests. The actual preview-5 updater queried public GitHub, discovered preview 6, downloaded and verified the full ZIP/checksum/manifest and matched the tested archive. That public download passed installation into synthetic storage, retaining preset/project/recovery/video/demo fixtures and backing up the old program; the resulting preview-6 executable correctly reported up to date against live GitHub. The release tag was independently verified. These were live public-download checks and an isolated installation, not a change to the owner's running app. No personal media, credentials or live social actions were involved. Older releases remain available; clean-PC and actual-DPI acceptance are still outstanding.

## Export guidance, completion and visual consistency - 2026-12-28

Manual MP4 exports now have explicit preparation/render/finalisation stages, elapsed time and an inline progress bar. Cancellation remains available during rendering. Successful results show a thumbnail decoded from the saved output, duration, actual size and location, plus Play video, Open folder and Edit & share. Thumbnail failure does not turn a saved video into a failed export. Missing outputs are explained before playback or publishing. Edit & share only selects the local draft; it does not transfer or post anything.

Failures/cancellation clear stale success actions and previews. Guidance distinguishes trim/source/tool/permission issues, with explicit Retry export, Choose folder and read-only Show details. Retry creates another output through the existing collision-safe paths; previous exports and originals are preserved. Activity explains scheduled automatic retries without encouraging duplicate imports. Clip loading explains preparation and recovery steps.

StudioButton in Studio.cs provides shared button borders, hover/pressed colours, readable disabled text and keyboard focus across editor, setup/settings, activity and publishing factories. Bright primary buttons retain contrast on hover. Settings and Activity now use the existing dark palette. Existing navigation, project/layout state, social review and worker shutdown remain unchanged. Public preview-6 assets are unchanged by this source/local-install update.

Verification: Windows build, the complete offline suite and deployment fixtures passed. Expanded synthetic UI checks cover cancel, completion thumbnail/details, minimum-size actions, trim-error guidance, read-only technical details, explicit retry preserving earlier output, moved-result guards and the local publishing handoff. Completion/error, Activity and Settings fixture screenshots were inspected. Social checks used mocks/local browser fixtures; no personal clip was uploaded and no live post was made.

The configured installation was updated through desktop/deploy.ps1 after graceful shutdown. All 15 installed program files matched the tested build. Seven settings/preset/project files retained their hashes; three inventoried videos retained their sizes and modification times. The installed app was restarted in the tray, with one process and fresh Watching for new clips activity. Clean-PC and actual display-scaling acceptance remain outstanding; this task did not rebuild or replace the public preview-6 ZIP.

## Portable preview 7 - 2026-12-28

Prepare the public download with export progress/error guidance, the saved-video completion card and shared visual styling. Advance the runtime version to 0.1.0-preview.7 for existing updater discovery. Package only the reviewed public allowlist with a clean source manifest and checksum; retain older releases. This packaging-only refresh leaves the already-functional owner installation and Auto Export running.

Verify the Windows build/offline suite, final archive inventory/rejection fixtures, extracted setup/demo export and current editor/export flows, then preview-6 updater compatibility in synthetic storage. After publication, check the public download and update discovery. Clean-PC, actual-DPI and live-social acceptance remain separate outstanding checks.

Windows build and complete offline suite passed for preview 7. The candidate ZIP passed its 19-file inventory, length and hash checks. Final packaging will use the clean reviewed revision and must pass fresh extraction and previous-public-updater compatibility before publication. All clip fixtures were synthetic and social checks mocked; no personal recordings or live social actions were used.

Preview 7 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.7 from clean source commit 56b73b489dc69a2475e0111037d13506febe6ce9. The final ZIP is 8,129,034 bytes; SHA-256 0f8e7f6eaa382550b75725139fc1ee061cdadf5419dd7bfd0d4ee8d32fce06a6. All 19 archive entries matched the allowlist and manifest; all five rejection fixtures passed. Fresh extracted setup/managed tools without Medal, demo software export, three window sizes, updated export cancellation/error/retry/completion, game selection, Home/editor controls and boost/old-project rendering passed. Synthetic completion/error screenshots were inspected.

GitHub confirmed both uploaded asset digests. The actual public preview-6 updater discovered preview 7, downloaded and verified its full ZIP/checksum/manifest, and produced the same tested hash. The downloaded archive passed installation in synthetic storage, preserving preset/project/recovery/video/demo fixtures and backing up the previous executable. The resulting preview-7 updater queried public GitHub and correctly reported up to date. The release tag independently matched the source revision. The README download now points to preview 7; older releases remain available. No owner installation, startup settings, personal media or live social provider was used. The installed app and worker remain running. Clean-PC and actual display-scaling acceptance remain outstanding.

## Twitch promotion overlays - 2026-12-28

Edit layout > Add element now offers Twitch banner and Twitch tag. Enter a channel name or twitch.tv channel URL, then drag/resize the element, edit its channel/colour/maximum text size, hide, duplicate or delete it with existing element tools. Save a preset copy to reuse it; assign that copy in Auto Export games to include it automatically. Existing game assignments and built-ins are not changed. These are static full-clip promotions, not live-status badges or timed animations.

LayoutElement.Promotion is an optional style on Text elements. Legacy text remains unchanged. The shared LayoutText path draws both editing preview and export graphics locally, with long-channel text fitted inside the element. Channel validation blocks invalid URLs/names on save/export. No Twitch login, network lookup, logo download or recurring service is required. Personal channel values remain in local presets/projects and are not embedded in public source or packages. This source/local update does not replace the preview-7 public ZIP.

Verification: Windows build, complete offline suite and deployment fixtures passed. The new synthetic overlay fixture checks channel parsing/rejection, legacy text compatibility, preset save/load, preview and exact exported pixels, long-channel resizing and add/undo/redo/duplicate/delete. Both style images and the synthetic exported frame were inspected. Existing rendering, project recovery, batch, lifecycle, game gating and mocked publishing checks passed; no personal clip or live social provider was used.

The configured installation was gracefully updated and all 15 program files matched the build. Seven existing settings/preset/project files retained their hashes and three inventoried videos retained their sizes/timestamps. Two new local built-in-derived Twitch preset copies were created for the owner's supplied channel, with the banner above gameplay/feed; existing presets and per-game assignments were preserved. Personal channel values and these local presets stay out of GitHub. Public preview-7 assets remain unchanged.

After deployment, one installed background process was restarted and fresh activity reported Watching for new clips.

## Portable preview 8 - 2026-12-28

Prepare the public download with reusable Twitch banner/tag overlays and all preceding export, setup and editor improvements. Runtime version advances to 0.1.0-preview.8 for updater discovery. The public archive contains generic overlay functionality only; personal channel presets remain local. Preserve the clean source manifest, checksum and fixed package allowlist, and retain earlier releases. This packaging refresh leaves the already-updated owner installation and Auto Export running.

Release checks include Windows build/full offline tests, archive inventory/rejection fixtures, extracted setup/demo export and overlay rendering, existing editor/export workflows, and preview-7 updater compatibility in synthetic storage. Verify the public download and update discovery after publication. Clean-PC, actual display-scaling and live-social acceptance remain outstanding.

Windows build and complete offline suite passed, including Twitch overlay validation/rendering and all existing export, project, watcher and mocked publishing checks. The candidate ZIP passed its 19-file inventory/length/hash check. Final packaging must use the reviewed clean revision, with fresh extraction and previous-updater compatibility checks before publication. PortableOverlays.cs additionally verifies both styles in encoded MP4 frames from the shipped assembly using only the synthetic demo.

Preview 8 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.8 from clean source commit 8a6725b2a29b220f9e32cf3ca45d56f66b450b71. The final ZIP is 8,131,901 bytes; SHA-256 c2edde464027a8f12fb57d6a3e31cf38005bfe97e62d9bc87a3dc2d8ddd3bdd1. The 19-file inventory/hash checks and all five negative archive fixtures passed. Fresh extracted setup/managed tools without Medal, synthetic demo software export, three window sizes, editor/export workflows, game selection, boost/old-project rendering and both Twitch styles in encoded MP4 frames passed. The decoded compact-overlay frame was visually inspected.

GitHub confirmed both uploaded asset digests. The actual public preview-7 updater discovered preview 8 and downloaded/verified the full ZIP, checksum and manifest, matching the tested archive. That public download passed synthetic installation with preset/project/recovery/video/demo preservation and previous-program backup; the resulting preview-8 updater correctly reported up to date against public GitHub. The release tag independently matched its source revision. README now links to preview 8; earlier releases remain available. No personal channel presets, recordings or account state were bundled. The owner's installed app and Auto Export were left running. Clean-PC and actual display-scaling acceptance remain outstanding.

## Automatic Valorant highlights and trimming saved videos

Added an opt-in Auto Export scan of new Valorant recordings using personal kill banners, retaining 5 seconds before / 3 after each candidate and merging overlaps. The assigned preset and overlays remain in the output. No detected moments falls back to the full recording; Activity explains the result. Game-close waits, retry/deduplication and explicit social review remain in place.

Publishing now offers Trim video for unpublished finished MP4s. Scrub/enter Start and End, then save to the same video with a unique original backup, without applying a second layout. Failed/cancelled trims preserve the current file. Existing upload/pending history blocks replacement; unpublished captions and destination choices carry forward. Added a portrait-safe duration probe and nested render-guard restoration.

Verification: Windows build and the complete offline suite passed. Focused synthetic checks cover 5/3-second windows, overlap merging and source boundaries, setting persistence, nested render-guard restoration, Auto Export using an assigned Twitch preset, retry-ledger deduplication, no-event full-clip fallback, same-file trimming with byte-exact backup, portrait dimensions/audio, stale-source rejection, cancellation and invalid-range dialog/cancel behavior. The trim dialog screenshot was inspected. Existing 144 banner shape/colour/scale fixtures, encoded banner scans, game gating, editor/project/rendering and mocked social checks passed. No personal footage or real provider upload was used; detection still needs owner review and is not a guarantee for every HUD or recording.

Local deployment was attempted but safely refused because the installed app retained an unsaved editing-session prompt and an open TikTok Studio window. No installed program files were replaced and the new option is not yet enabled there. Resume desktop/deploy.ps1 after the owner saves/closes the app, then enable AutoTrimValorant in local settings and restart the background worker. The public preview-8 ZIP is unchanged; this feature has not been packaged as a new release.

## Valorant auto-trim deployment completed - 2026-12-29

After the owner saved and closed the app, desktop/deploy.ps1 completed the Windows build, full offline suite and deployment preservation/rollback fixtures, then installed and hash-verified all 15 program files. Six audited preset/project files retained their hashes; four inventoried videos retained their sizes and modification times. The prior blocked deployment is resolved.

Enabled AutoTrimValorant in the configured installation with a local settings backup, preserving all other settings and the existing Valorant-only game selection. Restarted one unified app process in the tray and verified a fresh Watching for new clips activity update. New Valorant clips now use the 5-second-before / 3-second-after automatic trim option with existing assigned presets. No personal videos were changed or uploaded during deployment. The public preview-8 portable ZIP remains unchanged.

## Portable preview 9 - 2026-12-29

Prepare the public download with optional automatic Valorant event trimming and Publishing > Trim video for unpublished finished videos. Advance the runtime version to 0.1.0-preview.9 for updater discovery. Keep fixed 5/3-second windows, overlap merging, full-clip fallback, assigned presets, local-only Auto Export and explicit social review. Preserve same-file trim backups and upload-history guards. The public default remains opt-in; existing local settings survive updates.

Run Windows build/full offline checks, allowlisted archive/hash/rejection checks, fresh extracted setup/demo and trimming checks, and compatibility with the previous public preview-8 updater. After publication, verify actual public download bytes and updater discovery. This packaging refresh leaves the owner installation and worker running; no private footage, presets or account state is bundled. Clean-PC, actual-DPI and live-social acceptance remain separate outstanding checks.

Windows build and complete offline suite passed for preview 9, including automatic Valorant trimming, saved-video replacement/backup, existing editor/project/rendering, game gating and mocked publishing checks. The candidate archive passed its 19-file inventory/length/hash checks. Final packaging must use the clean reviewed revision and pass fresh extraction, shipped-executable trimming and previous-updater compatibility before publication. No personal footage or real social uploads were used.

Preview 9 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.9 from clean source commit c1a3a2c0e5385aa5d3ce0dab3ef864a1ee412a04. The final ZIP is 8,138,882 bytes; SHA-256 0f240a80fb948d5adc2b26cf4583e084165d58cd1aa79404c44733feed164115. All 19 archive files matched their inventory, lengths and hashes; all five rejection fixtures passed. The fresh extraction passed verified managed-tool setup without Medal, synthetic demo import/export, three window sizes, existing editor/export workflows, game selection, boost/old-project rendering and both Twitch styles in encoded frames. PortableTrims verified the shipped opt-in default, 5/3 overlap windows, same-file trim with byte-exact backup, portrait/audio preservation, stale-source rejection and cancellation. Synthetic Settings/editor screenshots were inspected.

GitHub confirmed both uploaded asset digests. The actual public preview-8 updater discovered preview 9 and downloaded/verified the full ZIP, checksum and manifest, matching the tested bytes. That public download passed synthetic installation preserving presets/projects/recovery/video/demo fixtures and backing up the old program; the resulting preview-9 updater correctly reported up to date against public GitHub. The release tag independently matched its source revision. README now points to preview 9, and older releases remain available. No private presets, recordings or account state were packaged, and no live social provider uploads were tested. The owner installation was left unchanged with one running app and fresh Watching for new clips status. Clean-PC and actual display-scaling acceptance remain outstanding.

## Selectable Rocket League auto-trimming

Settings now has independent Goals, Saves and Assists checkboxes for Rocket League. Selected events keep 5 seconds before and 3 seconds after; overlapping ranges merge into one export with the existing game preset and overlays. Uncheck all to keep full clips. These choices are separate from the Auto Export games checklist. Existing installations default to no Rocket League trimming until selected; Valorant keeps its independent kill-trim option.

Detection reads the upper-centre personal stat notifications locally with Windows English OCR. Goal variants, Save/Epic Save and Assist are recognized; Shot on Goal and generic player-scored messages are excluded. Enable visible English game stat notifications in Rocket League. Hidden HUD, other languages, unusual HUD scales, obstructed text or OCR errors can miss or misidentify moments. Review before posting. No detected selected events exports the full clip; OCR unavailability or scan failure keeps the source and uses the existing retry/error path. No cloud service, game hook or ongoing fee is involved.

The Windows OCR helper is one hidden PowerShell process per scan, using built-in WinRT APIs and a single reused cropped PNG in a temporary folder. It does not load user profiles, contact a provider or inspect the game process. Scanning/rendering retains the game-close guard. Cropped scratch frames are removed on normal completion/failure. Missing English OCR is reported with Windows-language setup guidance; no language packs are installed automatically. Same-file finished-video trimming and publication protections are unchanged.

Verification and deployment - 2026-12-29: Windows build, complete offline suite and deployment preservation/rollback fixtures passed. RocketTrim.cs exercises actual Windows OCR on synthetic notification images and an encoded synthetic video, exact event exclusions, all/goals-only/none selection, 5/3 windows and overlap merging, checkbox persistence/validation, and the real AutoQueue-to-Rocket-League render path with original preservation. The Settings screenshot was inspected. Existing Valorant, timeline/project, rendering, game gating and mocked social checks passed. No personal footage or live social transfer was used; real-game HUD accuracy remains for owner review.

Deployed 15 hash-verified program files to the configured installation after graceful shutdown. Six preset/project files retained their hashes and four videos retained their sizes/timestamps. Enabled Goals/Saves/Assists and added Rocket League to the local Auto Export game selection, preserving Valorant trimming and all unrelated settings and preset assignments. Restarted the unified app in the tray. This source/local update does not replace the public preview-9 ZIP.

## Portable preview 10 - 2026-12-29

Prepare the public download with Rocket League Goals/Saves/Assists selection boxes and local Windows OCR auto-trimming, plus all previous Valorant and saved-video trimming features. Runtime version advances to 0.1.0-preview.10 for updater discovery. New installs remain opt-in; updates preserve event choices, presets/projects/videos and unrelated settings. Document visible English stat notifications and Windows English OCR requirements, review limitations and full-clip fallback.

Verify build/full offline suite, the fixed archive inventory and rejection fixtures, fresh extracted setup/export/trimming and actual shipped Rocket League scanning, and previous-public preview-9 updater compatibility. Verify public download bytes and discovery after publication. Keep the owner's installed app/worker running. No private footage/state is packaged; clean-PC and actual-DPI acceptance remain outstanding.

Windows build and complete offline suite passed for preview 10, including actual Windows OCR on synthetic Rocket League notifications, event checkbox persistence, queue/render routing, Valorant trimming, saved-video replacement, game gating and mocked publishing. The candidate ZIP passed the exact 19-file inventory/length/hash check. Final packaging uses the clean reviewed revision, followed by fresh-extraction and previous-public-updater checks before publication. No personal media or live social uploads were used.

Preview 10 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.10 from clean source commit 065a9573b8e2e6f3d37f9f768ab0d1a21bdee175. The ZIP is 8,146,675 bytes; SHA-256 304f83db3c863e38968328a009c120e65a91731e4eecec8d0f6190285aa56c65. Windows build/full offline tests passed. The final extracted package passed all 19 inventory/hash checks, five malformed-package rejection cases, managed-tool setup/demo export, three window sizes, editor/export regressions, game selection, Twitch rendering and saved-video trim/backup preservation. Shipped Rocket League scanning passed actual Windows OCR tests on synthetic goal/save/assist notifications, overlap merging and goals-only filtering; the full suite covered event-checkbox persistence and Auto Export rendering. The synthetic Settings screenshot was inspected.

GitHub verified both uploaded asset digests. The actual previous public preview-9 updater discovered preview 10 and downloaded/verified its ZIP, checksum and manifest. Public bytes matched the tested archive. That download passed a synthetic updater installation preserving presets/projects/recovery/video/demo and backing up the previous program. The resulting preview-10 updater reported up to date against public GitHub; the release tag independently matched the source revision. README now links to preview 10, with earlier releases retained. The owner installation was left unchanged and running. No personal recordings, presets, account state or live social uploads were used. Clean-PC and actual display-scaling acceptance remain outstanding; Rocket detection still requires visible English notifications and Windows English OCR and needs user review.

## Ready to review inbox and event markers

Add Ready to review to Home and the main sidebar. New automatic exports retain their detected events locally and appear with thumbnails, game, duration and event summaries. The finished-video preview has playback, mute, a seeking timeline with clickable gold markers and an accessible event jump list. Adjust trim routes through the existing Publishing history guard and same-file trim/backup tool; Share only selects the video in Publishing. Dismiss/restore is independent of publication and never removes media or changes the processed ledger.

ReviewInboxStore stores atomic per-export JSON records in Reviews/Inbox, separate from the bounded Activity history. Records include source/output identities, source cues and mapped output cues, preserving times across merged windows and removed gaps. Existing completed Activity exports are imported once without fabricated event times. Missing videos remain identifiable; changed output identities hide stale cues. Successful same-file trimming filters/shifts markers; if metadata writing fails, the changed identity prevents stale markers being trusted. Original recordings opened in Editor can load source cues; highlight project/recovery copies preserve optional cues, with legacy projects still supported. No cloud detection or social transfer was added. Preserve Reviews during moves/updates; it contains private paths and must not be committed or packaged.

Verification and deployment - 2026-12-29: Windows build, complete offline suite and deployment preservation/rollback fixtures passed for the final build. ReviewInbox.cs covers durable metadata, merged/gapped and 90-second-boundary mappings, original-source cues, dismiss/restore without media deletion, history deduplication, mouse and N/P keyboard marker seeking without changing trims, zoom, synthetic UI, Share/Adjust trim handoffs, same-file trim remapping and stale/missing-output guards. AutoTrim.cs and RocketTrim.cs verify that actual queue completion writes Valorant and Rocket League review records. Existing editor/project/recovery, rendering, game gating, playback and mocked publishing checks passed. The synthetic inbox screenshot was inspected; no personal footage or real social upload was used.

After graceful shutdown, desktop/deploy.ps1 installed all 15 program files and their hashes matched the tested build. Seven existing settings/preset/project/review files retained their hashes, and three inventoried source/export videos retained their sizes and timestamps. Restarted one unified installed app in the tray and verified a fresh Watching for new clips activity update. Existing automatic-trimming choices and game/preset assignments were preserved. This source/local update does not replace the public preview-10 ZIP. Clean-PC, actual-DPI and real-game detection acceptance remain separate outstanding checks.

## Portable preview 11

Prepare the public download with Ready to review, durable local inbox state and clickable event markers, retaining Rocket League event choices and all earlier trimming/editor features. Advance the runtime version to 0.1.0-preview.11 for updater discovery. Package only the public allowlist from a clean reviewed revision; no private review metadata or media. Keep the owner installation and Auto Export running during this release-only refresh.

Verify the Windows build/full offline suite, ZIP inventory/hash/rejection fixtures, extracted setup/export and shipped inbox/event behavior, plus previous-public preview-10 updater compatibility. After publication, verify public bytes and updater discovery/install in synthetic storage. Clean-PC and actual display-scaling acceptance remain outstanding.

Windows build and complete offline suite passed for preview 11, including inbox persistence/seeking/trim remapping, automatic-event metadata, editor/project recovery, rendering, game gating and mocked publishing. The candidate ZIP passed its 19-file inventory/length/hash check. Final packaging will use the clean reviewed revision, followed by extracted-app inbox and previous-public-updater checks. No personal footage or live social uploads were used.

Preview 11 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.11 from clean source commit 18b5657e97c3ea65221c58cc7f31ce7902e415d6. The ZIP is 8,161,767 bytes; SHA-256 1d1e3f5dd0159eb65a3a4393b07f8b890366023abfbc6b4a16ade3c2123a2fae. Windows build/full offline suite passed. Final extraction passed the 19-file inventory/hash checks, five malformed-package guards, managed-tool setup/demo export, three window sizes, editor/export regressions, game selection, Twitch rendering, Rocket OCR and saved-video trimming. PortableInbox checked empty packaged state, persisted synthetic reviews, dismiss/restore without deletion, visible clickable markers and same-file trim remapping in the shipped executable. Its synthetic screenshot was inspected.

GitHub verified both asset digests. The actual public preview-10 updater discovered preview 11, downloaded/verified its ZIP/checksum/manifest and produced the tested bytes. A synthetic installation from that public download preserved presets/projects/recovery/review-inbox/video/demo files and backed up the previous executable. The resulting preview-11 updater reported up to date against public GitHub. The tag independently matched the clean source revision. README now points to preview 11; earlier releases remain available. No private reviews, recordings, presets, credentials or account state were bundled, and no live social upload occurred. The owner installation and Auto Export remained running and unchanged. Clean-PC and actual display-scaling acceptance remain outstanding.
