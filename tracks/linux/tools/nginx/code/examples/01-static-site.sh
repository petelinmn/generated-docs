#!/usr/bin/env bash
# Example: a static site, the logs, and a rejected configuration.
#
# Module: linux/tools/nginx (basics)
# Run:    bash examples/01-static-site.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

start_nginx 01-static.conf
run 'curl -s http://127.0.0.1:8080/'
run 'curl -sI http://127.0.0.1:8080/assets/app.css | head -3'
run 'curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8080/nope'
run 'tail -n 1 "$WORK/logs/access.log" | cut -d" " -f6-9'
run 'ps -C nginx -o user,cmd | head -3'

# A broken file: -t names the file and the line, reload leaves the old configuration running.
echo 'server { listen 8099; broken }' > "$WORK/bad.conf"
sed -i 's|^http {|http {\n    include bad.conf;|' "$WORK/nginx.conf"
run 'nginx -p "$WORK/" -c nginx.conf -t 2>&1 | sed "s|$WORK/||"'
run 'nginx -p "$WORK/" -c nginx.conf -s reload 2>&1 | sed "s|$WORK/||"'
run 'curl -s http://127.0.0.1:8080/'          # still served by the old configuration
sed -i '/include bad.conf;/d' "$WORK/nginx.conf"   # leave a valid file for the cleanup
