# Vertical Studio portable Windows preview

This is an early, unsigned preview. Local editing and export are the starting point;
social API publishing still needs separate developer-account setup. Clean-PC and
high-DPI acceptance are not yet complete. Download only from the official
[GitHub releases](https://github.com/heyjessegg/vertical-studio/releases).

Preview 3 replaces the old Rocket League built-in with **Rocket League w/ Boost**, including the lower-right boost-meter crop in default previews and exports. Older saved projects and custom presets retain their layouts. It also includes the simpler Home screen, visual preset library, unified editor, timeline zoom and frame stepping, edited/source playback choice, and export progress, cancellation and completion actions. See Instructions/Quick Start.txt for controls.

Extract the whole ZIP into a writable folder, then open VerticalStudio.exe. Do not run it inside the ZIP or Program Files. Windows 10/11 x64 with .NET Framework 4.8 is required.

Welcome / setup helps choose recordings and saved-video folders and the games that pause Auto Export. Existing clips are not automatically exported on first launch; new recordings are watched. Startup is optional in Settings. Closing the main window hides it to the tray; use Exit Vertical Studio to quit.

Video tools are required for editing. Existing local or Medal tools still work. Without them, choose Download video tools in Welcome / setup. This downloads FFmpeg 9.1 essentials directly from Gyan's GitHub release and checks a pinned SHA-256 before installation. The full upstream package, including its license and documentation, stays in Tools. An interrupted or failed download installs nothing. Internet and roughly 500 MB of temporary free space are needed. Editing has no recurring service fee.

The app ZIP does not redistribute FFmpeg or Medal binaries. FFmpeg's upstream licensing applies to the separately downloaded tools; see https://ffmpeg.org/legal.html and the downloaded LICENSE/README. If a future release bundles these tools, review the exact build's GPL/LGPL obligations and corresponding source before shipping it. WebView2 SDK notices are included beside the application.

Clips > Open demo uses an original moving test pattern. The portable preview's demo is silent; use your own clip to check sound. It is a practice clip, not gameplay and not a kill-banner detector demonstration. It contains no personal footage. If it is missing, the app can generate a demo locally after video tools are ready.

Publishing is optional. TikTok Studio requires Microsoft's WebView2 Runtime; Welcome / setup checks for it and links to Microsoft's distribution guidance. Editing and local exports do not need WebView2. Social platforms still require accounts and their platform-specific app/OAuth configuration. No credentials or developer accounts are bundled, and TikTok still requires its final Post click.

Presets, projects and saved highlight reviews stay beside the app; export locations are configurable. Account and browser state are stored separately for the Windows user under LocalAppData, protected where applicable. None is bundled. Back up local editing state and source recordings before moving the app. Updates must replace program files only, after exiting through the tray. For a preview, extract each download into a new folder; do not overwrite your media or personal state.

Official binaries are free to use for personal or commercial video creation under LICENSE.txt; code rights remain reserved. WebView2 licences/notices are included. This is not an open-source release.

To check your download in PowerShell, use `Get-FileHash .\Vertical-Studio-Windows-x64.zip -Algorithm SHA256` and compare it with the accompanying `.sha256` file from the same GitHub release. A matching checksum does not replace a publisher signature. Windows may warn about the unsigned app; do not disable antivirus or add exclusions. If Windows blocks it, report the warning and stop rather than bypassing protection.

For feedback, include the revision from Build manifest.json, your Windows version, display scale and steps to reproduce. Remove personal information from screenshots; never attach accounts, browser profiles, tokens or raw activity logs.

Maintainers: package.ps1 creates an allowlisted ZIP in desktop/.cache after build and offline tests. -SkipChecks is only for a build already tested in the same task. Package.ps1 in tests verifies every manifest hash and the exact inventory. See Release checks.md in the repository for the remaining clean-PC, display, signing and social-onboarding checks.
