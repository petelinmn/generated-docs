#!/usr/bin/env bash
# Example: forms, JSON, query strings and files — and the newline that -d @file removes.
#
# Module: linux/tools/curl (basics, expert)
# Run:    bash examples/02-send-data.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

run 'curl -s -d "name=ann&age=30" $B/u'
run 'curl -s --json "{\"name\":\"ann\"}" $B/u'
run 'curl -s -G --data-urlencode "q=a b&c" $B/search'
run 'curl -s -X DELETE $B/u/1'
run "printf 'line1\nline2\n' > data.txt"
run 'curl -s -d @data.txt $B/u'
run 'curl -s --data-binary @data.txt $B/u'
run 'curl -s -T data.txt $B/files/'
