#!/usr/bin/env bash
# Solution: exercise 2 — update the image, then roll back.
#
# Module: kubernetes/05-deployments (exercises)
# Run:    bash solutions/02-update-and-undo.sh   (from the code/ folder)
# Prints: the ReplicaSets after each step and finally nginx:1.28
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_web

k -n "$NS" set image deploy/web nginx=nginx:1.29 >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "== after set image"
# The old ReplicaSet stays with 0 replicas: that is what undo switches back to.
rs_table

k -n "$NS" rollout undo deploy/web >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "== after undo"
rs_table
k -n "$NS" get deploy web -o jsonpath='{.spec.template.spec.containers[0].image}{"\n"}'
