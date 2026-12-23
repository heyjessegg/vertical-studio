# Vertical Studio portable Windows build

Extract the whole ZIP into a writable folder, then open VerticalStudio.exe. Do not run it inside the ZIP or Program Files. Windows 10/11 x64 with .NET Framework 4.8 is required.

Welcome / setup helps choose recordings and saved-video folders and the games that pause Auto Export. Existing clips are not automatically exported on first launch; new recordings are watched. Startup is optional in Settings. Closing the main window hides it to the tray; use Exit Vertical Studio to quit.

Video tools are required for editing. Existing local or Medal tools still work. Without them, choose Download video tools in Welcome / setup. This downloads FFmpeg 9.1 essentials directly from Gyan's GitHub release and checks a pinned SHA-256 before installation. The full upstream package, including its license and documentation, stays in Tools. An interrupted or failed download installs nothing. Internet and roughly 500 MB of temporary free space are needed. Editing has no recurring service fee.

The app ZIP does not redistribute FFmpeg or Medal binaries. FFmpeg's upstream licensing applies to the separately downloaded tools; see https://ffmpeg.org/legal.html and the downloaded LICENSE/README. If a future release bundles these tools, review the exact build's GPL/LGPL obligations and corresponding source before shipping it. WebView2 SDK notices are included beside the application.

Clips > Open demo uses an original moving test pattern with a tone. It is a practice clip, not gameplay and not a kill-banner detector demonstration. It contains no personal footage. If it is missing, the app can generate it locally after video tools are ready.

Publishing is optional. TikTok Studio requires Microsoft's WebView2 Runtime; Welcome / setup checks for it and links to Microsoft's distribution guidance. Editing and local exports do not need WebView2. Social platforms still require accounts and their platform-specific app/OAuth configuration. No credentials or developer accounts are bundled, and TikTok still requires its final Post click.

Local presets, projects, saved highlight reviews, exports and account state belong to the installation folder. Back them up with source recordings before moving the app. Updates must replace program files only, after exiting through the tray.

Maintainers: package.ps1 creates an allowlisted ZIP in desktop/.cache after build and offline tests. -SkipChecks is only for a build already tested in the same task. Review the archive inventory before publishing. Signing, an application distribution license, platform OAuth onboarding and clean-machine testing remain release decisions; this package is not a claim that those have been completed.
