#!/bin/sh
set -eu
if ! git diff --quiet -- CHANGELOG.md; then
  echo 'Unstaged edits in CHANGELOG.md. Preserve or stage them before saving.' >&2
  exit 1
fi
# Skip if a deliberate entry is already staged (also keeps retries idempotent).
git diff --cached --quiet -- CHANGELOG.md || exit 0
[ -f CHANGELOG.md ] && [ ! -L CHANGELOG.md ] || exit 1
title=$(printf '%s' "${STUDIO_SUMMARY:-}" | head -n 1 | tr -d '\r')
[ -n "$title" ] || title='Project update'
{
  printf '\n## %s UTC — %s\n\n' "$(date -u '+%Y-%m-%d %H:%M')" "$title"
  git diff --cached --name-status --no-renames | awk -F '\t' '{printf "- %s `%s`\n",$1,$2}'
} >> CHANGELOG.md
git add -- CHANGELOG.md
sh tools/check-public.sh
