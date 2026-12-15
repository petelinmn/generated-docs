#!/usr/bin/env bash
# Solution: exercise 3 — one request per second, a burst of three passes at once.
#
# Module: linux/tools/nginx (exercises)
# Run:    bash solutions/03-rate-limit.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

start_backends 9001
start_nginx 06-limit.conf
got="$(for _ in 1 2 3 4 5 6; do curl -s -o /dev/null -w '%{http_code} ' http://127.0.0.1:8085/burst/; done)"
check "$got" "200 200 200 200 503 503 " "four of six quick requests succeed"
