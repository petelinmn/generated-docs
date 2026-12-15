#!/usr/bin/env bash
# Solution: exercise 2 — split requests 2:1 between two instances, keep a third as a backup.
#
# Module: linux/tools/nginx (exercises)
# Run:    bash solutions/02-weighted-upstream.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

start_backends 9001 9002 9003
start_nginx 04-lb-zone.conf
got="$(for _ in 1 2 3 4 5 6; do curl -s http://127.0.0.1:8083/ | python3 -c 'import json,sys; print(json.load(sys.stdin)["port"])'; done | sort | uniq -c | xargs)"
check "$got" "4 9001 2 9002" "four requests to 9001, two to 9002"
