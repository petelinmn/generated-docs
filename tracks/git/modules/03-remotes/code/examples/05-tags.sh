#!/usr/bin/env bash
# Example: tags are not pushed with the branch.
#
# Module: git/03-remotes (advanced, expert)
# Run:    bash examples/05-tags.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null
cd ann
echo one > a.txt && git add . && git commit -qm "One" && git push -q
run 'git tag -a v1.0 -m "Release 1.0"'
run 'git push'                         # Everything up-to-date: the tag stays local
run 'git ls-remote --tags origin'
run 'git push origin v1.0'
run 'git ls-remote --tags origin'      # ^{} is the commit the annotated tag points to
