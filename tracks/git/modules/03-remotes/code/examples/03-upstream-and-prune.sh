#!/usr/bin/env bash
# Example: upstream of a new branch, and stale origin/* references after a remote delete.
#
# Module: git/03-remotes (advanced)
# Run:    bash examples/03-upstream-and-prune.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null
(cd ann && echo one > a.txt && git add . && git commit -qm "One" && git push -q)

cd ann
git switch -qc feature && echo f > f.txt && git add . && git commit -qm "Feature"
run 'git push'                         # no upstream yet
run 'git push -u origin feature'
git push -q origin --delete feature    # someone deletes the branch on the server
run 'git branch -r'                    # origin/feature is still listed
run 'git fetch --prune'
run 'git branch -vv'                   # the local branch is marked "gone"
