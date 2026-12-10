#!/usr/bin/env bash
# Example: NodePort from inside the node, LoadBalancer pending, headless and ExternalName in DNS.
#
# Module: kubernetes/06-services (advanced)
# Run:    bash examples/05-service-types.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_app
k -n "$NS" apply -f "$HERE/04-service-types.yaml" >/dev/null

echo "== types"
k -n "$NS" get svc -o custom-columns=NAME:.metadata.name,TYPE:.spec.type,CLUSTER-IP:.spec.clusterIP --sort-by=.metadata.name --no-headers

echo "== NodePort: node IP + 30080, called from inside the kind node"
nodeport_get | cut -d' ' -f1-2

echo "== LoadBalancer without a cloud controller"
echo "external: $(k -n "$NS" get svc web-lb -o jsonpath='{.status.loadBalancer.ingress}')"
echo "nodePort: $(k -n "$NS" get svc web-lb -o jsonpath='{.spec.ports[0].nodePort}')"

echo "== headless: one A record per ready pod"
headless_count

echo "== ExternalName: a CNAME"
lookup ext | grep -o 'canonical name = example.com' | head -1

echo "== nodePort outside 30000-32767"
# A real create: --dry-run=server skips port allocation and would accept 20000.
# The request is rejected, so nothing is left behind.
k -n "$NS" create service nodeport bad-np --tcp=80:80 --node-port=20000 2>&1 || true
