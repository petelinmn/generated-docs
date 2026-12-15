#!/usr/bin/env bash
# Solution: exercise 3 — resolve a conflict with a third value.
#
# Module: git/02-branching-and-merging (exercises)
# Run:    bash solutions/03-resolve-conflict.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
printf 'title\ncolor = blue\nend\n' > app.cfg && git add . && git commit -qm "Initial"
git switch -qc green && sed -i 's/blue/green/' app.cfg && git commit -qam "Use green"
git switch -q main && sed -i 's/blue/red/' app.cfg && git commit -qam "Use red"
git merge green >/dev/null 2>&1 || true
check "$(git status --short)" "UU app.cfg" "the merge stopped on a conflict"
printf 'title\ncolor = teal\nend\n' > app.cfg
git add app.cfg
git commit -q --no-edit
check "$(grep color app.cfg)" "color = teal" "the resolved value is committed"
check "$(git cat-file -p HEAD | grep -c '^parent')" "2" "it is a merge commit"
