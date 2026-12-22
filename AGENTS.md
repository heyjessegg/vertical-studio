# Working on Vertical Studio

Read [README.md](README.md) for the product contract and [desktop/HANDOFF.md](desktop/HANDOFF.md) for execution paths, state, tests and risks.

- The repository root also serves GitHub Pages. Preserve index.html, the linked assets, terms, privacy and the TikTok verification filename and contents. Do not move the site as part of an unrelated desktop change.
- Change desktop/src and desktop/assets, then run desktop/build.ps1 and desktop/test.ps1 from a Windows desktop session. Keep generated output in ignored directories. The compiler is the Windows .NET Framework compiler.
- Keep Auto Export local. Do not connect it to the social transfer methods. Preserve per-clip review, account checks, explicit publication and duplicate protection.
- Use synthetic fixtures and mocked HTTP for development. Sending a real file to any provider is a real upload even without publication. Confirm scope with the owner before live actions.
- Keep local account data, cookies, OAuth files, application secrets, browser state, recordings and logs out of version control. Never log authorization headers. Do not infer approval to access accounts from credentials present on disk.
- Run the build and tests in a development checkout. Launching normal app windows may use existing Windows account state. Avoid running a second tray watcher or changing startup settings during tests.
- Before delivery, inspect the staged diff, document user-visible changes and report the tests actually run. Separate simulated outcomes from live results.
