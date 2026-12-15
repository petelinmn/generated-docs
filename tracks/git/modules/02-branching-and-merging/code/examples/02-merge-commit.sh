#!/usr/bin/env bash
# Example: both branches moved on, so the merge makes a commit with two parents.
#
# Module: git/02-branching-and-merging (advanced)
# Run:    bash examples/02-merge-commit.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo base > app.cfg && git add . && git commit -qm "Initial"
git switch -qc search && echo search > search.txt && git add . && git commit -qm "Add search"
git switch -q main && echo docs > docs.txt && git add . && git commit -qm "Add docs"

run 'git merge --no-edit search'
run 'git log --oneline --graph'
run 'git cat-file -p HEAD | head -4'   # two parent lines
git switch -qc late && echo l > l.txt && git add . && git commit -qm "Late"
git switch -q main && echo m > m.txt && git add . && git commit -qm "More"
run 'git merge --ff-only late'         # refuses: not a fast-forward
