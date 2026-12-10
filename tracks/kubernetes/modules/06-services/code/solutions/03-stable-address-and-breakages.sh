#!/usr/bin/env bash
# Solution: exercise 3 — the ClusterIP survives the pods; two breakages, one symptom.
#
# Module: kubernetes/06-services (exercises)
# Run:    bash solutions/03-stable-address-and-breakages.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_app

echo "before: $(k -n "$NS" get svc web -o jsonpath='{.spec.clusterIP}')"
k -n "$NS" delete pod -l app=web --wait=true >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "after:  $(k -n "$NS" get svc web -o jsonpath='{.spec.clusterIP}')"

k -n "$NS" apply -f "$HERE/06-broken-services.yaml" >/dev/null
sleep 3
for svc in web-typo web-badport; do
  echo "$svc: $(get "http://$svc")"
  echo "$svc endpoints: $(k -n "$NS" get endpointslices -l kubernetes.io/service-name="$svc" -o jsonpath='{.items[0].endpoints[*].addresses[0]} port={.items[0].ports[0].port}')"
done
