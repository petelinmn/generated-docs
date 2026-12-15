#!/usr/bin/env bash
# Example: weights and backup servers — and why an upstream needs a zone.
#
# Module: linux/tools/nginx (advanced, expert)
# Run:    bash examples/04-load-balancing.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

ports() { for _ in 1 2 3 4 5 6; do curl -s http://127.0.0.1:8083/ | python3 -c 'import json,sys; print(json.load(sys.stdin)["port"])'; done | xargs; }

start_backends 9001 9002 9003
start_nginx 04-lb-nozone.conf
echo '# without zone every worker keeps its own rotation (the result varies with the workers used)'
run 'ports'
sed -i '/upstream app {/r /dev/stdin' "$WORK/nginx.conf" <<<'        zone app_up 64k;'
reload >/dev/null
echo '# with zone the state is shared: weight=2 gives exactly 2:1'
run 'ports'
kill "${PIDS[0]}" "${PIDS[1]}"; sleep 0.3
run 'curl -s http://127.0.0.1:8083/ | python3 -c "import json,sys; print(json.load(sys.stdin)[\"port\"])"'   # the backup answers
kill "${PIDS[2]}"; sleep 0.3
run 'curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8083/'    # nothing is left: 502
