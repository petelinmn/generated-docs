#!/usr/bin/env bash
# Example: .gitignore does not affect a file that is already tracked.
#
# Module: git/01-basics (advanced, expert)
# Run:    bash examples/05-ignore-tracked.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo '*.log' > .gitignore; echo noise > app.log
git add . && git commit -qm "Start"
echo secret > conf.env && git add conf.env && git commit -qm "Add config"

echo conf.env >> .gitignore; echo changed >> conf.env
run 'git status --short'               # conf.env is still reported: it is tracked
run 'git rm --cached conf.env'         # stop tracking, keep the file on disk
run 'git status --short'
git commit -qam "Stop tracking config"
run 'git show HEAD~1:conf.env'         # the old commit still holds the content
run 'git check-ignore -v app.log'      # which rule hides a file
mkdir empty
run 'git status --short'               # an empty directory is not tracked
