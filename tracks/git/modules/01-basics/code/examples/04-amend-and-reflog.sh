#!/usr/bin/env bash
# Example: --amend creates a new commit; the old one stays reachable through the reflog.
#
# Module: git/01-basics (advanced, expert)
# Run:    bash examples/04-amend-and-reflog.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo 'hello' > readme.md && git add . && git commit -qm "Add readme"
echo x > x.txt && git add x.txt && git commit -qm wip
run 'git log --oneline -1'
run 'git commit --amend -m "Add x"'    # a different hash: the commit was replaced
run 'git log --oneline'
run 'git reflog'                       # the old "wip" commit is still listed
