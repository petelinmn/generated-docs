#!/usr/bin/env bash
# Example: GET, headers, -v, and saving to a file.
#
# Module: linux/tools/curl (basics)
# Run:    bash examples/01-basics.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

run 'curl -s $B/hello'
run 'curl -sI $B/hello | head -1'
run 'curl -v -s -o /dev/null $B/hello 2>&1 | grep -E "^[<>*] (GET|HTTP|Host|User|Accept)|Connection #0"'
run 'curl -s -o page.txt -w "%{http_code} %{size_download} bytes\n" $B/hello; cat page.txt'
run 'curl -s -H "X-Debug: 1" -H "Accept: application/json" $B/hello'
