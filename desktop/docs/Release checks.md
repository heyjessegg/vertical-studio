# Public preview release checks

The first downloadable build is a Windows x64 **preview**, not a claim of
clean-machine certification or ready-to-use social API onboarding.

## Repeatable maintainer checks

1. Start from the official clean checkout with `git studio-start`.
2. Advance `Studio.Updates.Version` for each published app release and use the matching GitHub tag. Keep the updater/package allowlists synchronized. Run `desktop/build.ps1` and `desktop/test.ps1` in a Windows desktop session.
3. Run `desktop/package.ps1 -SkipChecks` only after those checks pass for the
   same runtime sources. Omit the switch to build and test automatically.
   The bundled demo is generated silent synthetic video. Personal recordings
   are never used as packaging inputs.
4. `desktop/tests/Package.ps1 -Archive <zip>` checks the exact file allowlist,
   duplicate/unexpected entries, manifest inventory, lengths and SHA-256.
   Review the contents too: a file list alone cannot establish provenance.
5. Compile `desktop/tests/Portable.cs` with the Framework compiler, then run
   it against a fresh extracted ZIP and the pinned FFmpeg archive. It loads
   the shipped executable without entering Main, isolates account/draft paths,
   installs checksum-verified tools, saves first-run settings, imports the demo
   and exports with software encoding. It never starts a watcher or publishes.
6. Inspect the recorded editor image. Existing offline fixtures cover watcher
   lifecycle, tray close, game gating, recovery and mocked publication.
7. Record actual results below. Commit the reviewed source/docs first, then
   package again from that clean revision. Publish the ZIP and its `.sha256`
   together on a GitHub **prerelease**. Do not upload extracted test state.

## Checks requiring another environment or owner action

| Check | Acceptance requirement |
| --- | --- |
| Clean Windows 11 x64 | Fresh standard user, no Medal, no developer SDK and no saved accounts. Extract, setup, download tools, preview/export demo, save/reopen project, close/reopen tray and uninstall by exiting/removing the test folder. |
| Windows 10 | Separate supported environment and .NET 4.8; not established by a Windows 11 run. |
| Display scaling | Actual Windows 100%, 125%, 150%, 200%; inspect setup, navigation, timeline, preset inspector, dialogs and publishing review. Test moving between different-DPI monitors. Resizing windows is not DPI testing. |
| SmartScreen/signing | Current executable is unsigned. Obtain an owner-controlled signing identity if desired; never disable protection or add blanket exclusions. Signing does not guarantee immediate reputation. |
| Social onboarding | Editing/export needs no accounts. Public OAuth registrations, consent/app review and provider approval remain separate owner-controlled work. Do not bundle owner credentials. |
| Live provider acceptance | Requires explicit owner-authorized test accounts and uploads. Offline mocks do not establish actual login, upload or publication. |

Windows Sandbox is not installed on the current test host. Installing it may
require administrative changes and a restart; no Windows features or display
settings are changed by these checks.

## Recorded preview verification - 2026-12-24

Windows build and complete offline suite passed on the existing Windows 11 Pro
x64 host. The rebuilt ZIP passed the 19-file allowlist/manifest checks and all
four negative package fixtures. The extracted shipped executable passed fresh
setup, verified managed FFmpeg installation/discovery with an empty Medal path,
demo import, three window sizes and a trimmed 1080x1920 software export. The
synthetic editor screenshot was inspected. The fixture initially tried to
validate portrait output with the landscape source checker; that assertion was
corrected to inspect output dimensions/duration and the fresh run passed.

No live provider, personal footage, Windows startup setting or installed app
state was used. These results do not complete the clean-Windows, actual-DPI or
live-social acceptance rows above. Authenticode reports NotSigned. The first
release is therefore a public preview, with these limits stated in its notes.

## Distribution and privacy

The owner chose free use of official binaries with source/code rights reserved;
see the repository LICENSE.txt. Include that licence and the original WebView2
licence/notice. FFmpeg is downloaded separately with its upstream licence.
The archive contains no source recordings, presets, account state or startup
shortcuts. Code snapshots under Instructions are public repository sources.

The checksum detects changed downloads; it is not a digital publisher signature.
Do not collect users' account files, browser profiles or raw logs in bug reports.
Ask for app revision, Windows version, display scale and a redacted description.

## Reference guidance

- [Microsoft: Windows Sandbox installation](https://learn.microsoft.com/en-us/windows/security/application-security/application-isolation/windows-sandbox/windows-sandbox-install/)
- [Microsoft: Framework WinForms DPI support](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms)
- [Microsoft: SmartScreen reputation](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation)
- [GitHub: distributing binaries in releases](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github)
- [Google: YouTube OAuth setup](https://developers.google.com/youtube/data/guides/authentication)
- [TikTok: Content Posting overview](https://developers.tiktok.com/docs/en/content-posting-api-overview)

## Preview 2 verification - 2026-12-24

The updated build and complete offline suite passed. The candidate ZIP passed the exact 19-file manifest/hash checks and rejection tests for unexpected, duplicate, changed and missing files. A fresh extracted executable passed setup, verified managed-tool installation with an empty Medal path, demo import, three window sizes and a trimmed portrait export. Finishing.cs additionally passed against that executable: timeline viewport and frame stepping, edited/source preview, minimum-size help, export cancellation/retry and selection of the completed file in Publishing. Synthetic screenshots were inspected. Package again from the clean release commit and repeat archive/extraction checks before uploading ZIP plus checksum as v0.1.0-preview.2. These remain same-host checks; the outstanding acceptance table above is unchanged.

## Preview 3 verification - 2026-12-24

Build and complete offline suite passed with the Rocket League boost default. The candidate archive passed the exact 19-file inventory/manifest checks and all four negative fixtures. Fresh extracted-executable setup, verified managed tools without Medal, demo import, three window sizes and portrait export passed. Finishing.cs passed timeline/export checks, and VisualRegression.cs verified the boost crop at the expected output coordinates and retained old no-boost project rendering. Synthetic editor image inspected. Final packaging uses a clean reviewed revision followed by repeated archive/extracted checks and upload/download hash verification. No personal footage or real provider transfers; cancelled clean-PC/actual-DPI checks remain outstanding.

## Preview 4 updater checks

Updates.cs uses mocked HTTP and isolated synthetic installations to verify official release selection, checksums, ZIP/manifest validation, cancellation, backups, rollback and preservation. Its helper runs with a fixture-only application mutex, and the restarted payload writes a marker without starting Auto Export. Existing AppHost checks cover busy editor/publication vetoes and finishing a current worker job. Projects.cs verifies continuous trim refresh and the final decoded boundary frame.

Package paths must use forward slashes. PackageGuards now rejects backslash entries as well as unexpected, duplicate, modified and missing files. Validate packages under Windows PowerShell and PowerShell 7 after changes to the archive writer; run Framework app/reflection fixtures on .NET Framework. Keep public preview limitations above until separately verified.

## Preview 5 release checks

In addition to the full offline suite, run GameSelection.cs against the extracted executable to exercise the actual checklist and queue choices. For the final clean ZIP, run UpdateCompatibility.cs with the previous public executable, archive, SHA-256 and an isolated fixture directory. It checks that the existing public updater accepts the new manifest and preserves synthetic presets/projects/videos while replacing program files. Neither test launches the application normally or uses real accounts. After publication, verify public download bytes and confirm the previous updater discovers the new version.

Verification: Windows build and complete offline suite passed. The candidate ZIP passed its 19-file inventory/hash checks and all five negative archive fixtures. A fresh extraction passed managed-tool setup without Medal, synthetic demo import, three window sizes, portrait export, timeline/export workflows, boost/old-project rendering and game-selection checklist/queue tests against the shipped executable. The synthetic Settings screenshot was inspected. Final packaging must use the clean reviewed revision and repeat these checks plus previous-updater installation compatibility before publication. No personal footage or live social provider actions were used; the owner app remains running.

Preview 5 published: https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.5 targets clean source commit 8ecdd8a4eb211aaae1d43b40e3affdb86a4ecd87. The final 8,111,856-byte ZIP repeated all archive and extracted-app checks successfully. SHA-256: 5508c0957e2eea0b5cb7e3a6b39143d58468172137c60751b3c54311381ebb4e. GitHub confirmed matching uploaded asset size and digest; ZIP and checksum are public, and older releases remain available.

The previous public updater verified and installed the final ZIP in synthetic storage, preserving presets/projects/video/demo fixtures and backing up the old program. Live public metadata checks confirmed preview 4 discovers preview 5 and preview 5 reports itself current. The old updater's live download exceeded its five-minute deadline on this connection; independent public downloads also progressed slowly and were stopped before completion. A complete fresh public-download hash check therefore remains outstanding; do not treat uploaded-asset verification or the successful local upgrade fixture as that check. No owner app shutdown, personal-file transfer or live social action occurred. Clean-PC and actual display-scaling acceptance remain outstanding.

Preview 5 public-download retry completed successfully on 2026-12-24. The previous public preview-4 updater queried live GitHub, discovered preview 5, downloaded the full ZIP and checksum, and verified the GitHub digest and package manifest. The 8,111,856-byte download matched SHA-256 5508c0957e2eea0b5cb7e3a6b39143d58468172137c60751b3c54311381ebb4e. A separate direct public download matched the same hash, and the downloaded archive passed all 19-file inventory/length/hash checks. This closes the earlier incomplete public-download check; no release replacement was needed.

Using that downloaded ZIP, the previous updater installed into an isolated synthetic installation, preserved preset/project/recovery/video/demo fixtures and backed up the old executable. The resulting preview-5 executable queried live GitHub and correctly reported up to date. These were actual public downloads plus a synthetic installation, not a GUI-driven upgrade of the owner's installation. Existing offline lifecycle, safe-exit and rollback results remain applicable; runtime code was unchanged, so the full suite was not rerun. The installed app, worker and personal files were untouched. Clean-PC and actual display-scaling checks remain outstanding.

## Portable preview 6 - 2026-12-28

Prepare the public download with guided setup, friendly Auto Export status and the four-step editor/Trim clip shortcut. Advance the runtime version to 0.1.0-preview.6 so existing public updaters discover it. Keep the exact portable allowlist, clean source manifest and checksum; retain previous releases. This packaging refresh leaves the already-updated owner installation and worker running.

Release checks include the full Windows offline suite, archive rejection fixtures, fresh extracted setup/managed tools without Medal, demo export, Home/editor polish, timeline/export workflow, game selection and preview-5 updater verification/installation in synthetic storage. Confirm public asset digests and actual public download/update discovery after publication. Do not treat same-host window-size checks as clean-PC or actual-DPI acceptance.

Windows build and the complete offline suite passed for preview 6, including guided setup, Home/editor controls, updater safety, rendering, project recovery, watcher/game gating and mocked publishing. The candidate archive passed its 19-file inventory/length/hash check. Final release packaging must use this clean reviewed revision and pass the extracted-package and previous-updater checks before publication. No personal footage or real social provider actions were used.

Preview 6 published successfully at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.6 from clean commit 9afe3c993c823510e351224e4b54215a32c36f58. The final ZIP is 8,122,835 bytes; SHA-256 6a9736193fbd9e5735624c4b7366ebe1f71ac534faf62c1ae275444ff18fb99f. Final archive inventory/hashes and all five rejection fixtures passed. The extracted release passed setup/managed tools without Medal, demo software export, three window sizes, timeline/export controls, boost/old-project rendering, game selection and Home/editor polish. Synthetic Home/editor screenshots were inspected.

GitHub confirmed matching uploaded ZIP/checksum digests. The actual preview-5 updater queried public GitHub, discovered preview 6, downloaded and verified the full ZIP/checksum/manifest and matched the tested archive. That public download passed installation into synthetic storage, retaining preset/project/recovery/video/demo fixtures and backing up the old program; the resulting preview-6 executable correctly reported up to date against live GitHub. The release tag was independently verified. These were live public-download checks and an isolated installation, not a change to the owner's running app. No personal media, credentials or live social actions were involved. Older releases remain available; clean-PC and actual-DPI acceptance are still outstanding.

## Portable preview 7 - 2026-12-28

Prepare the public download with export progress/error guidance, the saved-video completion card and shared visual styling. Advance the runtime version to 0.1.0-preview.7 for existing updater discovery. Package only the reviewed public allowlist with a clean source manifest and checksum; retain older releases. This packaging-only refresh leaves the already-functional owner installation and Auto Export running.

Verify the Windows build/offline suite, final archive inventory/rejection fixtures, extracted setup/demo export and current editor/export flows, then preview-6 updater compatibility in synthetic storage. After publication, check the public download and update discovery. Clean-PC, actual-DPI and live-social acceptance remain separate outstanding checks.

Windows build and complete offline suite passed for preview 7. The candidate ZIP passed its 19-file inventory, length and hash checks. Final packaging will use the clean reviewed revision and must pass fresh extraction and previous-public-updater compatibility before publication. All clip fixtures were synthetic and social checks mocked; no personal recordings or live social actions were used.

Preview 7 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.7 from clean source commit 56b73b489dc69a2475e0111037d13506febe6ce9. The final ZIP is 8,129,034 bytes; SHA-256 0f8e7f6eaa382550b75725139fc1ee061cdadf5419dd7bfd0d4ee8d32fce06a6. All 19 archive entries matched the allowlist and manifest; all five rejection fixtures passed. Fresh extracted setup/managed tools without Medal, demo software export, three window sizes, updated export cancellation/error/retry/completion, game selection, Home/editor controls and boost/old-project rendering passed. Synthetic completion/error screenshots were inspected.

GitHub confirmed both uploaded asset digests. The actual public preview-6 updater discovered preview 7, downloaded and verified its full ZIP/checksum/manifest, and produced the same tested hash. The downloaded archive passed installation in synthetic storage, preserving preset/project/recovery/video/demo fixtures and backing up the previous executable. The resulting preview-7 updater queried public GitHub and correctly reported up to date. The release tag independently matched the source revision. The README download now points to preview 7; older releases remain available. No owner installation, startup settings, personal media or live social provider was used. The installed app and worker remain running. Clean-PC and actual display-scaling acceptance remain outstanding.

## Portable preview 8 - 2026-12-28

Prepare the public download with reusable Twitch banner/tag overlays and all preceding export, setup and editor improvements. Runtime version advances to 0.1.0-preview.8 for updater discovery. The public archive contains generic overlay functionality only; personal channel presets remain local. Preserve the clean source manifest, checksum and fixed package allowlist, and retain earlier releases. This packaging refresh leaves the already-updated owner installation and Auto Export running.

Release checks include Windows build/full offline tests, archive inventory/rejection fixtures, extracted setup/demo export and overlay rendering, existing editor/export workflows, and preview-7 updater compatibility in synthetic storage. Verify the public download and update discovery after publication. Clean-PC, actual display-scaling and live-social acceptance remain outstanding.

Compile desktop/tests/PortableOverlays.cs with the Framework compiler and pass the fresh extracted app folder after Portable.cs installs its managed tools. It loads the shipped assembly without Main, saves synthetic channel presets, renders both styles into MP4s and checks decoded pixels and portrait dimensions. Run it in a disposable extracted folder; it creates fixture layouts and OverlayChecks media.

Windows build and complete offline suite passed, including Twitch overlay validation/rendering and all existing export, project, watcher and mocked publishing checks. The candidate ZIP passed its 19-file inventory/length/hash check. Final packaging must use the reviewed clean revision, with fresh extraction and previous-updater compatibility checks before publication. PortableOverlays.cs additionally verifies both styles in encoded MP4 frames from the shipped assembly using only the synthetic demo.

Preview 8 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.8 from clean source commit 8a6725b2a29b220f9e32cf3ca45d56f66b450b71. The final ZIP is 8,131,901 bytes; SHA-256 c2edde464027a8f12fb57d6a3e31cf38005bfe97e62d9bc87a3dc2d8ddd3bdd1. The 19-file inventory/hash checks and all five negative archive fixtures passed. Fresh extracted setup/managed tools without Medal, synthetic demo software export, three window sizes, editor/export workflows, game selection, boost/old-project rendering and both Twitch styles in encoded MP4 frames passed. The decoded compact-overlay frame was visually inspected.

GitHub confirmed both uploaded asset digests. The actual public preview-7 updater discovered preview 8 and downloaded/verified the full ZIP, checksum and manifest, matching the tested archive. That public download passed synthetic installation with preset/project/recovery/video/demo preservation and previous-program backup; the resulting preview-8 updater correctly reported up to date against public GitHub. The release tag independently matched its source revision. README now links to preview 8; earlier releases remain available. No personal channel presets, recordings or account state were bundled. The owner's installed app and Auto Export were left running. Clean-PC and actual display-scaling acceptance remain outstanding.

## Portable preview 9 - 2026-12-29

Prepare the public download with optional automatic Valorant event trimming and Publishing > Trim video for unpublished finished videos. Advance the runtime version to 0.1.0-preview.9 for updater discovery. Keep fixed 5/3-second windows, overlap merging, full-clip fallback, assigned presets, local-only Auto Export and explicit social review. Preserve same-file trim backups and upload-history guards. The public default remains opt-in; existing local settings survive updates.

Run Windows build/full offline checks, allowlisted archive/hash/rejection checks, fresh extracted setup/demo and trimming checks, and compatibility with the previous public preview-8 updater. After publication, verify actual public download bytes and updater discovery. This packaging refresh leaves the owner installation and worker running; no private footage, presets or account state is bundled. Clean-PC, actual-DPI and live-social acceptance remain separate outstanding checks.

Compile desktop/tests/PortableTrims.cs with the Framework compiler and pass the fresh extracted app folder plus a two-second synthetic landscape video with audio after Portable.cs has installed managed tools. The fixture loads the shipped assembly without Main, confirms the opt-in default and 5/3 overlap windows, renders a portrait fixture, trims it in place, and checks original-backup bytes, audio/dimensions, stale-source rejection and cancellation preservation. It creates only TrimChecks fixture files inside the disposable extraction.

Windows build and complete offline suite passed for preview 9, including automatic Valorant trimming, saved-video replacement/backup, existing editor/project/rendering, game gating and mocked publishing checks. The candidate archive passed its 19-file inventory/length/hash checks. Final packaging must use the clean reviewed revision and pass fresh extraction, shipped-executable trimming and previous-updater compatibility before publication. No personal footage or real social uploads were used.

Preview 9 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.9 from clean source commit c1a3a2c0e5385aa5d3ce0dab3ef864a1ee412a04. The final ZIP is 8,138,882 bytes; SHA-256 0f240a80fb948d5adc2b26cf4583e084165d58cd1aa79404c44733feed164115. All 19 archive files matched their inventory, lengths and hashes; all five rejection fixtures passed. The fresh extraction passed verified managed-tool setup without Medal, synthetic demo import/export, three window sizes, existing editor/export workflows, game selection, boost/old-project rendering and both Twitch styles in encoded frames. PortableTrims verified the shipped opt-in default, 5/3 overlap windows, same-file trim with byte-exact backup, portrait/audio preservation, stale-source rejection and cancellation. Synthetic Settings/editor screenshots were inspected.

GitHub confirmed both uploaded asset digests. The actual public preview-8 updater discovered preview 9 and downloaded/verified the full ZIP, checksum and manifest, matching the tested bytes. That public download passed synthetic installation preserving presets/projects/recovery/video/demo fixtures and backing up the old program; the resulting preview-9 updater correctly reported up to date against public GitHub. The release tag independently matched its source revision. README now points to preview 9, and older releases remain available. No private presets, recordings or account state were packaged, and no live social provider uploads were tested. The owner installation was left unchanged with one running app and fresh Watching for new clips status. Clean-PC and actual display-scaling acceptance remain outstanding.

## Portable preview 10 - 2026-12-29

Prepare the public download with Rocket League Goals/Saves/Assists selection boxes and local Windows OCR auto-trimming, plus all previous Valorant and saved-video trimming features. Runtime version advances to 0.1.0-preview.10 for updater discovery. New installs remain opt-in; updates preserve event choices, presets/projects/videos and unrelated settings. Document visible English stat notifications and Windows English OCR requirements, review limitations and full-clip fallback.

Verify build/full offline suite, the fixed archive inventory and rejection fixtures, fresh extracted setup/export/trimming and actual shipped Rocket League scanning, and previous-public preview-9 updater compatibility. Verify public download bytes and discovery after publication. Keep the owner's installed app/worker running. No private footage/state is packaged; clean-PC and actual-DPI acceptance remain outstanding.

For preview 10, pass a third argument to PortableTrims.exe: the seven-second synthetic notification video produced by RocketTrim.cs (blank/GOAL/blank/SAVE/blank/ASSIST/blank). The extracted-app fixture checks the empty default event selection, actual Windows OCR scanning and merging of all three notifications, and goals-only filtering. The full suite separately checks checkbox persistence and the Auto Export render path. Use synthetic fixtures only; do not point tests at personal recordings.

Windows build and complete offline suite passed for preview 10, including actual Windows OCR on synthetic Rocket League notifications, event checkbox persistence, queue/render routing, Valorant trimming, saved-video replacement, game gating and mocked publishing. The candidate ZIP passed the exact 19-file inventory/length/hash check. Final packaging uses the clean reviewed revision, followed by fresh-extraction and previous-public-updater checks before publication. No personal media or live social uploads were used.

Preview 10 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.10 from clean source commit 065a9573b8e2e6f3d37f9f768ab0d1a21bdee175. The ZIP is 8,146,675 bytes; SHA-256 304f83db3c863e38968328a009c120e65a91731e4eecec8d0f6190285aa56c65. Windows build/full offline tests passed. The final extracted package passed all 19 inventory/hash checks, five malformed-package rejection cases, managed-tool setup/demo export, three window sizes, editor/export regressions, game selection, Twitch rendering and saved-video trim/backup preservation. Shipped Rocket League scanning passed actual Windows OCR tests on synthetic goal/save/assist notifications, overlap merging and goals-only filtering; the full suite covered event-checkbox persistence and Auto Export rendering. The synthetic Settings screenshot was inspected.

GitHub verified both uploaded asset digests. The actual previous public preview-9 updater discovered preview 10 and downloaded/verified its ZIP, checksum and manifest. Public bytes matched the tested archive. That download passed a synthetic updater installation preserving presets/projects/recovery/video/demo and backing up the previous program. The resulting preview-10 updater reported up to date against public GitHub; the release tag independently matched the source revision. README now links to preview 10, with earlier releases retained. The owner installation was left unchanged and running. No personal recordings, presets, account state or live social uploads were used. Clean-PC and actual display-scaling acceptance remain outstanding; Rocket detection still requires visible English notifications and Windows English OCR and needs user review.

## Portable preview 11

Prepare the public download with Ready to review, durable local inbox state and clickable event markers, retaining Rocket League event choices and all earlier trimming/editor features. Advance the runtime version to 0.1.0-preview.11 for updater discovery. Package only the public allowlist from a clean reviewed revision; no private review metadata or media. Keep the owner installation and Auto Export running during this release-only refresh.

Verify the Windows build/full offline suite, ZIP inventory/hash/rejection fixtures, extracted setup/export and shipped inbox/event behavior, plus previous-public preview-10 updater compatibility. After publication, verify public bytes and updater discovery/install in synthetic storage. Clean-PC and actual display-scaling acceptance remain outstanding.

For preview 11, compile desktop/tests/PortableInbox.cs and pass the extracted app folder plus the synthetic two-second source used by PortableTrims. Run it after PortableTrims has created TrimChecks/Finished.mp4. It loads the shipped executable without Main, checks an empty initial inbox, records synthetic events, verifies dismiss/restore, renders the inbox UI and seeks via a marker, then checks marker remapping after same-file trimming. UpdateCompatibility now includes Reviews/Inbox in its byte-preservation fixtures. Screenshots and all generated state stay inside the ignored extraction.

Windows build and complete offline suite passed for preview 11, including inbox persistence/seeking/trim remapping, automatic-event metadata, editor/project recovery, rendering, game gating and mocked publishing. The candidate ZIP passed its 19-file inventory/length/hash check. Final packaging will use the clean reviewed revision, followed by extracted-app inbox and previous-public-updater checks. No personal footage or live social uploads were used.

Preview 11 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.11 from clean source commit 18b5657e97c3ea65221c58cc7f31ce7902e415d6. The ZIP is 8,161,767 bytes; SHA-256 1d1e3f5dd0159eb65a3a4393b07f8b890366023abfbc6b4a16ade3c2123a2fae. Windows build/full offline suite passed. Final extraction passed the 19-file inventory/hash checks, five malformed-package guards, managed-tool setup/demo export, three window sizes, editor/export regressions, game selection, Twitch rendering, Rocket OCR and saved-video trimming. PortableInbox checked empty packaged state, persisted synthetic reviews, dismiss/restore without deletion, visible clickable markers and same-file trim remapping in the shipped executable. Its synthetic screenshot was inspected.

GitHub verified both asset digests. The actual public preview-10 updater discovered preview 11, downloaded/verified its ZIP/checksum/manifest and produced the tested bytes. A synthetic installation from that public download preserved presets/projects/recovery/review-inbox/video/demo files and backed up the previous executable. The resulting preview-11 updater reported up to date against public GitHub. The tag independently matched the clean source revision. README now points to preview 11; earlier releases remain available. No private reviews, recordings, presets, credentials or account state were bundled, and no live social upload occurred. The owner installation and Auto Export remained running and unchanged. Clean-PC and actual display-scaling acceptance remain outstanding.

## Portable preview 12

Prepare the public download with clearer Publishing/account checks, YouTube reconnect recovery, responsive publishing layout and improved Ready to review navigation, while retaining same-file exported-video trimming with backups. Advance the updater version to 0.1.0-preview.12. Build the allowlisted package from a clean reviewed revision; exclude private presets, review records, videos and account state. This release-only refresh leaves the owner installation and worker running.

Verify the Windows build/full offline suite, ZIP inventory and malformed-package guards, extracted setup/export, shipped review/trim behavior and compatibility with the previous public preview-11 updater. After release, verify public download bytes, updater discovery and a synthetic upgrade preserving user data. Clean-PC, actual display scaling and live-social acceptance remain separate outstanding checks.

For preview 12, compile PortablePublishing.cs with /r:System.Net.Http.dll and pass the extracted application folder after Portable.cs has installed the verified managed tools. It loads the shipped executable without Main, redirects all account/draft storage to synthetic folders, replaces HTTP with a strict mock, and checks connection/reconnect states, no-upload requests, Review/Trim video actions and responsive layout at three widths. Existing PortableTrims verifies same-file trimming, original backups and stale/cancel guards.

Preview-12 Windows build and complete offline suite passed. The candidate ZIP passed its exact 19-file inventory, lengths and hashes. The new standalone publishing fixture passed strict mocked connection/reconnect checks and responsive layout against an isolated build copy; its synthetic storage uses short directory names to stay within Framework path limits. Final clean-revision extraction, previous-updater compatibility and public-download verification follow before release completion. No owner app/account/media was used.

Preview 12 published at https://github.com/heyjessegg/vertical-studio/releases/tag/v0.1.0-preview.12 from clean source commit 7db342441cf0435ec4f122929ef81a03c104e2c4. ZIP size: 8,168,860 bytes; SHA-256 6eb717ef46e4faa4fbb03b7670452b09e5a7665b41f3ec6158747192deedda92. Windows build/full offline suite passed. Final clean extraction passed the 19-file inventory/hash checks, five malformed-package guards, managed-tool setup without Medal, demo software export, editor/export recovery, game selection, Twitch rendering, actual synthetic Rocket OCR, same-file video trimming with exact original backup and stale/cancel guards, and inbox marker/remapping checks. PortablePublishing verified the actual shipped publisher with mocked connection/reconnect checks, no upload requests, Review/Trim video actions and three window widths. Synthetic publishing and inbox screenshots were inspected.

GitHub verified both uploaded asset digests. The actual public preview-11 updater discovered preview 12 and downloaded/verified its ZIP, checksum and manifest. Public bytes matched the tested archive. A synthetic update from that download preserved presets/projects/recovery/reviews/video/demo files and backed up the previous executable; the resulting preview-12 updater reported up to date against public GitHub. The release tag independently matched the clean source revision. README now links to preview 12, with earlier downloads retained. No private media, presets, credentials or account state were packaged, and no live social upload occurred. The owner installation was left unchanged during this packaging refresh. Clean-PC and actual display-scaling acceptance remain outstanding.
