#!/usr/bin/env bash
# Example: -L and what each redirect status does to the method and the body.
#
# Module: linux/tools/curl (advanced, expert)
# Run:    bash examples/04-redirects.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

run 'curl -s -o /dev/null -w "%{http_code} -> %{redirect_url}\n" $B/old | sed "s|$B||"'
run 'curl -s -L -d x=1 $B/old'
run 'curl -s -L -d x=1 $B/moved307'
run 'curl -s -L -d x=1 $B/moved303'
run 'curl -s -L -X POST -d x=1 $B/moved303'
