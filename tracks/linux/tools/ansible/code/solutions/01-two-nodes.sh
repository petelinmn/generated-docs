#!/usr/bin/env bash
# Solution: exercise 1 — config on two nodes; the second run changes nothing.
#
# Module: linux/tools/ansible (exercises)
# Run:    bash solutions/01-two-nodes.sh
set -euo pipefail
# shellcheck source=../examples/lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/../examples/lib.sh"

first="$(ansible-playbook site.yml)"
check "$(recap web1 <<<"$first")" "3" "first run: 3 changes on web1"
second="$(ansible-playbook site.yml)"
check "$(recap web1 <<<"$second")" "0" "second run: web1 is unchanged"
check "$(recap web2 <<<"$second")" "0" "second run: web2 is unchanged"
check "$(tail -n 1 "$WORK/web2/etc/app/app.conf")" "port = 8080" "the group variable reached the template"
