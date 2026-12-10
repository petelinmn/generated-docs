#!/usr/bin/env bash
# Solution: exercise 3 — trace a rolling update step by step.
#
# Module: kubernetes/05-deployments (exercises)
# Run:    bash solutions/03-rolling-trace.sh   (from the code/ folder)
# Prints: "<rs> desired=.. current=.. ready=.." lines as the controller moves pods.
# With 3 replicas: maxSurge 25% -> ceil(0.75) = 1, maxUnavailable 25% -> floor(0.75) = 0,
# so a new pod must be Ready before an old one goes.
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_web

# A watch streams every change of the ReplicaSets; dedupe repeated lines.
# kubectl itself is the background job (not a pipeline), so the trap really stops it;
# a killed awk would leave the watch running and the script would never finish.
trace="$(mktemp)"
kubectl --context "$CTX" -n "$NS" get rs -l app=web -w --no-headers \
  -o custom-columns=NAME:.metadata.name,D:.spec.replicas,C:.status.replicas,R:.status.readyReplicas > "$trace" &
watcher=$!
trap 'kill $watcher 2>/dev/null || true; rm -f "$trace"' EXIT
sleep 2
k -n "$NS" set image deploy/web nginx=nginx:1.29 >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
sleep 2
kill $watcher 2>/dev/null || true
wait $watcher 2>/dev/null || true
awk '{ r = ($4 == "<none>") ? 0 : $4; c = ($3 == "<none>") ? 0 : $3
     line = $1 " desired=" $2 " current=" c " ready=" r
     if (line != last[$1]) { print line; fflush(); last[$1] = line } }' "$trace"
