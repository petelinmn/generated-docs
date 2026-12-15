#!/usr/bin/env bash
# Example: --retry (and its side effect on the output), timings, connection reuse, globbing.
#
# Module: linux/tools/curl (advanced, expert)
# Run:    bash examples/06-retry-timing-reuse.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

echo '# /flaky answers 503, 503, 200 in turn'
run 'curl -sS -f --retry 3 --retry-delay 1 $B/flaky; echo "exit $?"'
echo '# without -f a 503 is not an error: with --retry 1 the body of the failed attempt is printed too'
run 'curl -s -w "%{http_code} retries=%{num_retries}\n" --retry 1 --retry-delay 1 $B/flaky'
run 'curl -s -o /dev/null -w "dns=%{time_namelookup} connect=%{time_connect} ttfb=%{time_starttransfer} total=%{time_total}\n" $B/slow'
run 'curl -s -o /dev/null -o /dev/null -w "%{num_connects}\n" $B/a $B/b'
run 'curl -s "$B/item/[1-3]" | jq -r .path'
run 'curl -s "$B/{x,y}" | jq -r .path'
run 'curl -s -g "$B/a[1]" | jq -r .path'
