#!/usr/bin/env bash
# Solution: exercise 3 — stop tracking a file without deleting it from disk.
#
# Module: git/01-basics (exercises)
# Run:    bash solutions/03-stop-tracking.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo secret > conf.env && git add . && git commit -qm "Add config"
echo conf.env > .gitignore
must 'git rm --cached conf.env'
check "$(git status --short | grep conf.env)" "D  conf.env" "the deletion is staged"
test -f conf.env && echo "OK: the file is still on disk"
