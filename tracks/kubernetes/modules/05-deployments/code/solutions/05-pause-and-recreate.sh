#!/usr/bin/env bash
# Solution: exercise 5 — batch changes with pause/resume, then the Recreate strategy.
#
# Module: kubernetes/05-deployments (exercises)
# Run:    bash solutions/05-pause-and-recreate.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_web

k -n "$NS" rollout pause deploy/web >/dev/null
k -n "$NS" set image deploy/web nginx=nginx:1.29 >/dev/null
k -n "$NS" set resources deploy/web --requests=cpu=10m >/dev/null
echo "== paused: template changed twice, no new ReplicaSet"
rs_table
k -n "$NS" rollout resume deploy/web >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "== resumed: one new ReplicaSet with both changes"
rs_table

# Recreate: scale the old ReplicaSet to 0 first, only then start the new one (downtime).
k -n "$NS" patch deploy web -p '{"spec":{"strategy":{"type":"Recreate","rollingUpdate":null}}}' >/dev/null
# kubectl itself is the background job (not a pipeline), so the trap really stops it;
# a killed awk would leave the watch running and the script would never finish.
trace="$(mktemp)"
kubectl --context "$CTX" -n "$NS" get rs -l app=web -w --no-headers \
  -o custom-columns=NAME:.metadata.name,IMAGE:.spec.template.spec.containers[0].image,D:.spec.replicas,C:.status.replicas > "$trace" &
watcher=$!
trap 'kill $watcher 2>/dev/null || true; rm -f "$trace"' EXIT
sleep 2
echo "== Recreate trace"
k -n "$NS" set image deploy/web nginx=nginx:1.28 >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
sleep 2
kill $watcher 2>/dev/null || true
wait $watcher 2>/dev/null || true
awk '{ c = ($4 == "<none>") ? 0 : $4; line = $2 " desired=" $3 " current=" c
     if (line != last[$1]) { print line; fflush(); last[$1] = line } }' "$trace"
