#!/usr/bin/env bash
# Solution: exercise 1 — a repository whose first commit holds readme.md and .gitignore.
#
# Module: git/01-basics (exercises)
# Run:    bash solutions/01-first-commit.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
must 'git init -q demo'
cd demo
echo 'hello' > readme.md; echo '*.log' > .gitignore; echo noise > app.log
must 'git add .'
must 'git commit -qm "Add readme"'
check "$(git show --name-only --format= HEAD | sort | xargs)" ".gitignore readme.md" "the commit holds readme.md and .gitignore"
