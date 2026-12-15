#!/usr/bin/env bash
# Example: HTTP errors are not curl errors — and the exit codes for network failures.
#
# Module: linux/tools/curl (advanced)
# Run:    bash examples/03-errors-and-exit-codes.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

run 'curl -s $B/missing; echo "exit $?"'
run 'curl -sS -f $B/missing; echo "exit $?"'
run 'curl -sS --fail-with-body $B/missing; echo "exit $?"'
run 'curl -sS http://127.0.0.1:1/; echo "exit $?"'
run 'curl -sS http://no-such-host.invalid/; echo "exit $?"'
run 'curl -sS -m 1 $B/slow; echo "exit $?"'
