#!/usr/bin/env bash
# Example: two pitfalls — `get all` is not everything, a bare pod is not resurrected.
#
# Module: kubernetes/03-local-cluster-and-kubectl (expert)
# Run:    bash examples/08-pitfalls.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
load_hello_image
fresh_hello_pod

echo "== get all skips ConfigMaps (and Secrets, Ingresses, ...)"
k -n "$NS" create configmap cm1 --from-literal=a=b --dry-run=client -o yaml | k -n "$NS" apply -f - >/dev/null
k -n "$NS" get all -o name
k -n "$NS" get cm cm1 -o name

echo "== a pod without a controller is gone for good"
k -n "$NS" delete pod hello --now >/dev/null
sleep 3
k -n "$NS" get pods 2>&1
