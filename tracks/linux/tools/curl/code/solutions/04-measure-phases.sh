#!/usr/bin/env bash
# Solution: exercise 4 — print the phases of a slow request; nearly all the time is waiting.
#
# Module: linux/tools/curl (exercises)
# Run:    bash solutions/04-measure-phases.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

read -r connect ttfb < <(curl -s -o /dev/null -w '%{time_connect} %{time_starttransfer}\n' "$B/slow")
check "$(awk -v c="$connect" 'BEGIN { print (c < 0.5) ? "fast" : "slow" }')" "fast" "connecting is quick"
check "$(awk -v t="$ttfb" 'BEGIN { print (t >= 3) ? "waited" : "short" }')" "waited" "the first byte took the 3 s the server slept"
