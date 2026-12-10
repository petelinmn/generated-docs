#!/usr/bin/env bash
# Solution: exercise 5 — a 3-node kind cluster: replicas spread over the workers.
#
# Module: kubernetes/03-local-cluster-and-kubectl (exercises)
# Run:    bash solutions/05-multi-node.sh   (from the code/ folder; takes 1-2 minutes)
# Creates the cluster learn-multi and deletes it at the end (also on failure).
# By hand, `kind create cluster` switches your current context to the new cluster;
# here its kubeconfig goes to a temporary file, so ~/.kube/config stays untouched.
# Tests:  bats tests
set -euo pipefail
# Git Bash on Windows: stop MSYS from rewriting /paths in arguments of Windows programs
# (kubectl, docker, kind) and use C:/... paths and temp files instead.
if [[ "$(uname -s)" == MINGW* || "$(uname -s)" == MSYS* ]]; then
  export MSYS_NO_PATHCONV=1
  TMPDIR="$(cygpath -m "${TEMP:-/tmp}")"
  export TMPDIR
fi
here="$(cd "$(dirname "$0")/.." && { pwd -W 2>/dev/null || pwd; })"
name=learn-multi
tmp="$(mktemp -d)"
export KUBECONFIG="$tmp/config"
k() { kubectl --context "kind-$name" "$@"; }

cleanup() {
  kind delete cluster --name "$name" >/dev/null 2>&1 || true
  rm -rf "$tmp"
}
trap cleanup EXIT
kind delete cluster --name "$name" >/dev/null 2>&1 || true
kind create cluster --name "$name" --config "$here/examples/06-kind-multi.yaml" --wait 120s >/dev/null 2>&1
# --wait covers the control plane only; workers become Ready a bit later.
k wait --for=condition=Ready node --all --timeout=120s >/dev/null

docker build -q -t hello:multi "$here/examples/app" >/dev/null
kind load docker-image hello:multi --name "$name" >/dev/null
k create namespace learn-03 >/dev/null
k -n learn-03 create deployment hello --image=hello:multi --replicas=3 >/dev/null
k -n learn-03 rollout status deploy/hello --timeout=120s >/dev/null

k -n learn-03 get pods -o custom-columns=NAME:.metadata.name,NODE:.spec.nodeName --no-headers
# The control-plane taint keeps app pods away from it.
k get nodes -o jsonpath='{range .items[*]}{.metadata.name}{" taints="}{.spec.taints}{"\n"}{end}'
