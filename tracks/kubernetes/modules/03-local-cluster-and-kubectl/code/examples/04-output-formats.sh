#!/usr/bin/env bash
# Example: generate a manifest without the cluster, then read objects in different shapes.
#
# Module: kubernetes/03-local-cluster-and-kubectl (advanced)
# Run:    bash examples/04-output-formats.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_namespace

echo "== client dry-run: a manifest skeleton, the cluster is not contacted"
k create deployment demo --image=nginx:1.29 --dry-run=client -o yaml | head -8

echo "== server dry-run: validated by the API server, not stored"
k -n "$NS" create deployment demo --image=nginx:1.29 --dry-run=server
k -n "$NS" get deployment demo 2>&1 || true

echo "== explain reads the schema of this very cluster"
k explain deployment.spec.strategy.rollingUpdate | grep -E '^(KIND|FIELD):'

echo "== jsonpath, custom-columns, go-template"
k -n kube-system get pods -l component=etcd \
  -o jsonpath='{range .items[*]}{.metadata.name}{"\t"}{.spec.nodeName}{"\n"}{end}'
k -n kube-system get pods -l component=etcd \
  -o custom-columns=NAME:.metadata.name,IMAGE:.spec.containers[0].image --no-headers | sed 's/:v[0-9.-]*$/:<version>/'
k get ns "$NS" -o go-template='{{.metadata.name}}{{"\n"}}'
