#!/usr/bin/env bash
# Solution: exercise 4 — NodePort, headless and ExternalName.
#
# Module: kubernetes/06-services (exercises)
# Run:    bash solutions/04-other-types.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_app
k -n "$NS" apply -f "$HERE/04-service-types.yaml" >/dev/null

# The node is a container: its port 30080 is reachable from inside it, not from the host.
echo "nodeport: $(nodeport_get)"
echo "headless addresses: $(headless_count)"
lookup ext | grep -o 'canonical name = example.com' | head -1
