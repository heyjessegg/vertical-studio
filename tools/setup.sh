#!/bin/sh
set -eu
cd "$(git rev-parse --show-toplevel)"
[ "$(git remote get-url --push --all origin)" = 'https://github.com/heyjessegg/vertical-studio.git' ] || { echo 'Use the official HTTPS clone.' >&2; exit 1; }
hooks=$(git config --get core.hooksPath || :)
case "$hooks" in
  .githooks) ;;
  '') for hook in pre-commit post-commit; do
        [ ! -f "$(git rev-parse --git-path "hooks/$hook")" ] || { echo "Existing $hook found. Review it before enabling sync."; exit 1; }
      done ;;
  *) echo 'Existing hooks configuration detected. Review before enabling.'; exit 1 ;;
esac
git config --local alias.studio-start '!sh tools/start.sh'
git config --local alias.studio-save '!sh tools/save.sh'
git config --local alias.studio-sync '!sh tools/publish.sh'
git config --local core.hooksPath .githooks
git config --local verticalstudio.autopush true
echo 'Enabled for this checkout. Reviewed commits on main will be pushed to the public GitHub repo.'
