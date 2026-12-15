#!/usr/bin/env bash
# Example: a branch, and a merge that only moves the pointer (fast-forward).
#
# Module: git/02-branching-and-merging (basics)
# Run:    bash examples/01-fast-forward.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
printf 'title\ncolor = blue\nend\n' > app.cfg && git add . && git commit -qm "Initial"

run 'git switch -c feature'
echo login > login.txt && git add . && git commit -qm "Add login"
run 'git switch main'
run 'ls'                               # login.txt is not here: the tree follows the branch
run 'git merge feature'                # main had no commits of its own: Fast-forward
run 'git branch -d feature'
