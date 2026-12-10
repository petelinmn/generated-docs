#!/usr/bin/env bash
# Solution: exercise 4 — missing references block a pod until the object appears.
#
# Module: kubernetes/07-config-and-secrets (exercises)
# Run:    bash solutions/04-missing.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_objects
k -n "$NS" delete cm nope --ignore-not-found >/dev/null
k -n "$NS" delete -f "$HERE/08-missing-refs.yaml" --ignore-not-found --wait=true >/dev/null
k -n "$NS" apply -f "$HERE/08-missing-refs.yaml" >/dev/null

# The reason is set by the kubelet once it tries to build the container's environment.
k -n "$NS" wait --for=jsonpath='{.status.containerStatuses[0].state.waiting.reason}'=CreateContainerConfigError \
  pod/missing pod/badkey --timeout=120s >/dev/null
k -n "$NS" wait --for=condition=Ready pod/optional --timeout=120s >/dev/null
for p in missing badkey optional; do
  echo "$p $(k -n "$NS" get pod "$p" -o jsonpath='{.status.containerStatuses[0].state.waiting.reason}{.status.phase}')"
done
for p in missing badkey; do
  echo "$p: $(k -n "$NS" get pod "$p" -o jsonpath='{.status.containerStatuses[0].state.waiting.message}')"
done

k -n "$NS" create configmap nope --from-literal=k=v >/dev/null
start=$(date +%s)
k -n "$NS" wait --for=condition=Ready pod/missing --timeout=180s >/dev/null
echo "missing pod: Running after ~$(( $(date +%s) - start ))s"
