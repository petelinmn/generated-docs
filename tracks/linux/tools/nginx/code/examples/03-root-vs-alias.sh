#!/usr/bin/env bash
# Example: root appends the whole URI, alias replaces the matched part.
#
# Module: linux/tools/nginx (advanced)
# Run:    bash examples/03-root-vs-alias.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

start_nginx 03-alias.conf
run 'curl -s http://127.0.0.1:8082/a/app.css'
run 'curl -s http://127.0.0.1:8082/assets/app.css'
run 'curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8082/bad/app.css'
run 'tail -n 1 "$WORK/logs/error.log" | cut -d" " -f4-9 | sed "s|$WORK/||"'   # the path nginx tried
