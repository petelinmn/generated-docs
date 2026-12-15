#!/usr/bin/env bash
# Example: --force-with-lease is rejected until you fetch — and then it overwrites a colleague's work.
#
# Module: git/03-remotes (advanced, expert)
# Run:    bash examples/04-force-with-lease.sh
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
git commit -q --amend -m "Rewritten"            # Ann rewrites her own commit
run 'git push --force-with-lease'               # rejected: Ann has not seen Bob's commit
git fetch -q                                    # a background fetch (an IDE does it too)
run 'git push --force-with-lease'               # now the lease matches: Bob's commit is gone
run 'git log --oneline -3 origin/main'
