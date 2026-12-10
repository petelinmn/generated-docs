#!/usr/bin/env bash
# Solution: exercise 2 — four spellings of the same Service name.
#
# Module: kubernetes/06-services (exercises)
# Run:    bash solutions/02-dns-names.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_app

for n in web web.learn-06 web.learn-06.svc web.learn-06.svc.cluster.local; do
  echo "$n -> $(get "http://$n")"
done
# The short names work thanks to "search"; 10.96.0.10 is the ClusterIP of CoreDNS.
k -n "$NS" exec client -- cat /etc/resolv.conf | grep -E '^(search|nameserver|options)'
lookup web.learn-06.svc.cluster.local | grep -A1 '^Name:'
