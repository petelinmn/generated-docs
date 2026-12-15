#!/usr/bin/env bash
# Example: working tree, index and repository — one file in two states at once.
#
# Module: git/01-basics (basics)
# Run:    bash examples/02-three-areas.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo 'hello' > readme.md && git add readme.md && git commit -qm "Add readme"

echo 'world' >> readme.md
git add readme.md                      # the index takes the content as of this moment
echo 'again' >> readme.md              # ...so this line is not in the index
run 'git status --short'               # MM: staged and unstaged changes
run 'git diff --staged'                # index vs the last commit
run 'git diff'                         # working tree vs index
run 'git commit -m "Extend readme"'    # records "world", not "again"
run 'git log --oneline'
run 'git restore readme.md'            # drops the uncommitted "again"
run 'git status --short'
