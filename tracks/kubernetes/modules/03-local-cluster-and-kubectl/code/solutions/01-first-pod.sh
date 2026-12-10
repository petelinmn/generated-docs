#!/usr/bin/env bash
# Solution: exercise 1 — the first pod from a local image, reached through port-forward.
#
# Module: kubernetes/03-local-cluster-and-kubectl (exercises)
# Run:    bash solutions/01-first-pod.sh   (from the code/ folder; the cluster "learn" must exist)
# Prints: pod/hello condition met
#         Hello from hello
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_namespace
load_hello_image     # docker build + kind load docker-image hello:multi

k -n "$NS" delete pod hello --ignore-not-found --now >/dev/null
k -n "$NS" apply -f "$HERE/01-pod.yaml" >/dev/null
k -n "$NS" wait --for=condition=Ready pod/hello --timeout=90s

# kubectl directly, not the k() wrapper: $! must be kubectl itself, or kill leaves it running.
kubectl --context "$CTX" -n "$NS" port-forward pod/hello 18090:8080 >/dev/null &
pf=$!
trap 'kill $pf 2>/dev/null || true' EXIT
# The hostname inside a pod is the pod name: "Hello from hello".
for _ in $(seq 1 40); do curl -fs localhost:18090 && break; sleep 0.25; done
