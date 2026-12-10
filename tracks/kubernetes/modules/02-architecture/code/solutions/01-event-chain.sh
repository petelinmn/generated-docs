#!/usr/bin/env bash
# Solution: exercise 1 — read which component did each step of a Deployment rollout.
#
# Module: kubernetes/02-architecture (exercises)
# Run:    bash solutions/01-event-chain.sh   (from the code/ folder)
# Prints: events with sources deployment-controller, replicaset-controller,
#         default-scheduler and kubelet.
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"

# A clean start, so the events belong to this rollout only.
k -n "$NS" delete deployment web --ignore-not-found --wait=true >/dev/null
ensure_web
# .reportingComponent names the reporter; the older .source.component is empty for
# scheduler events (they come through the events.k8s.io API).
k -n "$NS" get events --sort-by=.metadata.creationTimestamp \
  -o custom-columns=REASON:.reason,SOURCE:.reportingComponent,MSG:.message
