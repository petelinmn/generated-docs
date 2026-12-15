#!/usr/bin/env bash
# Solution: exercise 4 — amend the last commit and find the old one in the reflog.
#
# Module: git/01-basics (exercises)
# Run:    bash solutions/04-find-lost-commit.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo x > x.txt && git add . && git commit -qm wip
old="$(git rev-parse HEAD)"
git commit -q --amend -m "Add x"
[ "$(git rev-parse HEAD)" != "$old" ] && echo "OK: amend changed the hash"
must 'git reflog'
git cat-file -e "$old" && echo "OK: the old commit $old is still in the repository"
