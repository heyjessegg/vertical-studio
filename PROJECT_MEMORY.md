# Vertical Studio project memory

This is the portable project brief for a new developer or AI session. It records the owner's decisions and the reasons behind them. Read the latest [change history](CHANGELOG.md), [README](README.md), [engineering handoff](desktop/HANDOFF.md) and [working instructions](AGENTS.md) before changing code. The current checkout and tests take priority over an older downloaded copy.

## Owner and product

The owner makes gaming highlights on Windows using Medal. The goal is to go from saving a clip to a finished vertical video with as few repetitive steps as possible. Keep the normal workflow free where possible. Prefer simple names, obvious buttons, sensible defaults and visible recovery over a list of technical settings. The creator decides which clips go to which accounts. The system should work without any social account for editing and exporting.

## Decisions to preserve

| Area | Agreed behavior | Reason |
| --- | --- | --- |
| Import | Open clips starts in C:\Medal\Clips. Drop one file to preview or trim. Drop multiple files to process the full clips. | No need to handle a queue manually. |
| Auto Export | Internal worker in the unified app (supersedes the separate watcher; see dated decision below). Handle new recordings, wait for stable files, retry busy files and avoid duplicates across restarts. | Saving a highlight during play should require no further interaction. Never automatically post on capture. |
| Valorant | 178% square gameplay over a blurred portrait background, kill feed separately visible above the play area. | The center crop otherwise loses important events. |
| Rocket League | 222% tall 4:5 gameplay. No separate boost overlay. | The owner preferred a larger, simpler gameplay view. Do not bring back discarded templates. |
| Files | 1080 × 1920, 60 fps masters in separate game folders. Human-readable date, local time, game and layout. Preserve originals and number duplicates. | The owner uses folder shortcuts and identifies exports by name. |
| Branding | Keep the custom Vertical Studio icon in the app, taskbar and tray. The original PC also has game-folder shortcuts. | Shortcuts and their targets are machine-specific. |
| Captions | Suggest editable platform-specific post copy and hashtags locally. | The request was for social captions, not speech transcription or burned-in subtitles. |
| YouTube | 1080p/60. Review title, audience and visibility. Preserve private-to-scheduled-public support. | The owner wants platform-specific controls. |
| Instagram | One preset, 720 × 1280 at 30 fps, maximum video rate 3 Mbps. One explicit Publish Reel now action authorizes automatic publication when ready. | The owner confirmed 720p worked. Larger 1080p/30 and 1080p/60 transfers were inconsistent. Avoid reintroducing format selectors or Test only. |
| TikTok | 1080p/60. Primary action opens TikTok Studio in a dedicated WebView2 profile and starts uploading. The creator clicks Post. Keep optional inbox drafts. | The owner wanted to avoid the phone inbox. The personal utility has no audited public Direct Post integration. |

## Lessons from debugging

- Instagram can return HTTP 400 ProcessingFailedError even when a later check says FINISHED. Save the same container, never resend merely because of this response and never publish before FINISHED. Check at one-minute intervals up to five times. If still pending, preserve the ID for a later check and explicit confirmation. Never turn a legacy test upload into a real post.
- The separate Meta 200/5258005 access block occurred during profile lookup. Verification was followed by a successful lookup and later owner-confirmed 720p posting. The cause was never confirmed. Do not assume reducing polling prevents security prompts. The app does not need a webhook to perform these status checks.
- TikTok Studio can insert the filename into Description before the caption is pasted. Select and clear only the recognized default or duplicated prefix, verify the result and preserve human edits. Login is separate from the optional API account. The user owns the final Post click.
- Earlier builds encountered antivirus quarantines. Preserve security protections, inspect warnings and report issues rather than adding blanket exclusions. Build from source in a separate folder and avoid overwriting a running installation.
- GitHub Pages supplies the live homepage, terms, privacy and TikTok URL-prefix verification. Do not change those URLs or the verification file during unrelated work. The content of every commit sent here is public.

## Current checkpoint

The initial source handoff built successfully from a clean checkout on Windows. Local tests covered both layouts, locked-file retry, restart deduplication, platform formats, simulated publishing and recovery, and a local TikTok caption fixture. No test proved live third-party interfaces will remain stable. Treat provider login state as unknown on a new machine. The app's account files are private to the Windows user and outside Git.

At the initial handoff, no next feature had been approved. The folder, setup, Auto Export activity, publishing recovery and visual regression updates are recorded below. Additional private real-footage checks remain useful for HUD themes and game updates. Ask the owner about product priorities when a choice matters. Do not carry out a real post to test something.

## Continuing the work

Open the repository root in the new coding session. Use [SYNC.md](SYNC.md) to enable local automation. Before finishing a change, update this file if a decision, limitation or next step changed. Update the engineering handoff for implementation changes and record new verification evidence. Keep private account details, tokens, session contents, personal files and raw conversations out of this document.

## Folder settings and setup update · 2026-12-22

The owner approved configurable clips and export folders and clearer setup errors. Settings are per installation in ignored Folders.json beside the app. Defaults remain C:\Medal\Clips and the app Exports folder. The editor, publisher and watcher use the selection. No existing videos move.

Folder changes require the watcher to finish and quit, avoiding an in-flight job changing destinations. A new source folder is seeded at first watcher start and ignores existing recordings. Returning to a known source resumes its separate ledger. The default source retains the original ledger, and export-only changes preserve duplicate protection. Nested or identical source/export folders are rejected to avoid recursive exports.

Both executables now locate a complete FFmpeg/FFprobe pair together, preferring the app folder then the newest complete Medal recorder folder. Missing tools leave editor Settings accessible. No live uploads or account access are needed for this feature.

Verification passed on Windows with desktop/build.ps1 and the complete desktop/test.ps1 suite, including isolated Settings dialog save, cancel and recovery checks. Development output remains in ignored desktop/out. The installed app was not replaced.

## Ongoing local deployment · 2026-12-22

The owner subsequently requested deployment of the tested app and every completed app update to their existing installation, while retaining the canonical GitHub checkout for development. The destination is stored only in local Git configuration as verticalstudio.deploypath. Read it for future updates and run desktop/deploy.ps1. Preserve installed presets, media, folder settings and watcher history. The command updates a fixed list of program files and bundled instructions with backups and hash verification after the build and offline tests pass. GitHub sync remains a separate required step.

Earlier chat workspaces are historical snapshots rather than runtime dependencies. They may contain unique media and local account test artifacts, so do not delete or publish them as part of deployment. The owner asked whether deletion was safe, without requesting deletion.

## Preset reference preview correction · 2026-12-22

The owner clarified that the portrait preview should show what the selected preset looks like before importing footage. The old startup handler searched for one historical recording suffix, which no longer matched the local sample names. Reference selection now finds game-named videos under the installation's Source Clips folder. Startup and preset selection render the matching sample using the current layout. Refresh preview also works before import. References remain separate from the imported clip, so export still requires the owner to open footage. Personal samples remain local and are preserved by deployment.

## Auto Export activity · 2026-12-22

The owner approved a visible queue and recent history. The editor's Auto Export activity button and the tray's View activity entry open the same automatically refreshing view. Show waiting, exporting, completed and failed states, progress, attempts, retry time, error details and saved-file locations. Failed clips retain automatic retry behavior. Opening the view does not launch a watcher or access social accounts.

Activity snapshots are local to each source ledger and keep 200 recent historical entries plus current queued clips. Existing seeded files and older completions are not reconstructed from the ledger because it does not distinguish ignored recordings from exports or store output locations. Preserve that ledger as the duplicate authority. Activity write failures must never prevent exporting. On restart, unfinished work is rediscovered using the existing stability delay. Last-update information warns about potentially stale status rather than claiming a stopped watcher is running.

## Publishing recovery and visual regression · 2026-12-22

The owner approved the fourth and fifth recommendations, clearer publishing recovery and stronger visual regression coverage. Recovery labels derive from existing local draft records, preserving old drafts without a schema migration. The clip list shows destination states and View recovery selects the relevant destination without contacting a provider. Saved Instagram uploads have a dedicated check/review action with cooldown guidance. Preserve the original account match, saved caption, fresh readiness check, explicit publication and duplicate warnings. Unknown status values retain the saved upload ID. A missing publication response must stay Outcome unknown. Opening a platform for verification must not prepare or upload a file.

Visual regression fixtures are generated locally and contain no personal recordings. They check gameplay geometry, zero/two/five-row Valorant feed transitions, exact crop boundaries and rejected out-of-bounds layouts, and silent 24/30/59.94 fps inputs becoming 60 fps masters. Use broad colour checks away from compression edges rather than brittle whole-image hashes. Real HUD themes, GPU encoder differences and provider behaviour still need separate verification when relevant.

## Visual layout designer and custom games · 2026-12-22

The owner requested an easier editor, independently movable crops/elements, creation/deletion, named presets and Save as for other games, inspired by StreamLadder. They explicitly included per-game Auto Export selection. An original local designer now sits alongside the working quick editor, preserving built-in presets and automatic Valorant feed rendering. Reusable layouts are separate from clip selection and trim times.

Up to 12 video crops, text or copied image overlays share one 16:9 source. The designer supports drag/resize, source reframing, layer order, locks, visibility, undo/redo and exact export stills. Presets, images and rules live in ignored Layouts beside the app and survive deployment. Editing uses a still frame and approximate blur. Playback, keyframes, automatic captions and safe-zone guides are deferred. A copied Valorant layout has a fixed HUD crop; keep the quick preset for automatic row detection. The old quick batch remains a two-game workflow.

Auto Export loads assignments at startup; changing assignments requires quit after the current clip. Assigned presets are read afresh for each job. First enabling a custom game seeds existing recordings without exporting them, even with an existing source ledger. Built-in overrides do not reseed. Preset changes and restarts do not duplicate completed outputs. No social transfer is connected to this workflow.

## Unified preset workflow and HUD crop presets · 2026-12-22

The owner clarified that saved designer layouts must appear in the main dropdown and detailed crop settings should not clutter the front screen. The main editor now shares the saved library, opens the selected layout for editing, refreshes after designer saves, and supports custom references, trim/export and selected-layout batches. Built-in batches retain per-file game detection. Original quick settings remain available inside the designer to preserve the original rendering controls.

The owner then requested reusable crop presets for Valorant automatic kill feed and Rocket League boost meter. Add crop... inserts either as an independent editable element. Automatic feed detection reuses the original detector, hides empty rows and anchors active rows to the bottom of each independently positioned/resized element. New Valorant copies retain their automatic setting. Older saved fixed crops are not silently changed; enable detection or replace them. The boost meter is an adjustable rectangular HUD crop, not telemetry recognition, and is not added to the original Rocket League layout automatically. This explicitly adds an optional element without reversing the owner's earlier preference for a simple built-in Rocket League view.

Custom layouts remain local and work through manual export and assigned Auto Export. The editing still approximates detection/edges; exact previews and exports use the mask renderer. Real HUD scales/themes still require source-crop adjustment and private visual review.

## Built-in designer library and private HUD review · 2026-12-22

The owner requested both existing game presets in the designer library and a local check against their source clips. The library now lists permanent built-in entries before saved layouts. Each selection creates a fresh editable copy of the installed quick settings; saving creates an independent custom entry and cannot delete or overwrite the original. Quick preset settings follows the game selected inside the designer and restores the main selection afterward.

Private Valorant footage revealed an empty solid red bar being treated as a kill entry. Shared row detection now also requires bright neutral text/icon detail. Sampled real kill entries remain visible and the blank bar is hidden. The Rocket League boost crop already contains the full meter in the sampled gameplay frames, so its coordinates remain unchanged. Private clips and review renders stay local and outside version control. These checks do not establish compatibility with every HUD theme or scale.

## Designer reference footage · 2026-12-22

The owner requested automatic sample previews in the designer, matching the main screen. Opening the designer without imported footage and choosing a preset now loads a local sample by game name. Reference footage remains separate from the imported clip, is clearly labelled and cannot become an MP4 export implicitly. Exact preview stills are allowed. Importing footage takes precedence and subsequent preset selection preserves it and its trim. Missing or unreadable references clear stale images. Samples and clip selection are never saved into preset JSON.

## Designer playback and timeline · 2026-12-22

The owner requested moving previews to inspect kill feeds and boost meters throughout clips. This supersedes the earlier playback deferral: the designer now offers Play/Pause, a seek timeline and elapsed/total time for references and imported clips. Preview is silent at 30 fps, using the existing editing compositor and per-frame feed detection; exact blur and feathering remain available through Preview export. Audio preview and keyframes remain deferred. Playback spans the whole source and does not change export trim or preset persistence. Scrubbing pauses; end-of-clip Play restarts. Source/preset changes and closing stop the owned decoder. Only the latest decoded frame is retained, allowing frame drops instead of unbounded memory growth on a busy PC.

## Preview audio and main-screen playback · 2026-12-22

The owner requested audible previews with mute/volume in the designer and moving playback on the main screen. This supersedes the earlier audio deferral. Both screens share the local preview decoder and session-only sound preferences, defaulting to 50% volume, with explicit Play. Volume applies only to the opened preview audio instance; exports, presets, source recordings and system volume stay unchanged. References remain preview-only and imported clip/trim state survives preset changes. The main moving canvas is read-only; layout changes belong in the designer. Preview audio follows the first track, and clips without audio or with unavailable audio output retain video playback with guidance.

## Owner verification preference · 2026-12-22

The owner will check updates in the app personally from now on. Continue automated build/tests, documentation, GitHub sync and the authorized deployment workflow, but do not launch the installed app or play recordings for manual verification unless asked again. Deployment still requires the editor closed and Auto Export to quit after its current clip; a statement about checking updates is not confirmation that the watcher has stopped.

## Unified editing workspace · 2026-12-22

The owner requested one screen for layout editing, clip preview and export. Normal launch and the existing --designer shortcut now open the same workspace directly, initially selecting Rocket League. The left library, central editable portrait, right source crop/properties, and bottom playback/audio/trim controls share one source and layout. This supersedes the earlier separate quick-editor/designer arrangement. Settings, publishing and Auto Export tools remain explicit toolbar actions; their secondary dialogs retain their existing roles.

Exact still previews appear over the portrait and return to editing on a click, an edit or Play. Unedited built-ins keep original exact rendering and output naming; edits render the current custom arrangement even before saving. Save selects the new entry immediately; original built-ins remain independent. Multiple imports retain full-clip batches: unedited built-ins detect each game, while edited/custom layouts apply one snapshot to every file. Stop after current clip preserves the current job. Batch completion does not replace the editing clip, layout or trim. No preset migration, account changes or watcher routing changes are required. The owner continues to handle installed-app usability and audible-output checks personally.

## Auto Export waits for games · 2026-12-22

The owner reported lower game FPS during automatic encoding and requested export only after closing the game. Auto Export now holds all queued clips while any configured game process is running, including minimized games, and resumes after an approximately ten-second cooldown. Defaults cover Valorant and Rocket League; Settings accepts additional exact executable names for other games. Launchers are deliberately excluded so they do not keep the queue blocked indefinitely. Existing settings inherit defaults without an automatic rewrite.

If a listed game starts during an automatic render, the watcher stops only its own video-tool processes, discards unfinished render files and leaves the source queued to restart later. Deferral does not increment failures or mark the ledger. Completed exports, first-start seeding, retry backoff, pause/quit, custom assignments and duplicate protection remain intact. Manual editing, playback and explicit exports are unaffected. Detection is polled, not instantaneous, and other games need their executable names configured. The activity header and row details show why exports are waiting; inability to inspect running games also keeps them queued.

## One application lifecycle · 2026-12-22

The owner requested one application instead of separately launching and closing three executables. VerticalStudio.exe now owns the editor, Auto Export worker and TikTok upload window. Normal launch starts Auto Export; --background starts only the tray. Reopening activates the existing editor. Hide to tray keeps the worker running; closing the editor or Exit app requests full shutdown, honors unsaved edits and busy publication, then waits for the current automatic clip. This supersedes earlier separate-watcher instructions. Game-aware waiting, ledgers and explicit publishing remain unchanged.

Settings and game assignments coordinate stopping/restarting the internal worker and preserve manual pause. Startup remains opt-in and retains the existing enabled/disabled choice. Migration backs up and removes only known old program files, redirects existing legacy shortcuts, and preserves local presets, media, history and the existing WebView2 account profile. One application executable still uses FFmpeg and WebView2 runtime subprocesses. The owner continues to perform installed UI checks personally; do not automatically open the editor or account windows for acceptance testing.

## Simpler review screen and automatic frames · 2026-12-22

The owner requested automatic frame refresh and an easier interface for new users. Normal startup now focuses on selecting a preset, opening a clip, playback/trim and export. Edit layout reveals the existing full editor without switching windows or changing the preset; Done editing collapses it again. More tools reveals advanced and Auto Export actions. Play and audio remain explicit. Paused Time changes and timeline dragging refresh automatically with a short debounce; stale asynchronous frames never replace a newer selection, playing clip or closed window. Existing live layout composition still redraws immediately.

The owner also authorized removing obsolete program copies from the configured installation. Remove only verified old app backups and executable .bak files, retaining one recent recovery backup. Preserve presets, recordings, reference images, test exports, current dependencies, instructions and account state. Unknown files are not presumed obsolete.

## TikTok caption selection correction · 2026-12-22

The owner reported Description retaining the filename with its final character missing. The old DOM Range selection could be lost by a controlled editor before native Backspace. Caption replacement now uses native Ctrl+A, verifies the full selected text, clears it and inserts plain text through the browser input API. Recognized-default-only replacement, bounded retries, human-edit protection, caption verification and explicit Post remain. A local fixture models selection loss and requires native selection/insertion; it is not proof of the current live TikTok page.

## Publish selected destinations together · 2026-12-23

The owner requested one button to publish the current clip across its selected platforms, and chose to retain TikTok Studio with the final Post click. Publish selected platforms reviews ready accounts, platform captions, YouTube title/privacy/audience and explicit outcomes together. After one confirmation, independent tasks upload to YouTube, publish an Instagram Reel when ready, and open TikTok Studio with its caption. Direct YouTube/Instagram accounts must be connected. Missing setup, prior actions and saved uploads are explained as skipped; the individual publishing/recovery flows remain available.

This is per clip, never Auto Export or a multi-clip bulk action. One platform failing does not retry or roll back the others. Existing/uncertain outcomes are never silently resent by the combined button. Account and clip identity are rechecked; pending Instagram uploads retain their recovery records. A TikTok browser handoff is Finish on platform, never automatically Published. YouTube visibility is preserved and scheduling remains in its individual review.

## Main window X hides to tray · 2026-12-23

The owner requested that closing the desktop window minimize to the system tray, with full exit available from the tray or Task Manager. This supersedes the earlier X/Exit app behavior: the main editor X and Alt+F4 now hide the existing window, stop preview playback and retain the clip, trim and unsaved layout in memory while Auto Export continues. Removed the desktop Exit app button; Exit Vertical Studio remains in the tray. Reopening the shortcut or double-clicking the tray icon restores the same session.

Explicit tray exit and updater --shutdown still perform the existing unsaved-work/busy-publication checks and wait for the current automatic export. The hide behavior applies only to user closing of the hosted main editor; secondary dialogs retain their close behavior. Forced termination in Task Manager remains an operating-system action, not a save/quit workflow.

## Startup preference and YouTube defaults · 2026-12-23

The owner explicitly opted into Windows sign-in startup, hidden in the tray with Auto Export running. The existing Startup shortcut targets the configured installation with --background; keep it enabled across deployments. This is a local preference, not automatic startup installation for other users. Games still pause automatic rendering. Windows startup occurs after sign-in, not before login.

At the owner's request, YouTube Edit and Share now defaults to Public and Not made for kids on opening and each clip selection. The creator can override either before the explicit review. This supersedes the earlier private/unspecified audience defaults; existing posts are unchanged and scheduling still requires choosing Private. Both individual and combined publication use the same controls.

## Varied local captions · 2026-12-23

The owner found the five-caption cycle repetitive. New suggestion now combines 40 openings per built-in game (32 generic) with 16 optional follow-ups, yielding 640/512 wording combinations before a clip repeats. Drafts retain used combinations and 12 recent openings; a session queue also varies openings across clips. Five relevant hashtags vary by game and platform. These are curated local suggestions, not live trend rankings, AI footage analysis or unlimited unique text. Existing drafts remain intact until New suggestion; only the current platform changes and edited titles are preserved. No subscription, account access or external inference service was added.

## Public release goal and AI direction · 2026-12-23

The owner intends to distribute Vertical Studio through GitHub and wants ordinary users to download and run it without developer tools, separate AI installations or API-key setup. Apply this requirement to future updates and release packaging. Worldwide is the requested hashtag-trend target; do not silently substitute a single country's ranking or describe limited regional evidence as a worldwide ranking.

AI captions based on clip content remain requested but unimplemented. The recommended public-release architecture is a hosted service that holds provider credentials and supplies clip analysis plus sourced trend data, while the Windows editor/exporter remains usable offline. Provider choice, hosting, funding, quotas and any account requirement are unresolved, not owner-approved purchases. A shared paid API key must never ship in the executable or repository. Local AI may be an optional later mode; model downloads and hardware requirements conflict with the desired minimal setup. No real footage has been sent for AI analysis.

## AI caption plan withdrawn · 2026-12-23

The owner prefers no ongoing costs and authorized abandoning footage-based AI captions if unavailable under that constraint. Combined with the download-and-run requirement, stop the proposed hosted AI/trend service work and retain the existing local editable suggestions. This supersedes the pending AI implementation direction above; it is not a claim that local video AI is impossible. No suitable no-service-cost, minimal-setup implementation has been established for this app. Do not introduce paid hosting, API usage or model installation without a new owner decision. Keep avoiding ongoing service costs in future design choices. Worldwide remains the targeting preference if a future trend feature is reconsidered.

## Local Valorant highlight reels · 2026-12-23

The owner requested one-button candidate discovery from VODs followed by review before exporting, entirely local with no ongoing costs. Create highlight reel opens a separate review tool without changing the main editor's clip/layout. A twice-per-second kill-feed scan proposes windows with configurable lead-in/follow-up, merges overlaps and splits long activity into at most 90-second candidates. It detects feed activity, not player identity or best plays; every candidate starts unchecked. Playback, trim edits, manual additions/removal and Keep selection precede one chronological vertical reel export.

Use existing local video tools and built-in/saved Valorant layouts. No AI model, hosted service, account access or social publication was added. Auto Export pauses through the existing coordinated configuration path while the tool is open, preserving its previous pause state. Scanning/rendering stops when configured games run. Review sessions are not persisted; closing unsaved review asks before discarding. Existing VODs/presets/exports remain unchanged.

## Personal kill banners across appearances · 2026-12-23

The owner prefers the bottom-centre personal kill banner over the feed and requested support across skin/upgrade artwork. Online catalogue and designer references support a shared HUD region and varied component artwork. Use a template-free local detector, not a fixed skull/colour match or a downloaded skin library. Personal kill banner now defaults to a normalized 1080p region (840,740,240,240), streaming 96-square RGB samples at 4 fps. Contrast, temporal persistence and central concentration identify candidates. Adjustable sensitivity and scan area address variation; feed scanning remains an explicit fallback, with separate session crops. This supersedes feed-only default discovery above without changing exported automatic-feed crops.

The implementation has no skin whitelist or ongoing cost, but universal real-skin accuracy is not established. Synthetic geometric/encoded-video fixtures are evidence of general appearance handling, not proof of every skin, upgrade, animation or future HUD. Hidden HUDs, scene detail, overlays and spectator footage remain risks. Keep review-first selection, manual additions and truthful limitations. Research links and test scope are in desktop/docs/Valorant Banner Research.md. No real footage or account data was uploaded.

## Navigation, visual presets and contextual editing · 2026-12-23

The owner approved the first three usability priorities together. The normal workspace now has Clips, Editor, Highlights and Publishing sections in one window. Settings, Activity and worker status remain in the sidebar. Clip/trim/layout and embedded highlight/publishing state survive section changes in memory; this is not persisted project recovery. Busy scans, exports and publication block navigation. Highlights finishes/stops the internal worker on entry and restores its prior running/manual-pause state on leaving. Closing to tray retains sessions; full exit still honours dirty reviews and publication vetoes.

Preset cards are local schematic layout thumbnails grouped by game, with search, built-in/custom/favourite filters and explicit save/copy/rename/delete actions. The actual centre preview continues using references/imported clips. Favourites live in Layouts/Library.json and must be preserved with other local presets. Built-in renderers and saved IDs/Auto Export assignments remain intact. Contextual controls, an Add element menu, optional Advanced coordinates and snapping/guides simplify editing while retaining precise controls. No AI service, new runtime dependency, cloud storage or publication automation was introduced. Current Clips browsing is bounded (up to 200 results from at most 500 folders/5,000 media entries); publishing uses scrollbars on narrower displays. Real footage previews and platform setup remain separate from schematic cards.


## Visual timeline and local projects · 2026-12-23

The owner approved priorities 4–5: visual trimming plus saved projects and automatic recovery. The editor now has a bounded eight-thumbnail strip, draggable start/end handles synchronized with numeric trims, keyboard adjustments and markers for reviewed highlights using the same recording. Playback retains its whole-source behavior; the range controls exports. References remain preview-only. Audio waveforms, multi-segment/split editing and keyframes remain future work.

Project saves are separate from reusable preset saves. Local .vstudio.json snapshots retain source identity/location, layout, trim/preview time, built-in settings and highlight review/scan options. They do not copy media, modify Auto Export assignments or store accounts/publication state. Projects and Layouts/Images belong in installation backups and stay out of Git. Updates preserve them. Explicit relinking requires original size/mtime; this is a local changed-file check, not content verification or media packaging.

A separate recovery snapshot is written every ten seconds at safe idle points, before manual export and on normal exit, using atomic replacement and a last-good backup. Continue editing offers restoration on next editor open; it never resumes scans, playback or publishing. Previous recovery is protected until the user continues, starts a new project or saves the current session. Normal exit can retain unsaved preset edits inside recovery without writing the preset library. If saving fails, the existing unsaved-work prompts remain. This supersedes the earlier session-only limitations. A crash may lose changes after the most recent successful save; no cloud or recurring cost was added.


## Non-destructive section editing · 2026-12-23

The owner requested splitting clips, deleting unwanted sections and exporting the remaining parts as one video. Keep one source recording and one shared layout per project. The original timeline stays visible; removed sections are marked and restorable rather than physically deleting media. Dedicated cut undo/redo/reset is separate from layout history. Global Start/End intersects the kept sections. With cuts present, playback skips removed intervals; seeking can inspect the original footage. Opening another clip resets cuts, while changing the layout preserves them. Batch and Auto Export remain full-clip workflows.

Projects/recovery now write version 2 with validated ordered sections covering the original recording; version 1 projects still open without cuts. Older applications must reject new projects rather than silently export removed footage. Joined manual exports use existing per-range compositors and concatenate normalized 1080p60 results with audio; multiple separated ranges use consistent CPU encoding, while a single surviving range can use the usual GPU path. Final output is committed only when complete, with existing files protected. Up to 200 sections and 0.1-second minimum split spacing bound work. No transitions, reordering, multiple source files, cloud processing or ongoing cost was added. Preview joins may briefly pause during decoder handoff; export joins have no deliberate gap.

## Faster review and portable setup · 2026-12-24

Roadmap items 6–8 add local thumbnail review cards with Keep/Skip/Replay and keyboard controls; source-identity-checked Reviews caches restore scans/decisions without rescanning. Keep defaults remain false. One reel merges overlaps; Separate clips deliberately retains each selected interval as its own video, including overlaps, and completed files survive a later cancellation. Review caches are private local state, backed up with Projects and recordings.

The editor now calls its local export Save video (MP4). Approximate platform guides are preview-only, not authoritative platform specifications. Publication reviews include explicit playable previews with initial mute; account rechecks, duplicate protection, per-platform results and TikTok's final Post remain mandatory. No publishing is connected to Auto Export.

First-run setup and an allowlisted portable ZIP move toward public distribution. Preserve existing owner defaults; fresh users may explicitly download pinned FFmpeg 9.1 from Gyan's release, checksum verified before installation. The ZIP does not redistribute FFmpeg/Medal binaries. Retain upstream license/docs when installing tools. Original synthetic demo footage is bundled/generated without personal clips or copied game artwork. Editing remains local without ongoing charges. Windows/.NET prerequisites, optional WebView2, app licensing/signing, clean-machine verification and social OAuth onboarding remain public-release work; do not claim completely zero-setup distribution or choose an application license on the owner's behalf.

Outstanding test risk from this update: an intermittent built-in batch-routing assertion appeared during two long editor runs, then passed in focused/full-layout and instrumented reruns. Keep the new selection/name/snapshot assertions and batch-result diagnostics; do not erase or claim a confirmed root-cause fix without a reproducible explanation.

## Resolved batch-state mismatch · 2026-12-24

The earlier intermittent batch-routing risk is now reproduced and corrected. Windows .NET Framework reflection caches can enumerate fields in a different order after garbage collection/member lookup, so JavaScriptSerializer can produce different text for an unchanged layout. Comparing that text directly to the saved baseline incorrectly classified an untouched built-in as edited, applying one custom layout to unknown games.

SnapshotJson now sorts object keys ordinally while preserving array/layer order and every value. Preset comparisons normalize older baselines too; real changes (including layer order, IDs, flags, text and crops) remain edits. Project/recovery encoding uses the same stable representation to avoid false changes from reflection order. Keep version-1/2 compatibility; no source-media or preset migration is needed. The previous risk notes remain as historical context, superseded by this reproduced cause and regression test.

## First public portable preview - 2026-12-24

The owner chose free use of official binaries while retaining source/code rights, rather than an open-source licence. LICENSE.txt permits personal/commercial video creation with the official application; preserve third-party notices and direct users to the official GitHub release instead of redistribution. No owner credentials or provider registrations are bundled. Public social onboarding remains separate work; do not imply that downloading the editor enables all API publishing without setup.

Portable packages now include a source revision, per-file length/hash manifest, free-use licence and external ZIP checksum. Packaging accepts only program files, public instructions and generated silent demo footage. The preview is unsigned and explicitly not clean-PC/high-DPI certified. Same-host extracted-assembly checks passed with isolated state and managed tools, alongside the complete offline suite. Windows Sandbox is unavailable on this host; no OS features, display scale or startup settings were changed. Follow desktop/docs/Release checks.md before promoting a stable release. The installed owner app already has the batch fix; this packaging-only update does not replace or restart it.

## Usability polish: Home, editor and presets - 2026-12-24

The owner prioritized simplifying the existing workflow without removing features. A newly created foreground app window opens Home with clip, VOD-highlight and continue-project actions, a demo entry and first-export guidance. Reopening from the tray retains the current screen/session. Continue distinguishes in-memory edits, pending recovery and opening a named project; no automatic playback/export is introduced.

Keep Save project, Save preset and Export video visibly distinct. The library can collapse; entering layout editing hides it to give the video and contextual element inspector more room. Preset management stays behind Manage presets, with larger schematic cards and protected built-in labels. Saving a built-in through the UI requests a named independent copy. Auto Export's current per-game assignment is explained alongside the library; selecting a preset must never silently reassign the watcher. All original controls, quick settings, crops, cut editing, publication review and local state remain accessible.

## Timeline, export and interaction polish - 2026-12-24

Items 3, 5 and 6 add source-time timeline zoom/pan, nominal frame stepping, explicit finished-edit versus whole-source playback, keyboard help and manual-export progress/cancellation/completion actions. Finished-edit playback now respects trim-only edits too. Viewing the whole source never changes export ranges. Zoom is transient UI state and does not alter project schemas or trims. Frame steps use probed average frame rate (60 fallback); exact variable-frame-rate frame indexing remains future work.

Manual cancellation reuses the thread-scoped render guard, owns only its render processes and preserves atomic output commit/cleanup. It does not stop Auto Export or unrelated previews. Review & share refreshes the local Publishing library and selects the completed file, without uploading. Size is a rough 18 Mbps video plus audio estimate. Public downloadable preview is not rebuilt by this source/install update; clean-PC/high-DPI and public provider onboarding remain outstanding.

## Portable preview 2 - 2026-12-24

Rebuilt the public Windows ZIP with the Home/preset/editor polish and timeline/export finishing controls. README now points to v0.1.0-preview.2; preview 1 remains available. Retain the unsigned prerelease status, free binary use with reserved code rights, separate video-tool download and explicit social setup requirements.

Windows build and complete offline suite passed. The 19-file package manifest and four negative archive fixtures passed. A fresh extraction passed missing-tool guidance, verified managed tools without Medal, setup, demo import, three window sizes and trimmed 1080x1920 software export. The extracted executable also passed the new timeline modes, frame stepping, cancellation/retry and local Publishing handoff checks. Synthetic screenshots were inspected. No personal footage or live provider transfers were used. Final distribution is packaged from the clean reviewed revision with a ZIP checksum. Clean-PC, actual-DPI and live-provider acceptance remain outstanding. This packaging-only task leaves the already-current installation and worker running.

## Rocket League boost built-in - 2026-12-24

The owner requested promotion of Rocket League w/ Boost and removal of the no-boost built-in. Reuse built-in index/key 1 rather than adding another built-in; retain favourites, local legacy settings, custom presets and Auto Export assignments. The promoted layout uses the existing crop preset: source 1576,778 at 228x228; output 764,1540 at 256x256. No local preset IDs or user data are bundled.

Default Rocket League exports now use the layout compositor so preview/manual/batch/watcher agree. Saved no-boost built-in projects explicitly retain the old renderer, including split/join exports; selecting the current built-in opts into boost. The owner's saved boost copy remains because existing per-game assignments may reference it. The previous clean-PC/display checks were cancelled by the owner; no Windows features, scale settings or restart were changed.

## Portable preview 3 - 2026-12-24

The public portable refresh includes Rocket League w/ Boost as the built-in default, replacing the no-boost entry while preserving older project layouts and saved custom presets. README targets v0.1.0-preview.3; retain earlier previews. Build/full offline suite, the 19-file manifest/hash check and four negative archive fixtures passed. The extracted executable passed fresh setup, managed tools without Medal, demo import, window bounds, portrait export, timeline/cancellation/review handoff, rendered boost placement and old no-boost project compatibility. Synthetic footage only; no real provider actions or private data in the archive. Publish ZIP and checksum from the clean reviewed revision after final extracted checks. The installed app already has this runtime and is left running. Clean-PC/display tests remain cancelled/pending, and the release stays an unsigned preview.

## In-app updates and trim preview - 2026-12-24

Owner requested a GitHub update button that preserves presets/projects/videos and a preview that follows trim dragging. Home now exposes Check for updates, with explicit Download and restart. Use unauthenticated official releases listing (including previews), numeric version ordering and official Windows ZIP/checksum assets; never silently download or downgrade. Runtime version is 0.1.0-preview.4 and must advance with future releases. GitHub source sync alone is not an app release.

Updates verify the external checksum, optional GitHub digest, exact ZIP inventory and clean per-file manifest. Only bundled program/docs files are replaced; existing demo footage and all personal state remain. Back up replaced files under Update Backups, roll back on failure, and use the existing AppHost safe-exit flow. A temporary copy of the current app waits for confirmed shutdown, then re-verifies and installs; no permanent standalone updater or forced process termination. Busy editing/publication can veto, and current automatic export finishes. Temporary staging and recovery backups may remain. Public builds remain unsigned; no clean-PC/DPI claims.

Trim handles now move the playhead to their boundary. Frame requests are throttled/coalesced instead of repeatedly resetting a debounce timer, so continuous dragging shows intermediate frames and then the final selection. Cancellation generations still prevent results from superseded sources/playback being adopted. Source-time filmstrip, trim values, cuts and project formats are unchanged.

Portable packaging now explicitly emits forward-slash ZIP paths under both Windows PowerShell and PowerShell 7. Do not revert to Compress-Archive: its Windows PowerShell path format fails strict in-app update validation. The package guards now test this compatibility case.

Write the update-ready marker inside the coordinated shutdown routine, after the active worker finishes and before ExitThread, rather than relying on an async caller continuation after UI shutdown. Busy/unsaved-publication vetoes must never authorize the helper.

Build/full offline, updater preservation/rollback/lifecycle, continuous-trim and extracted-package checks passed. Local deployment is pending: the installed app did not close on the graceful request, so the deployment guard stopped before replacement. The owner has been asked to exit through the tray. Finish that local step when they confirm; do not force-terminate it. Prepare preview 4 from the clean reviewed commit and repeat final package checks before publication.

Preview 4 publication completed: https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.4 targets d70be404bb6ea59d7bf235a5ef31b85b15a77535. The clean final ZIP passed repeated extracted/archive checks and the shipped updater accepted its manifest. GitHub asset digests and a fresh public download matched the tested ZIP (SHA-256 40aaf3dec7fb2aff622f6cdfefc2caba4175c4b7c744c373b40ecd1505ce5bbc). The actual Framework updater successfully queried public GitHub and reported preview 4 current. This was a public metadata/download check, not a social upload. Local deployment remains pending safe app exit; no installed files were replaced.

## Selective Auto Export games - 2026-12-24

Owner requested automatic export for selected games only. Settings now has an Auto Export games checklist for the two built-ins, assigned custom games and previously saved selections. Folders.json AutoExportGames is null for legacy behavior (all supported games) until the checklist is saved; an explicit empty array disables all games, while a populated array is the normalized game-name allowlist. Adding a custom assignment after an explicit selection requires checking it in Settings. Keep game-process FPS protection separate from export eligibility. No owner game choices were changed automatically.

The worker snapshots selection when started through the existing coordinated Settings workflow. Recognized clips discovered while their game is disabled are marked ignored in the existing ledger and removed from pending activity; enabling a game later must not backfill those clips. Current exports finish before Settings opens. Manual exports, presets and projects are unaffected. The public preview-4 ZIP is unchanged by this source update.

Verification: Windows build, complete offline suite and deployment preservation/rollback fixtures passed. The Settings screenshot was inspected. All 15 installed program files and the updated Quick Start match the build; all 14 audited local data files retained their hashes before restarting one installed background app. No personal footage was exported and no live social provider was used. This successful deployment also resolves the previous pending update-button and trim-preview installation. The public preview-4 ZIP remains unchanged; this feature is in the source and configured local installation.

## Portable preview 5 - 2026-12-24

Owner requested the public ZIP with Auto Export game selection and all current fixes. Release version advances to 0.1.0-preview.5 so preview-4 update checks can discover it. Keep the fixed package allowlist, matching checksum and clean source manifest; retain older releases. This packaging refresh leaves the already-functional installed app and worker running. It does not change local selections, presets, projects or recordings.

GameSelection.cs can now target an extracted release assembly without launching Main. UpdateCompatibility.cs loads the previous public updater to verify/apply the new clean ZIP in synthetic storage, checking program backup and preservation. Release verification must include these checks alongside the usual full offline and extracted-app checks. Clean-PC/DPI and public social-onboarding limits remain; do not claim those passed.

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

## Automatic Valorant trims and saved-video replacement

Owner requested automatic event trimming on new Valorant Auto Export clips: fixed 5 seconds before / 3 after, overlapping windows merged, assigned layout retained and review before posting. Reuse the local personal kill-banner detector at normal sensitivity. Public settings default is opt-in; enable it in the owner's configured installation after deployment. No detections exports the full clip with Activity guidance; scan failures retain normal retries. Keep original recordings and social confirmation boundaries. Other games are unchanged.

Publishing offers a single-range trim of an unpublished finished video in place, avoiding a second game crop or separately named export. Re-encode locally for precise cuts, verify duration, then atomic replace with a unique adjacent .before-trim.bak. Preserve captions and destination choices; refuse replacement when upload/publication status or pending recovery exists. Backups stay local and out of the MP4 library. Existing projects detect a changed source; users can restore the backup or start a new session. This is not lossless arbitrary-frame stream copying or editing an already published platform post.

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
