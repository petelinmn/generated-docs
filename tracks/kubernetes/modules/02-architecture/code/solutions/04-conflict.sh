#!/usr/bin/env bash
# Solution: exercise 4 — optimistic locking: a stale resourceVersion gets Conflict.
#
# Module: kubernetes/02-architecture (exercises)
# Run:    bash solutions/04-conflict.sh   (from the code/ folder)
# Prints: Error from server (Conflict): ... the object has been modified ...
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_web

echo "current resourceVersion: $(k -n "$NS" get deploy web -o jsonpath='{.metadata.resourceVersion}')"
# replace = PUT with the version we claim to have read. "1" is long outdated,
# so the API server refuses to overwrite newer data (lost update protection).
# The right client reaction: read again, reapply the change, retry.
k -n "$NS" get deploy web -o json \
  | sed 's/"resourceVersion": "[0-9]*"/"resourceVersion": "1"/' \
  | k replace -f - 2>&1 || true
