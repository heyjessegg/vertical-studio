#!/bin/sh
# Check the index only. Do not print matches, which could be credentials.
set -eu
if git diff --cached --name-only --diff-filter=ACMRT | grep -Eiq '(^|/)(\.env([^/]*$)|secrets?([./]|$)|credentials?([./]|$)|client_secret|Posts/|Exports/|StudioBrowser/|Auto Export/|\.cache/|out/)|\.(mp4|mov|webm|mkv|dat|p12|pem|key|pfx|exe|dll|log|lnk|zip|bak|json)$'; then
  echo 'Stopped: private data or generated files may be staged. Inspect git diff --cached --stat.' >&2
  exit 1
fi
# Inspect added lines only, without giving the scanner its own literal patterns.
if git diff --cached --no-ext-diff --no-textconv -U0 | grep -E '^\+[^+]' | grep -Eiq '([A-Z]:[\\/]Users[\\/][^%<]|gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|GOCSPX-[A-Za-z0-9_-]{15,}|AIza[A-Za-z0-9_-]{30,}|-----BEGIN [A-Z ]*PRIVATE KEY-----|Bearer [A-Za-z0-9_.-]{20,}|access_token=[A-Za-z0-9_.-]{15,})'; then
  echo 'Stopped: possible secret or personal path in staged text. Inspect locally.' >&2
  exit 1
fi
