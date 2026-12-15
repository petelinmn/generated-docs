#!/usr/bin/env bash
# Solution: exercise 2 — keep the error body and get a non-zero exit code.
#
# Module: linux/tools/curl (exercises)
# Run:    bash solutions/02-notice-errors.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

code=0
body="$(curl -sS --fail-with-body "$B/missing" 2>/dev/null)" || code=$?
check "$code" "22" "exit code 22 for an HTTP error"
check "$(jq -r .error <<<"$body")" "not found" "the error body is still printed"
