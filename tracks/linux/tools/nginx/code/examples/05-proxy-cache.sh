#!/usr/bin/env bash
# Example: the response cache — and what it does to requests with Authorization.
#
# Module: linux/tools/nginx (advanced, expert)
# Run:    bash examples/05-proxy-cache.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

xcache() { curl -s -D - -o /dev/null "$@" | grep X-Cache | tr -d '\r'; }

start_backends 9001
start_nginx 05-cache.conf
run 'for i in 1 2 3; do xcache http://127.0.0.1:8084/c; done'
echo '# the key does not include Authorization: Bob gets the response stored for Ann'
run 'xcache -H "Authorization: Bearer ann" http://127.0.0.1:8084/me'
run 'xcache -H "Authorization: Bearer bob" http://127.0.0.1:8084/me'

# Fix: skip the cache for requests that carry credentials.
kill "$(cat "$WORK/nginx.pid")"; sleep 0.5; rm -rf "$WORK/cache"
start_nginx 05-cache-private.conf
echo '# bypass and no_cache on $http_authorization'
run 'xcache -H "Authorization: Bearer ann" http://127.0.0.1:8084/s'
run 'xcache -H "Authorization: Bearer bob" http://127.0.0.1:8084/s'
