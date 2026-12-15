#!/usr/bin/env bash
# Example: a bare repository as the "server", clone, push, and tracking branches.
#
# Module: git/03-remotes (basics)
# Run:    bash examples/01-clone-and-push.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
run 'git init -q --bare server.git'
run 'git clone server.git ann'
cd ann
echo one > a.txt && git add . && git commit -qm "One"
run 'git push'
run 'git remote -v'
run 'git branch -vv'                   # [origin/main] — main tracks origin/main
