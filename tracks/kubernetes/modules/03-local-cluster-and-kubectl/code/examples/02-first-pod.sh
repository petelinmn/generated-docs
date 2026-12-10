#!/usr/bin/env bash
# Example: ErrImagePull without kind load, then the pod running, logs, port-forward, labels.
#
# Module: kubernetes/03-local-cluster-and-kubectl (basics)
# Run:    bash examples/02-first-pod.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_namespace

echo "== an image the node does not have"
# A tag no node has: same situation as hello:multi before kind load.
k -n "$NS" delete pod hello --ignore-not-found --now >/dev/null
sed 's/image: hello:multi/image: hello:not-loaded/' "$HERE/01-pod.yaml" | k -n "$NS" apply -f - >/dev/null
for _ in $(seq 1 60); do
  reason=$(k -n "$NS" get pod hello -o jsonpath='{.status.containerStatuses[0].state.waiting.reason}')
  [[ "$reason" == ErrImagePull || "$reason" == ImagePullBackOff ]] && break
  sleep 1
done
echo "status: $reason"

echo "== after kind load"
load_hello_image
fresh_hello_pod
k -n "$NS" logs hello

# port-forward runs until killed: start it in the background, stop it on exit.
# kubectl directly, not the k() wrapper: $! must be kubectl itself, or kill leaves it running.
kubectl --context "$CTX" -n "$NS" port-forward pod/hello 18090:8080 >/dev/null &
pf=$!
trap 'kill $pf 2>/dev/null || true' EXIT
for _ in $(seq 1 40); do curl -fs localhost:18090 && break; sleep 0.25; done

echo "== labels and selectors"
k -n "$NS" label pod hello tier=backend --overwrite >/dev/null
k -n "$NS" get pods -l app=hello,tier=backend -o name
k -n "$NS" get pods -l 'tier in (frontend)' 2>&1
