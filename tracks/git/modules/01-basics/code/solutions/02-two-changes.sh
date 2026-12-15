#!/usr/bin/env bash
# Solution: exercise 2 — the first change goes into the commit, the second stays out.
#
# Module: git/01-basics (exercises)
# Run:    bash solutions/02-two-changes.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo hello > readme.md && git add . && git commit -qm "Add readme"
echo 'world' >> readme.md
git add readme.md
echo 'again' >> readme.md
check "$(git status --short)" "MM readme.md" "status shows staged and unstaged changes"
git commit -qm "Extend readme"
check "$(git show HEAD:readme.md | tr '\n' ' ')" "hello world " "the commit has only the first change"
check "$(git status --short)" " M readme.md" "the second change is still unstaged"
