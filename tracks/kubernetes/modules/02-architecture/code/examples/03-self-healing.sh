#!/usr/bin/env bash
# Example: delete a pod, watch the ReplicaSet bring the count back.
#
# Module: kubernetes/02-architecture (basics)
# Run:    bash examples/03-self-healing.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_web

victim=$(k -n "$NS" get pods -l app=web -o jsonpath='{.items[0].metadata.name}')
echo "deleting $victim"
# Deleting a pod does not stop the app: the controller sees 1 of 2 and creates a new one.
k -n "$NS" delete pod "$victim" --wait=true >/dev/null
k -n "$NS" rollout status deploy/web --timeout=120s >/dev/null
k -n "$NS" get pods -l app=web -o custom-columns=NAME:.metadata.name,STATUS:.status.phase --no-headers
