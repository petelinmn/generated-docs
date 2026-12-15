#!/usr/bin/env bash
# Example: a rejected push, fetch, and pull when the histories diverged.
#
# Module: git/03-remotes (basics, advanced)
# Run:    bash examples/02-diverged.sh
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
run 'git push'                         # rejected: the server has Bob's commit
run 'git fetch'
run 'git status -sb'
run 'git log --oneline main..origin/main'    # what the server has and I do not
run 'git log --oneline origin/main..main'    # what I have and the server does not
run 'git pull'                         # asks how to reconcile divergent branches
run 'git pull --rebase'
run 'git log --oneline --graph'
run 'git push'
