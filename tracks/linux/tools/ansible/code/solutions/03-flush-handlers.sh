#!/usr/bin/env bash
# Solution: exercise 3 — flush_handlers runs the handler before a later task can fail.
#
# Module: linux/tools/ansible (exercises)
# Run:    bash solutions/03-flush-handlers.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

out="$(ansible-playbook "$CODE_DIR/solutions/flush.yml" -e version=3 -e break=true 2>&1 || true)"
check "$(grep -c '"msg": "applied"' <<<"$out")" "1" "the handler ran although a later task failed"
check "$(grep -c 'FAILED' <<<"$out")" "1" "and the failure was still reported"
