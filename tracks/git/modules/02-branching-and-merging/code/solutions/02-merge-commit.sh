#!/usr/bin/env bash
# Solution: exercise 2 — a commit on each branch and a merge commit with two parents.
#
# Module: git/02-branching-and-merging (exercises)
# Run:    bash solutions/02-merge-commit.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo base > app.cfg && git add . && git commit -qm "Initial"
git switch -qc search && echo s > search.txt && git add . && git commit -qm "Add search"
git switch -q main && echo d > docs.txt && git add . && git commit -qm "Add docs"
git merge -q --no-edit search
must 'git log --oneline --graph'
check "$(git cat-file -p HEAD | grep -c '^parent')" "2" "the merge commit has two parents"
