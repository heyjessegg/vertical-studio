# Vertical Studio portable Windows preview

This is an early, unsigned preview. Local editing and export are the starting point;
social API publishing still needs separate developer-account setup. Clean-PC and
high-DPI acceptance are not yet complete. Download only from the official
[GitHub releases](https://github.com/heyjessegg/vertical-studio/releases).

Preview 7 adds clearer export stages and elapsed time, actionable errors with retry/folder/details controls, a saved-video completion card with thumbnail and sharing actions, and consistent button/Settings/Activity styling. It also includes guided three-step setup, a readiness check, clearer Auto Export status with Pause/Resume controls on Home, and an editing path with a Trim clip shortcut. Advanced layout controls remain available. Settings > Auto Export games lets you choose Valorant, Rocket League and assigned custom games, or uncheck all to stop automatic exports. Existing installations retain their previous behavior until the checklist is saved. Clips discovered while unchecked are ignored without later backfill.

It includes verified in-app updates, live trim-boundary previews, Rocket League w/ Boost, the unified editor, visual presets, saved projects/recovery, timeline zoom and frame stepping, and export progress/cancellation. Older saved projects and custom presets retain their layouts. See Instructions/Quick Start.txt for controls.

Extract the whole ZIP into a writable folder, then open VerticalStudio.exe. Do not run it inside the ZIP or Program Files. Windows 10/11 x64 with .NET Framework 4.8 is required.

Welcome / setup walks through recordings and saved-video folders, games eligible for Auto Export, and video-tool readiness. Save and open Studio commits your choices; Cancel leaves saved choices unchanged. FPS protection stays separate in Settings. Existing clips are not automatically exported on first launch; new recordings are watched. Startup is optional in Settings. Closing the main window hides it to the tray; use Exit Vertical Studio to quit.

Video tools are required for editing. Existing local or Medal tools still work. Without them, choose Download video tools in Welcome / setup. This downloads FFmpeg 9.1 essentials directly from Gyan's GitHub release and checks a pinned SHA-256 before installation. The full upstream package, including its license and documentation, stays in Tools. An interrupted or failed download installs nothing. Internet and roughly 500 MB of temporary free space are needed. Editing has no recurring service fee.

The app ZIP does not redistribute FFmpeg or Medal binaries. FFmpeg's upstream licensing applies to the separately downloaded tools; see https://ffmpeg.org/legal.html and the downloaded LICENSE/README. If a future release bundles these tools, review the exact build's GPL/LGPL obligations and corresponding source before shipping it. WebView2 SDK notices are included beside the application.

Clips > Open demo uses an original moving test pattern. The portable preview's demo is silent; use your own clip to check sound. It is a practice clip, not gameplay and not a kill-banner detector demonstration. It contains no personal footage. If it is missing, the app can generate a demo locally after video tools are ready.

Publishing is optional. TikTok Studio requires Microsoft's WebView2 Runtime; Welcome / setup checks for it and links to Microsoft's distribution guidance. Editing and local exports do not need WebView2. Social platforms still require accounts and their platform-specific app/OAuth configuration. No credentials or developer accounts are bundled, and TikTok still requires its final Post click.

Presets, projects and saved highlight reviews stay beside the app; export locations are configurable. Account and browser state are stored separately for the Windows user under LocalAppData, protected where applicable. None is bundled. Back up local editing state and source recordings before moving the app. From preview 4 onward, use Home > Check for updates, then Download and restart. It checks official releases (including previews), validates the ZIP checksum and manifest, backs up the program files in Update Backups, and replaces only bundled program/documentation files. Existing demo footage is preserved too. Personal folders are never copied from the download or deleted. Finish any editing or publication that prevents a safe exit; Auto Export completes its active job before restart. A failed replacement attempts to restore the previous program files and reports the backup location. Downloads require a writable installation folder and free space for the ZIP, staging and backups; the app does not request administrator access.

Earlier previews do not have the update button. For that first upgrade, exit the old app and extract the new preview into a new folder; retain the old folder and move your local editing state only when ready. Keep source videos and configured export folders in their existing locations. Never delete your old installation before checking your state. The downloaded build remains unsigned; checksums establish download integrity, not publisher signing. Temporary update staging can remain in Windows Temp; Update Backups remain beside the app for recovery.

Official binaries are free to use for personal or commercial video creation under LICENSE.txt; code rights remain reserved. WebView2 licences/notices are included. This is not an open-source release.

To check your download in PowerShell, use `Get-FileHash .\Vertical-Studio-Windows-x64.zip -Algorithm SHA256` and compare it with the accompanying `.sha256` file from the same GitHub release. A matching checksum does not replace a publisher signature. Windows may warn about the unsigned app; do not disable antivirus or add exclusions. If Windows blocks it, report the warning and stop rather than bypassing protection.

For feedback, include the revision from Build manifest.json, your Windows version, display scale and steps to reproduce. Remove personal information from screenshots; never attach accounts, browser profiles, tokens or raw activity logs.

Maintainers: package.ps1 creates an allowlisted ZIP in desktop/.cache after build and offline tests. -SkipChecks is only for a build already tested in the same task. Package.ps1 in tests verifies every manifest hash and the exact inventory. See Release checks.md in the repository for the remaining clean-PC, display, signing and social-onboarding checks.
