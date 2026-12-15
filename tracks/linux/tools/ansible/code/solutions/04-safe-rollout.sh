#!/usr/bin/env bash
# Solution: exercise 4 — a bad version stops after web1; web2 is never touched.
#
# Module: linux/tools/ansible (exercises)
# Run:    bash solutions/04-safe-rollout.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

ansible-playbook roll.yml -e version=bad >/dev/null 2>&1 || true
check "$(cat "$WORK/web1/release")" "bad" "web1 received the version"
check "$([ -e "$WORK/web2/release" ] && echo exists || echo missing)" "missing" "web2 was not touched"
