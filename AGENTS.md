# Working on Vertical Studio

Read [README.md](README.md) for the product contract and [desktop/HANDOFF.md](desktop/HANDOFF.md) for execution paths, state, tests and risks.

- The repository root also serves GitHub Pages. Preserve index.html, the linked assets, terms, privacy and the TikTok verification filename and contents. Do not move the site as part of an unrelated desktop change.
- Change desktop/src and desktop/assets, then run desktop/build.ps1 and desktop/test.ps1 from a Windows desktop session. Keep generated output in ignored directories. The compiler is the Windows .NET Framework compiler.
- Keep Auto Export local. Do not connect it to the social transfer methods. Preserve per-clip review, account checks, explicit publication and duplicate protection.
- Use synthetic fixtures and mocked HTTP for development. Sending a real file to any provider is a real upload even without publication. Confirm scope with the owner before live actions.
- Keep local account data, cookies, OAuth files, application secrets, browser state, recordings and logs out of version control. Never log authorization headers. Do not infer approval to access accounts from credentials present on disk.
- Run the build and tests in a development checkout. Normal launch now starts the internal Auto Export worker and may use existing Windows account state. Use isolated lifecycle fixtures; avoid a second watcher against real clips or changing startup settings during tests.
- Before delivery, inspect the staged diff, document user-visible changes and report the tests actually run. Separate simulated outcomes from live results.
- For completed app updates, check `git config --local --get verticalstudio.deploypath`. When configured by the owner, run `desktop/deploy.ps1` to build, test and update that local installation. Preserve its presets, videos and account state. The destination is machine-specific and must stay out of commits. Exit the unified app from its tray menu and let its current automatic export finish before replacement. The main window X only hides it to the tray. Deployment can request graceful shutdown; never force past unsaved edits or active publication. Legacy standalone processes must quit for the one-time migration. Known old program files and shortcuts are migrated with local backups.

## Continuity on every device

1. Read PROJECT_MEMORY.md, CHANGELOG.md and SYNC.md at the start. Inspect git status, current branch and origin. When the owner has enabled continued public sync, use git studio-start on clean main before changes. For a fresh authorized clone follow SYNC.md to enable the included hooks. Preserve unsaved changes and existing hooks.
2. Keep this checkout authoritative. Make app changes here first and update the related guides as part of the same task. Record durable decisions, rejected alternatives and outstanding risks in PROJECT_MEMORY.md when they change. Update desktop/HANDOFF.md for architecture and runtime changes. For a correction to this record, prefer dated context over silently erasing the reason for a decision.
3. Run the relevant checks. For desktop changes run the Windows build and offline tests when available. Record actual results and any gaps in the handoff or changelog. Never treat a simulated API as a live post.
4. For completed owner-authorized updates, inspect the full outgoing diff for secrets and unrelated work, stage exact paths, run git diff --cached --check and git studio-save with an accurate public summary. The hooks record the file list and push the main branch. Verify GitHub's revision independently. If hooks are unavailable, use the manual path in SYNC.md. Do not use automatic sync in forks or publish other contributors' unrelated changes.
5. Report the commit link and checks. If blocked, state what remains local. Never force-push, upload chat history, or include machine-specific state in a commit.
