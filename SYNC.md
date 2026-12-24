# Continue Vertical Studio on another account or device

The official [GitHub repository](https://github.com/heyjessegg/vertical-studio) is the durable record. Use the main branch for current decisions and code. A Git commit is the sync point. No background watcher publishes drafts, credentials or everyday video exports.

## Start a new AI project

Paste the following into project instructions. For a chat-only project, give it the repository URL and attach the current project brief if it cannot read GitHub. For Codex, open a writable clone at its root. ChatGPT account access and GitHub write access are separate.

> We are continuing Vertical Studio, a Windows app for turning Medal recordings into vertical gaming videos. Use https://github.com/heyjessegg/vertical-studio as the source of truth. Start by reading AGENTS.md, PROJECT_MEMORY.md, the latest CHANGELOG.md entries, README.md and desktop/HANDOFF.md. Refresh from main before editing. Preserve local exports, explicit social publishing and privacy. For completed changes, keep the documentation and decision record current, test the changes, review the diff, commit and sync code and docs together to the official public GitHub repository. Report the verified commit and any limitations. Do not publish private files or chat transcripts. Never upload a clip or post to social media as part of development without my separate instruction.

A downloaded brief is a snapshot. On each return, refresh from the repository. For a private note that should carry forward, keep it in the new private project rather than a public Markdown file.

## One-time setup per writable clone

Use Git for Windows, or Git with a POSIX shell for documentation work. Confirm the GitHub identity has write access. A change of ChatGPT login alone does not change the GitHub owner. If switching GitHub identities, arrange repository access before switching. Set your own Git author name and a GitHub-provided no-reply email if needed.

```powershell
git clone https://github.com/heyjessegg/vertical-studio.git
cd vertical-studio
git -c 'alias.studio-setup=!sh tools/setup.sh' studio-setup
git studio-start
```

For an existing clone, skip cloning and open its root. Inspect the scripts first. Enabling sync installs local aliases and sets the local hooks path to the tracked .githooks folder. It only accepts the official HTTPS remote and stops for an existing hooks configuration. Do not replace someone else's hooks or redirect a fork to publish to this repository.

Git does not activate hooks on a new clone automatically. No installation or signed-in GitHub session on one PC authorizes another PC. A read-only chat session can review files but cannot save to the repository. An automated checkout that cannot activate hooks should use the manual path below.

## Daily workflow

1. Run `git studio-start` before editing. This pulls only when a fast-forward is possible and refuses to overwrite local work. Check whether local commits already exist.
2. Edit tracked sources and documentation together. Capture the user-visible behavior, reasons for decisions, test outcomes and any limitations. Never edit just the installed copy. Follow [AGENTS.md](AGENTS.md).
3. Stage specific reviewed files. For example, a publisher change might use the commands below. Replace the example summary with a truthful public description.

```powershell
git add -- desktop/src/Publish.cs desktop/docs/Publishing.txt PROJECT_MEMORY.md
git diff --cached --check
git diff --cached
git studio-save "Explain the change and the reason"
```

On main, a pre-commit check rejects several common secret and generated-file patterns. It also appends a date, summary and staged file list to CHANGELOG.md for project changes. When an author already staged a manual changelog entry, it keeps that entry. Ordinary staged commits also trigger the hooks but receive a generic journal title. Use the save command for a meaningful entry. Avoid partial path commits and bypassing hooks. Documentation about behavior still needs the developer or AI to explain the change.

After commit, the post-commit hook attempts a normal push to main and checks the remote revision. Look for **Vertical Studio synced and verified**. Git can create a local commit even if the push fails. Other branches stay local until explicitly shared. Publishing code does not update installed applications, move account tokens, or send game clips.

## Recovery and manual path

- **Offline or not signed in.** Preserve the local commit. Restore GitHub access, review outgoing commits and run `git studio-sync`. No timed retries run.
- **Another device was first.** Fetch and inspect both histories. Reconcile on a local branch, keep both decisions in the log, rerun tests, and sync the reconciled main. Never force-push to hide a conflict.
- **Hooks unavailable.** Update the docs and CHANGELOG manually, review all outgoing changes, commit, push normally and verify the remote. Web edits and GitHub merges do not run local hooks.
- **No Windows test environment.** Document what was checked and what still needs Windows. Never fabricate a test pass.
- **Pause automatic pushes.** Run `git config --local verticalstudio.autopush false` and use normal commits. Re-enable with `git config --local verticalstudio.autopush true` after reviewing outgoing history. To remove these hooks entirely, unset the local core.hooksPath only if it still points to .githooks.
- **Verify independently.** Compare `git rev-parse HEAD` with `git ls-remote origin refs/heads/main`. The two commit IDs must match for a freshly synced main.

Only reviewed public material belongs here. The scanner is a backstop and can miss secrets. Before every push, inspect staged content and any outgoing local commits.

## Local app updates

The owner can designate an existing installation for every completed app update. Store its absolute path with `git config --local verticalstudio.deploypath` followed by the chosen folder. This setting belongs only to the local checkout and is never committed. Read it at the start of an app update.

Run `desktop/deploy.ps1` to request graceful shutdown of a recognized unified installation. Save edits and finish publishing first. The main window X only hides to the tray. Choose Exit Vertical Studio from the tray to shut down the worker after its current clip. The updater waits up to a minute; it refuses replacement if the app remains busy or a close prompt is unresolved. It never kills the app. The first migration still requires the old standalone executables to close. The command runs the Windows build, complete offline suite and deployment fixtures, then backs up and replaces an allowlist of program files with hash verification. It removes known obsolete executables/dependencies with rollback support, preserving presets, recordings, exports, Folders.json and the watcher ledger. Inspect retained backups if locks prevent rollback.

GitHub sync and local installation are separate steps. Complete both and report their results. Deployment does not launch the app or enable startup. It migrates existing shortcuts targeting this installation's retired watcher/helper in the desktop, Startup and Auto Export folders, with backups, while preserving whether startup was enabled. Restore background operation with `VerticalStudio.exe --background` when authorized by the owner. Older development snapshots may contain unique media or historical files; do not delete them as part of migration.

Custom presets, copied images and per-game assignments in Layouts stay local and are preserved during deployment. Include Layouts when backing up or moving an installation.

Saved editing sessions and automatic recovery in Projects also remain local and are preserved during deployment. Back up Projects together with Layouts/Images and the referenced recordings; project JSON contains private file locations and must not be committed.

Reviews caches contain private source paths and remain local alongside Projects. Preserve Reviews, Demo and managed Tools when moving an installation. Portable packages must be built from the checked-out allowlist with desktop/package.ps1, never from the owner's installed app folder.

The public app now has Home > Check for updates for official portable releases. This user-facing updater is separate from git studio-save and the maintainer deploy script. Every published app update must advance Studio.Updates.Version, use the matching release tag, include the ZIP/checksum, and pass clean-manifest packaging. A GitHub source push alone does not make an app update available. The updater accepts the fixed portable file allowlist; extend and test it deliberately if package contents change.
