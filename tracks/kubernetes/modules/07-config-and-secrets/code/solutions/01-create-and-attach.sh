#!/usr/bin/env bash
# Solution: exercise 1 — create a ConfigMap and a Secret from literals and pass them to a pod.
#
# Module: kubernetes/07-config-and-secrets (exercises)
# Run:    bash solutions/01-create-and-attach.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
here="$(cd "$(dirname "$0")" && { pwd -W 2>/dev/null || pwd; })"
ensure_ns
k -n "$NS" delete cm app-config --ignore-not-found >/dev/null
k -n "$NS" delete secret db --ignore-not-found >/dev/null

k -n "$NS" create configmap app-config --from-literal=MODE=prod --from-literal=TIMEOUT=30 >/dev/null
# Single quotes: "!" would trigger history expansion in an interactive bash.
k -n "$NS" create secret generic db --from-literal=username=admin --from-literal=password='S3cr3t!' >/dev/null
fresh_pod "$here/01-pod.yaml"
k -n "$NS" exec app -- env | grep -E '^(APP_MODE|DB_PASSWORD)=' | sort
