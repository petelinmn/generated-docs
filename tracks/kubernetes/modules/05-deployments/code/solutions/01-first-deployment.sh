#!/usr/bin/env bash
# Solution: exercise 1 — create, inspect and scale a Deployment.
#
# Module: kubernetes/05-deployments (exercises)
# Run:    bash solutions/01-first-deployment.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_web    # apply examples/01-web.yaml + rollout status

# The ReplicaSet is named web-<pod-template-hash>; its pods carry the same hash label.
k -n "$NS" get deploy,rs,pods -L pod-template-hash

# scale changes replicas only: same template, same ReplicaSet, just more pods.
k -n "$NS" scale deploy/web --replicas=5 >/dev/null
k -n "$NS" rollout status deploy/web --timeout=120s >/dev/null
echo "== after scale"
rs_table
