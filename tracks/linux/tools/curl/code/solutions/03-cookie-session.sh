#!/usr/bin/env bash
# Solution: exercise 3 — log in, keep the cookie, send it back.
#
# Module: linux/tools/curl (exercises)
# Run:    bash solutions/03-cookie-session.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

curl -s -c jar.txt "$B/login" >/dev/null
check "$(curl -s -b jar.txt "$B/me" | jq -r .cookie)" "sid=abc123" "the server saw the session cookie"
