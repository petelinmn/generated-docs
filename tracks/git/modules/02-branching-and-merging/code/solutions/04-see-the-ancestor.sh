#!/usr/bin/env bash
# Solution: exercise 4 — make the conflict show the original value.
#
# Module: git/02-branching-and-merging (exercises)
# Run:    bash solutions/04-see-the-ancestor.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
printf 'title\ncolor = blue\nend\n' > app.cfg && git add . && git commit -qm "Initial"
git switch -qc green && sed -i 's/blue/green/' app.cfg && git commit -qam "Use green"
git switch -q main && sed -i 's/blue/red/' app.cfg && git commit -qam "Use red"
git config merge.conflictStyle zdiff3
git merge green >/dev/null 2>&1 || true
cat app.cfg
grep -q '^|||||||' app.cfg && grep -q 'color = blue' app.cfg && echo "OK: the base value is visible"
