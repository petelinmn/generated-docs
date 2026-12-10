#!/usr/bin/env bash
# Solution: exercise 4 — generate a Deployment with dry-run, apply it, read it two ways.
#
# Module: kubernetes/03-local-cluster-and-kubectl (exercises)
# Run:    bash solutions/04-generate-and-output.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_namespace

tmp="$(mktemp -d)"
trap 'rm -rf "$tmp"' EXIT
# The skeleton is produced locally; edit it, keep it in Git, apply it.
k create deployment demo --image=nginx:1.29 --dry-run=client -o yaml > "$tmp/demo.yaml"
k -n "$NS" apply -f "$tmp/demo.yaml"
k -n "$NS" rollout status deploy/demo --timeout=180s >/dev/null

k -n "$NS" get pods -l app=demo -o jsonpath='{range .items[*]}{.metadata.name}{"\t"}{.status.podIP}{"\n"}{end}'
k -n "$NS" get pods -l app=demo -o custom-columns=NAME:.metadata.name,IMAGE:.spec.containers[0].image,NODE:.spec.nodeName
k -n "$NS" delete deployment demo --wait=false >/dev/null
