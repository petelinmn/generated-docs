#!/usr/bin/env bash
# Example: tell the two broken Services apart by their EndpointSlices.
#
# Module: kubernetes/06-services (advanced, expert)
# Run:    bash examples/07-troubleshoot.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_app
k -n "$NS" apply -f "$HERE/06-broken-services.yaml" >/dev/null
sleep 3

for svc in web-typo web-badport; do
  echo "== $svc"
  get "http://$svc"
  # Empty addresses => selector problem; addresses with an odd port => targetPort problem.
  k -n "$NS" get endpointslices -l kubernetes.io/service-name="$svc" \
    -o jsonpath='addresses={.items[0].endpoints[*].addresses[0]} port={.items[0].ports[0].port}{"\n"}'
done
echo "== compare with the pod labels"
k -n "$NS" get pods -l app=web --show-labels --no-headers | awk '{print $NF}' | sort -u

echo "== ClusterIP does not answer ping: DNAT rules cover TCP/UDP ports only"
k -n "$NS" exec client -- ping -c 1 -W 2 "$(k -n "$NS" get svc web -o jsonpath='{.spec.clusterIP}')" 2>&1 | grep 'packet loss' || true
