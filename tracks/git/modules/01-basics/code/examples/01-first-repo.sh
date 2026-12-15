#!/usr/bin/env bash
# Example: the first repository — init, add, commit, and what .gitignore hides.
#
# Module: git/01-basics (basics)
# Run:    bash examples/01-first-repo.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
run 'git init demo'
cd demo
echo 'hello' > readme.md; echo '*.log' > .gitignore; echo noise > app.log
run 'git status --short'      # app.log is not listed: it matches .gitignore
run 'git add .'
run 'git status --short'
run 'git commit -m "Add readme"'
