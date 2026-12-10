#!/usr/bin/env bash
# Solution: exercise 3 — create vs apply, and diff on an immutable pod field.
#
# Module: kubernetes/03-local-cluster-and-kubectl (exercises)
# Run:    bash solutions/03-create-apply-diff.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_namespace
load_hello_image

pod="$HERE/01-pod.yaml"
k -n "$NS" delete pod hello --ignore-not-found --now >/dev/null
k -n "$NS" create -f "$pod"
k -n "$NS" create -f "$pod" 2>&1 || true       # AlreadyExists
k -n "$NS" apply -f "$pod" 2>/dev/null         # configured (+ a warning on stderr)
k -n "$NS" apply -f "$pod"                     # unchanged

tmp="$(mktemp -d)"
trap 'rm -rf "$tmp"' EXIT
sed 's/containerPort: 8080/containerPort: 8081/' "$pod" > "$tmp/pod2.yaml"
# diff exits 1 when there are differences; the Forbidden line says apply would fail.
k -n "$NS" diff -f "$tmp/pod2.yaml" 2>&1 | grep -E 'Forbidden|^[-+] .*ContainerPort' \
  | sed 's/fields other than.*/fields other than …/' || true
