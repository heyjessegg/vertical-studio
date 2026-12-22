#!/bin/sh
set -eu
[ "$#" = 1 ] && [ -n "$1" ] || { echo 'Use git studio-save "What changed and why" after staging reviewed files.' >&2; exit 1; }
[ "$(git symbolic-ref -q --short HEAD || :)" = main ] || { echo 'Finish on main or use the normal branch review process.' >&2; exit 1; }
git diff --cached --quiet && { echo 'Stage the reviewed files first.' >&2; exit 1; }
export STUDIO_SUMMARY="$1"
git commit -m "$1"
[ "$(git rev-parse HEAD)" = "$(git rev-parse origin/main)" ] || { echo 'Not synced. Run git studio-sync after resolving connectivity or divergence.' >&2; exit 1; }
