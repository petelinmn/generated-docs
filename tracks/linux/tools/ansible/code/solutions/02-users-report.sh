#!/usr/bin/env bash
# Solution: exercise 2 — two "users" and a report on the first node only.
#
# Module: linux/tools/ansible (exercises)
# Run:    bash solutions/02-users-report.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

ansible-playbook site.yml >/dev/null
out="$(ansible-playbook loop.yml)"
check "$(grep -c '^skipping: \[web2\]' <<<"$out")" "1" "the report is skipped on web2"
check "$(grep -o 'web1: 3 lines, [A-Za-z]* [0-9.]*' <<<"$out")" "web1: 3 lines, $(. /etc/os-release && echo "$NAME $VERSION_ID")" "the report names the node and the distribution"
