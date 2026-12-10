#!/usr/bin/env bash
# Solution: exercise 2 — a default namespace stored in the context.
#
# Module: kubernetes/03-local-cluster-and-kubectl (exercises)
# Run:    bash solutions/02-contexts.sh   (from the code/ folder; run solution 1 first)
# Works on a copy of the kind kubeconfig, so your ~/.kube/config stays as it was.
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"

tmp="$(mktemp -d)"
trap 'rm -rf "$tmp"' EXIT
kind get kubeconfig --name "$KIND_CLUSTER" > "$tmp/config"
export KUBECONFIG="$tmp/config"

kubectl config get-contexts -o name
kubectl config current-context
kubectl config set-context "$CTX" --namespace="$NS"
# No -n: the namespace comes from the context.
kubectl get pods -o name
# An empty value returns to the "default" namespace.
kubectl config set-context "$CTX" --namespace=
# Without -o name: an empty "-o name" list prints nothing at all.
kubectl get pods 2>&1
