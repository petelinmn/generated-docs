#!/usr/bin/env bash
# Solution: exercise 4 — show --force-with-lease erasing a colleague's commit after a fetch.
#
# Module: git/03-remotes (exercises)
# Run:    bash solutions/04-lose-a-commit.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null
git clone -q server.git bob 2>/dev/null
(cd ann && echo one > a.txt && git add . && git commit -qm "One" && git push -q)
(cd bob && git pull -q && echo bob >> a.txt && git commit -qam "Bob work" && git push -q)
cd ann
git commit -q --amend -m "Rewritten"
git fetch -q
git push -q --force-with-lease
check "$(git log --format=%s origin/main | grep -c 'Bob work' || true)" "0" "\"Bob work\" is gone from origin/main"
