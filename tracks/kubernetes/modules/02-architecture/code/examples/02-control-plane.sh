#!/usr/bin/env bash
# Example: look at the control plane of a kind cluster.
#
# Module: kubernetes/02-architecture (basics)
# Run:    bash examples/02-control-plane.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"

echo "== control-plane components are ordinary pods in kube-system"
k -n kube-system get pods -o custom-columns=NAME:.metadata.name,STATUS:.status.phase,NODE:.spec.nodeName

echo "== kubelet starts them as static pods from files on the node"
docker exec "$NODE" ls /etc/kubernetes/manifests

echo "== API server health checks (first lines)"
# --raw sends a plain GET to the API path: the same HTTP API every component uses.
k get --raw '/readyz?verbose' | head -4

echo "== server version"
k get --raw /version | grep -o '"gitVersion": *"[^"]*"'
