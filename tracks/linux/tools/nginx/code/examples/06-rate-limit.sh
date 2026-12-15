#!/usr/bin/env bash
# Example: limit_req — a strict limit and a burst.
#
# Module: linux/tools/nginx (advanced)
# Run:    bash examples/06-rate-limit.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

codes() { for _ in 1 2 3 4 5 6; do curl -s -o /dev/null -w "%{http_code} " "$1"; done; echo; }

start_backends 9001
start_nginx 06-limit.conf
run 'codes http://127.0.0.1:8085/strict/'    # one request per second: the first passes
sleep 3
run 'codes http://127.0.0.1:8085/burst/'     # one on schedule and three from the burst
