#!/usr/bin/env bash
# Solution: exercise 2 — integrate a colleague's commit without a merge commit.
#
# Module: git/03-remotes (exercises)
# Run:    bash solutions/02-two-developers.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null
git clone -q server.git bob 2>/dev/null
(cd ann && echo one > a.txt && git add . && git commit -qm "One" && git push -q)
(cd bob && git pull -q && echo two > b.txt && git add . && git commit -qm "Two from Bob" && git push -q)
cd ann
echo three > c.txt && git add . && git commit -qm "Three from Ann"
must 'git fetch'
must 'git pull --rebase'
must 'git push'
must 'git log --oneline --graph'
check "$(git rev-list --merges --count HEAD)" "0" "no merge commits"
check "$(git rev-list --count HEAD)" "3" "three commits in a line"
