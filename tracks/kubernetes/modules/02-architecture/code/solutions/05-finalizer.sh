#!/usr/bin/env bash
# Solution: exercise 5 — a finalizer keeps a deleted object alive until it is removed.
#
# Module: kubernetes/02-architecture (exercises)
# Run:    bash solutions/05-finalizer.sh   (from the code/ folder)
# Prints: <deletionTimestamp> ["example.com/block"]
#         Error from server (NotFound): configmaps "fin" not found
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_namespace

# Leftovers of an interrupted run would block create.
k -n "$NS" patch configmap fin -p '{"metadata":{"finalizers":null}}' >/dev/null 2>&1 || true
k -n "$NS" delete configmap fin --ignore-not-found --wait=true >/dev/null

k -n "$NS" create configmap fin --from-literal=a=b >/dev/null
k -n "$NS" patch configmap fin -p '{"metadata":{"finalizers":["example.com/block"]}}' >/dev/null
# delete only sets deletionTimestamp; --wait=false because nothing will ever remove the finalizer.
k -n "$NS" delete configmap fin --wait=false >/dev/null
k -n "$NS" get configmap fin -o jsonpath='{.metadata.deletionTimestamp} {.metadata.finalizers}{"\n"}'
# Normally the owning controller removes its finalizer after cleaning up external resources.
k -n "$NS" patch configmap fin -p '{"metadata":{"finalizers":null}}' >/dev/null
k -n "$NS" get configmap fin 2>&1 || true
