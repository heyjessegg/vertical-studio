# Offline verification

Run `desktop/build.ps1`, then `desktop/test.ps1` from a Windows desktop session. Each run uses a fresh ignored `desktop/.cache/run-*` directory. Do not substitute personal recordings or real account data in automated fixtures.

## Portable release checks

After the full suite, run `desktop/package.ps1 -SkipChecks`. It invokes
`desktop/tests/Package.ps1` to verify the ZIP's exact allowlist and every manifest
hash. Run `desktop/tests/PackageGuards.ps1 -Archive <zip>` to confirm unexpected,
duplicate, changed and missing files are rejected.

Compile `desktop/tests/Portable.cs` with the Framework compiler and run the
result with two arguments: a fresh extracted `Vertical Studio` directory and
the pinned FFmpeg archive. This tests the shipped executable by reflection,
sets isolated app/account/draft paths before creating forms, and never invokes
Main or starts a watcher. It checks missing-tool guidance, verified tool
installation/discovery without Medal, fresh setup, demo import, toolbar bounds
at three window sizes and software export. Inspect portable-editor.png in the
test extraction. Use a new extraction for each run; test state is never packed.
These are same-host tests, not a clean VM or actual high-DPI check. See
[release checks](../docs/Release%20checks.md) for the remaining acceptance matrix.

## Visual regression

`VisualRegression.cs` generates 1920 × 1080 colour markers and a three-second silent Valorant clip whose feed changes from zero to two to five rows. It calls the release renderer and checks the resulting pixels. The top and bottom markers test the square and tall gameplay boundaries, the side markers distinguish the two horizontal crops, and the centre marker checks alignment. Feed probes check placement and hidden empty rows. Tolerances allow normal codec variation and avoid edge pixels.

Additional silent Rocket League sources use 24 and 60000/1001 fps. The Valorant source uses 30 fps. All three must produce 1080 × 1920, 60 fps masters with the expected frame counts and no invented audio stream. An exact source-crop edge is accepted, while an overflowing crop and an off-canvas HUD are rejected. Existing watcher fixtures continue to cover 60 fps input with audio.

Inspect `VisualRegression/kill-feed-contact-sheet.png` and the extracted game frames when a pixel assertion fails. The contact sheet shows empty, two-row and five-row feed states from left to right. Do not update expected coordinates just to make a failure pass. First compare the change with the documented layout contract. Test inputs, rendered videos and screenshots stay ignored.

These checks use software encoding and synthetic colours. They do not establish detection accuracy for every game HUD theme, real motion, compression damage, GPU encoder, variable-frame-rate recording or display scale. Owner-selected private footage can supplement them locally without becoming a public fixture.

## Publishing recovery

`RecoveryUI.cs` uses temporary drafts and protected synthetic account data, with a strict mocked HTTP handler. The disposable test assembly substitutes confirmation answers and collects notices. The normal build retains real confirmation dialogs. Tests exercise the production saved-upload recovery method and assert that checking status neither resends a video nor publishes without confirmation.

Coverage includes processing and cooldown, an unrecognised status, readiness across reload, declined and approved confirmation, a lost publication response, account mismatch, legacy test rejection and expiry. The captured `RecoveryUI/publisher-recovery.png` is a synthetic UI example. Existing publishing and pending-recovery fixtures also remain part of the suite. None of these results demonstrates a live provider upload or public post.

## Custom layouts

Layouts.cs tests independent crops, text/image overlays, stacking, visibility, fit, effects, silent 1080p60 output and export preservation with generated color fixtures. Persistence checks cover independent IDs, duplicate names, unsafe paths, invalid rectangles, copied image ownership and assigned-preset deletion. A queue fixture seeds an existing custom game and exports exactly one new clip across restarts and reassignment.

The WinForms fixture exercises movement, resizing, source reframing, undo/redo, duplication, deletion, stacking, locks and saving. Inspect Layouts/layout-designer.png in the ignored run directory. The disposable assembly isolates the assignment mutex from any installed watcher. Tests use no personal recordings or provider calls. Alternate DPI and real-footage interaction are not covered.

The shared-library fixture now uses the actual designer Save-as dialog, verifies the main dropdown refresh/selection, custom reference safety, imported-selection preservation, trimmed export pixels, selected-layout batches, deletion fallback and quick settings cancel/save. CropPresets generates zero/two/five-row HUD frames plus a boost marker. It tests independent moved/resized automatic feeds, exact still seeking, approximate editing detection, flag persistence/toggling and boost source placement. Original visual regression checks still verify the legacy feed detector. No test establishes compatibility with every real HUD scale or theme.

The built-in library UI fixture checks both permanent entries, game switching, fresh copy IDs, independent saves and preservation of the originals. HUD fixtures include bright icon markers in populated rows and a flat red bar in the empty state to catch accent-only false positives. Real-footage checks are separate local, owner-authorized reviews; personal recordings never become automated fixtures.

Designer reference fixtures use generated red/green and blue videos to verify initial loading, built-in and custom selection, replacement pixels, missing/corrupt sample recovery, the reference MP4 export guard, and imported clip/trim preservation. The main Save-as fixture waits for reference loading before interacting with the designer.

Playback fixtures use the generated changing-HUD clip to verify time advancement, displayed feed rows, pause stability, scrubbed feed state, end/replay, preset switching, imported-source preservation, bounded decoder shutdown on pause/close and error reporting. Reference checks also play a sample without importing it. Timeline bounds are checked in the default footer size. No private footage or live provider is used.

Preview sound tests generate a tone beside the changing-HUD fixture and keep output muted or at zero volume. They exercise a real Windows output handle, compare video timestamps with the audio device clock after a seek, change volume and verify decoder cleanup. Main-screen UI checks cover reference/imported playback, pause/seek, sound controls, non-interactive canvas, preset-switch stop, trim preservation, export protection and close cleanup. Muted automated tests do not establish audible output through the user's speakers.

Unified workspace fixtures invoke the production startup factory and verify one editor, accessible toolbar controls at minimum size, source/trim preservation after failed imports and batches, saved preset selection, inline exact previews without a second window, trimmed export, custom/built-in batch routing and stop-after-current-clip. A synthetic screenshot records the combined layout. Tests do not open the owner's installed app or provider accounts.

GameGate.cs launches a uniquely named synthetic process (not a game or watcher), checks exact-name detection and inherited settings defaults, then exercises queued discovery, restart, cooldown, legacy/custom render interruption, scratch cleanup, deferred resume, duplicate protection, enumeration errors and pause/quit. A timer-owned-process test confirms an unrelated process stays alive. Other watcher fixtures inject no active games; UI fixtures check saved executable names and Waiting guidance. No test measures actual gameplay FPS or controls a real game.

## Unified application fixtures

The release build must contain exactly one application executable. AppHost.cs uses isolated state and mutex names to cover background worker startup, one editor, repeated launch activation, hide/reopen, settings stop/restart, preserved pause, busy editor and tool close vetoes, shutdown signaling and waiting for automatic work. It does not change Windows startup settings or watch personal clips.

IntegratedBrowser.cs exercises Publish.StartStudio against the local WebView2 fixture in the same assembly. It now embeds the publisher in a host form, asserts top-level host ownership and completes only after one synthetic file is selected and zero Post clicks are recorded. Closing the owner is deferred until the owned window has finished closing. Deployment fixtures check obsolete file removal, backups, rollback, preserved data and legacy shortcut migration. No real provider upload is performed.

Simple-screen coverage checks collapsed controls at startup, revealing the full editor without changing preset data, minimum-size toolbar bounds and a synthetic screenshot. Playback fixtures also check automatic numeric-time refresh, latest requested frame content and refresh during a held timeline drag. Existing source switching, playback and close cleanup assertions remain active.

The TikTok caption fixture models a controlled editor losing DOM Range selection before Backspace. It requires native Ctrl+A and trusted text insertion, exact caption verification, one selected file and zero Post clicks. This guards against leaving the filename with its final character deleted.

PublishAll.cs covers combined per-clip publishing using mocked HTTP and a stubbed TikTok browser handoff. It verifies one review, cancellation without transfers, platform-specific captions/privacy, independent outcomes, partial failure, account and clip identity rechecks, duplicate/history skips, pending Instagram recovery, missing-account guidance and busy-close protection. The separate real local WebView2 fixture verifies its window remains enabled while the publisher is busy. No live provider upload occurs.

AppHost.cs also closes the hosted editor through its normal user-close path with an unsaved preset and synthetic busy state, then checks that it is hidden rather than disposed, the worker survives and reopening retains edits. Explicit tray/updater shutdown checks remain separate.

## Local highlight reels

Highlights.cs uses a synthetic 12-second VOD with two feed/banner appearances and a flat-bar negative. Original geometric banner fixtures cover 144 shape/colour/scale combinations, animated pips, moving backgrounds, persistence/deduplication, disappearance/rearm, bars/flashes/stripes/brief badges and low-contrast sensitivity. Encoded 1080p and 720p scans check normalization/timestamps. The suite also checks feed fallback, padding/merge and 90-second splitting, unchecked candidates, reviewed-only chronological export with audio, silent custom-layout export, cancellation before/during work, game gating, changed-source protection, and review UI mode/crop retention, trim/keep/add/remove/playback/busy-close behavior. Inspect Highlights/highlight-review.png. These fixtures do not establish accuracy on personal recordings, every real skin/upgrade or real multikills. No third-party game artwork is bundled.

## Navigation and preset-card fixtures

Polish.cs loads the release executable with isolated app/account/draft paths.
It covers Home's fresh/current/recovery actions, preserved trims, larger preset
cards, collapsed management, protected built-ins, the named-copy save dialog,
contextual element properties, view/undo stability, Auto Export assignment
summaries and minimum-window toolbar/scroll access. home.png, editor.png and
preset-management.png use synthetic footage. AppHost also asserts that the
first foreground window opens Home; reopening the existing window keeps its
session. No real provider or owner library is accessed.

UnifiedWorkspace exercises the production navigation shell, sidebar bounds, retained editor source/trim/layout across Clips/Highlights/Publishing, embedded forms and preserved highlight instance, busy publication navigation veto, schematic cards/search/favourite persistence/filtering, contextual text/video properties and centre snapping. Existing exact preview, trimmed export, batch/cancellation and source-recovery tests remain active. AppHost also checks highlight suspension, busy scan exit/navigation veto and restoration of the worker's manual pause. All source folders, publishing draft/account storage and mutexes are isolated. Inspect simple-workspace.png and unified-workspace.png in the Layouts artifacts; they contain generated footage, not personal recordings. No live publication is exercised.

Finishing.cs checks the release assembly's timeline viewport mapping and unchanged trims, nominal frame stepping, edited/source playback, keyboard-help visibility at minimum size, reachable cancellation with a successful retry, destination/completion controls and selection of the completed file in Publishing. Storage is isolated and footage synthetic; it performs no uploads.
