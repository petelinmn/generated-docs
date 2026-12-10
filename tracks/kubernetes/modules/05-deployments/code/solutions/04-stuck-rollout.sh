#!/usr/bin/env bash
# Solution: exercise 4 — a bad image: a "healthy-looking" stuck rollout, then the deadline.
#
# Module: kubernetes/05-deployments (exercises)
# Run:    bash solutions/04-stuck-rollout.sh   (from the code/ folder; ~40 s)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_web

k -n "$NS" set image deploy/web nginx=nginx:does-not-exist >/dev/null
sleep 10
echo "== stuck, but READY 3/3: the old pods still serve"
k -n "$NS" get deploy web --no-headers -o custom-columns=READY:.status.readyReplicas,UPTODATE:.status.updatedReplicas,AVAILABLE:.status.availableReplicas

# Shorten the 600 s default so the failure shows up quickly (do the same in CI).
k -n "$NS" patch deploy web -p '{"spec":{"progressDeadlineSeconds":20}}' >/dev/null
sleep 35
k -n "$NS" rollout status deploy/web --timeout=5s 2>&1 || true
k -n "$NS" get deploy web -o jsonpath='{range .status.conditions[*]}{.type}={.status} ({.reason}){"\n"}{end}'

# ProgressDeadlineExceeded only marks the failure; rolling back is up to you.
k -n "$NS" rollout undo deploy/web >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s
