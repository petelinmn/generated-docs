#!/usr/bin/env bash
# Solution: exercise 1 — a bare repository, a clone and the first push.
#
# Module: git/03-remotes (exercises)
# Run:    bash solutions/01-own-server.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
must 'git init -q --bare server.git'
git clone -q server.git ann 2>/dev/null
cd ann
echo one > a.txt && git add . && git commit -qm "One"
must 'git push'
check "$(git ls-remote origin refs/heads/main | wc -l | tr -d ' ')" "1" "main exists on the server"
