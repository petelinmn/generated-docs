#!/usr/bin/env bash
# Solution: exercise 4 — cache responses, but never use the cache for requests with Authorization.
#
# Module: linux/tools/nginx (exercises)
# Run:    bash solutions/04-cache-without-leak.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

xcache() { curl -s -D - -o /dev/null "$@" | grep X-Cache | tr -d '\r'; }
start_backends 9001
start_nginx 05-cache-private.conf
check "$(xcache -H 'Authorization: Bearer ann' http://127.0.0.1:8084/s)" "X-Cache: BYPASS" "Ann bypasses the cache"
check "$(xcache -H 'Authorization: Bearer bob' http://127.0.0.1:8084/s)" "X-Cache: BYPASS" "Bob bypasses it too"
check "$(xcache http://127.0.0.1:8084/public)" "X-Cache: MISS" "an anonymous request is cached normally"
check "$(xcache http://127.0.0.1:8084/public)" "X-Cache: HIT" "and served from the cache next time"
