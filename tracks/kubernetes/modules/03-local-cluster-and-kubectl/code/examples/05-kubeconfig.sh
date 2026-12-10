#!/usr/bin/env bash
# Example: several kubeconfig files, contexts and a default namespace — on a scratch copy.
#
# Module: kubernetes/03-local-cluster-and-kubectl (basics, advanced)
# Run:    bash examples/05-kubeconfig.sh   (from the code/ folder)
# Your ~/.kube/config is never modified: everything happens in a temporary folder.
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"

tmp="$(mktemp -d)"
trap 'rm -rf "$tmp"' EXIT

# kind prints a cluster's kubeconfig without touching any file.
kind get kubeconfig --name "$KIND_CLUSTER" > "$tmp/kc-learn.yaml"
# A second, fake cluster entry to show merging; it is never contacted.
kubectl config --kubeconfig "$tmp/kc-other.yaml" set-cluster other --server=https://127.0.0.1:1 >/dev/null
kubectl config --kubeconfig "$tmp/kc-other.yaml" set-context other --cluster=other >/dev/null

echo "== KUBECONFIG merges files (separator ':' on Linux and macOS, ';' on Windows)"
sep=':'
[[ "$(uname -s)" == MINGW* || "$(uname -s)" == MSYS* ]] && sep=';'
export KUBECONFIG="$tmp/kc-learn.yaml$sep$tmp/kc-other.yaml"
kubectl config get-contexts -o name

echo "== a default namespace per context"
# Writes go to the first file of KUBECONFIG — here the scratch copy.
kubectl config set-context "$CTX" --namespace="$NS" >/dev/null
kubectl config view --minify --context "$CTX" -o jsonpath='{.contexts[0].context.namespace}{"\n"}'
kubectl config current-context
