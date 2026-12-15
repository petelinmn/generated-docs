#!/usr/bin/env bash
# Solution: exercise 3 — publish a branch with an upstream and an annotated tag.
#
# Module: git/03-remotes (exercises)
# Run:    bash solutions/03-branch-and-tag.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null
cd ann
echo one > a.txt && git add . && git commit -qm "One" && git push -q
git switch -qc feature && echo f > f.txt && git add . && git commit -qm "Feature"
must 'git push -u origin feature'
git tag -a v1.0 -m "Release 1.0"
must 'git push origin v1.0'
must 'git ls-remote origin'
check "$(git ls-remote --heads origin feature | wc -l | tr -d " ")" "1" "the branch is on the server"
check "$(git ls-remote --tags origin "v1.0^{}" | wc -l | tr -d " ")" "1" "the annotated tag is on the server"
