#!/usr/bin/env bash
# Example: a merge conflict — the markers, the three versions in the index, and zdiff3.
#
# Module: git/02-branching-and-merging (advanced, expert)
# Run:    bash examples/03-conflict.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
printf 'title\ncolor = blue\nend\n' > app.cfg && git add . && git commit -qm "Initial"
git switch -qc green && sed -i 's/blue/green/' app.cfg && git commit -qam "Use green"
git switch -q main && sed -i 's/blue/red/' app.cfg && git commit -qam "Use red"

run 'git merge green'
run 'git status --short'
run 'cat app.cfg'
run 'git ls-files -u'                  # stage 1 = base, 2 = ours, 3 = theirs
run 'git merge --abort'
run 'git -c merge.conflictStyle=zdiff3 merge green >/dev/null; cat app.cfg'   # shows the base too
run 'printf "title\ncolor = teal\nend\n" > app.cfg && git add app.cfg && git commit --no-edit'
