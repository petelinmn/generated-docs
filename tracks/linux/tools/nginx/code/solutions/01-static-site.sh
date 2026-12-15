#!/usr/bin/env bash
# Solution: exercise 1 — serve a directory on port 8080; unknown paths answer 404.
#
# Module: linux/tools/nginx (exercises)
# Run:    bash solutions/01-static-site.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

start_nginx 01-static.conf
check "$(curl -s http://127.0.0.1:8080/)" "<h1>home</h1>" "/ returns the home page"
check "$(curl -s -o /dev/null -w '%{http_code}' http://127.0.0.1:8080/nope)" "404" "an unknown path is 404"
