#!/usr/bin/env bash
# Solution: exercise 1 — develop in a branch and merge it by fast-forward.
#
# Module: git/02-branching-and-merging (exercises)
# Run:    bash solutions/01-fast-forward.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo base > app.cfg && git add . && git commit -qm "Initial"
git switch -qc feature && echo login > login.txt && git add . && git commit -qm "Add login"
git switch -q main
out="$(git merge feature)"
echo "$out"
case "$out" in *Fast-forward*) echo "OK: fast-forward";; *) echo "FAIL" >&2; exit 1;; esac
