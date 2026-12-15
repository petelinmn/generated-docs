#!/usr/bin/env bash
# Example: squash merges leave the branch "unmerged"; commits in detached HEAD are easy to lose.
#
# Module: git/02-branching-and-merging (advanced, expert)
# Run:    bash examples/04-squash-and-detached.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo base > a.txt && git add . && git commit -qm "Initial"
git switch -qc f3 && echo 3 > three.txt && git add . && git commit -qm "Three"
git switch -q main && echo m > m.txt && git add . && git commit -qm "More"

run 'git merge --squash f3 && git status --short'
git commit -qm "Squash three"
run 'git branch -d f3'                 # refused: no commit of f3 is an ancestor of main
run 'git cat-file -p HEAD | grep -c ^parent'   # one parent: an ordinary commit

run 'git switch --detach HEAD~1'
echo exp > exp.txt && git add . && git commit -qm "Experiment"
run 'git switch main'                  # the warning names the commit that was left behind
run 'git reflog -3'
