#!/usr/bin/env bash
# Solution: exercise 1 — send JSON with the right Content-Type.
#
# Module: linux/tools/curl (exercises)
# Run:    bash solutions/01-send-json.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

reply="$(curl -s --json '{"name":"ann"}' "$B/u")"
check "$(jq -r .type <<<"$reply")" "application/json" "Content-Type is application/json"
check "$(jq -r .body <<<"$reply")" '{"name":"ann"}' "the body arrived as sent"
