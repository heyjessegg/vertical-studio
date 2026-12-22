#!/bin/sh
set -eu
[ "$(git symbolic-ref -q --short HEAD || :)" = main ] || { echo 'Only main is published automatically.'; exit 1; }
[ "$(git remote get-url --push --all origin)" = 'https://github.com/heyjessegg/vertical-studio.git' ] || { echo 'Unexpected push destination. Stopped.' >&2; exit 1; }
# Never publish a detached state, a rebase step or an unresolved operation.
for marker in rebase-merge rebase-apply sequencer MERGE_HEAD CHERRY_PICK_HEAD REVERT_HEAD; do
  [ ! -e "$(git rev-parse --git-path "$marker")" ] || { echo 'Finish the current Git operation before publishing.' >&2; exit 1; }
done
git push origin refs/heads/main:refs/heads/main
local_id=$(git rev-parse refs/heads/main)
remote_id=$(git ls-remote --exit-code origin refs/heads/main | cut -f1)
[ "$local_id" = "$remote_id" ] || { echo 'Remote commit could not be verified.' >&2; exit 1; }
echo "Vertical Studio synced and verified: $local_id"
