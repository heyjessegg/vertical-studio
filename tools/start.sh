#!/bin/sh
set -eu
[ "$(git symbolic-ref -q --short HEAD || :)" = main ] || { echo 'Switch to main first.'; exit 1; }
[ -z "$(git status --porcelain)" ] || { echo 'Local changes present. Preserve them before pulling.'; exit 1; }
git pull --ff-only origin main
git status -sb
