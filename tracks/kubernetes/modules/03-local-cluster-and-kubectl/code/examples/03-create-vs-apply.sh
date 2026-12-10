#!/usr/bin/env bash
# Example: create fails on an existing object, apply converges; diff previews a rejected change.
#
# Module: kubernetes/03-local-cluster-and-kubectl (advanced)
# Run:    bash examples/03-create-vs-apply.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_namespace
load_hello_image
k -n "$NS" delete pod hello --ignore-not-found --now >/dev/null

f="$HERE/01-pod.yaml"
k -n "$NS" create -f "$f"
k -n "$NS" create -f "$f" 2>&1 || true     # AlreadyExists: create is not idempotent
# First apply on a created object warns about the missing last-applied annotation and adds it.
k -n "$NS" apply -f "$f" 2>&1 | sed 's/annotation which.*/annotation …/'
k -n "$NS" apply -f "$f"                    # unchanged: apply is idempotent

echo "== diff with a changed containerPort"
# Most pod fields are immutable: diff shows the change AND the server's refusal,
# before anything in the cluster is touched. Exit code 1 = "there are differences".
sed 's/containerPort: 8080/containerPort: 8081/' "$f" | k -n "$NS" diff -f - 2>&1 \
  | grep -E 'Forbidden|ContainerPort' | sed 's/fields other than.*/fields other than …/' || true
