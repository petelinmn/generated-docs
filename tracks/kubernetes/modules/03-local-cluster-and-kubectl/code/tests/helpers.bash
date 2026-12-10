# Shared helpers for the bats tests in this folder.
# Every material's code/ keeps its own copy, so each one runs on its own.
#
# Requirements: Docker, kubectl, kind, kubeconform, bats (see the track overview).
# The cluster: `kind create cluster --name learn` (context kind-learn).
# Tests that need a missing tool or a stopped cluster are skipped, not failed.

KIND_CLUSTER="${KIND_CLUSTER:-learn}"
KUBE_CONTEXT="${KUBE_CONTEXT:-kind-$KIND_CLUSTER}"
# Validate manifests against the same Kubernetes version the kind node runs.
K8S_VERSION="${K8S_VERSION:-1.37.0}"
# kubeconform downloads JSON schemas once and reuses them from this folder.
KUBECONFORM_CACHE="${KUBECONFORM_CACHE:-$HOME/.cache/kubeconform}"

# Git Bash on Windows: kubectl, docker and kind are Windows programs. MSYS would rewrite
# arguments such as /version or /etc/kubernetes into C:/Program Files/Git/...,
# so turn that off and pass Windows-style paths (C:/...) explicitly.
if [[ "$(uname -s)" == MINGW* || "$(uname -s)" == MSYS* ]]; then
  export MSYS_NO_PATHCONV=1
  TMPDIR="$(cygpath -m "${TEMP:-/tmp}")"
  export TMPDIR
  KUBECONFORM_CACHE="$(cygpath -m "$KUBECONFORM_CACHE")"
  CODE_DIR="$(cd "$BATS_TEST_DIRNAME/.." && pwd -W)"
else
  CODE_DIR="$(cd "$BATS_TEST_DIRNAME/.." && pwd)"
fi
EXAMPLES="$CODE_DIR/examples"
SOLUTIONS="$CODE_DIR/solutions"

# kubectl pinned to the test cluster: a test never touches your current context.
k() { kubectl --context "$KUBE_CONTEXT" "$@"; }

require_tool() {
  command -v "$1" >/dev/null 2>&1 || skip "$1 is not installed"
}

require_docker() {
  require_tool docker
  docker info >/dev/null 2>&1 || skip "Docker daemon is not reachable"
}

require_cluster() {
  require_tool kubectl
  k get --raw /readyz >/dev/null 2>&1 || skip "cluster $KUBE_CONTEXT is not reachable: kind create cluster --name $KIND_CLUSTER"
}

# Offline check of manifests: strict mode rejects unknown and misspelled fields.
validate() {
  require_tool kubeconform
  mkdir -p "$KUBECONFORM_CACHE"
  kubeconform -strict -summary -kubernetes-version "$K8S_VERSION" \
    -cache "$KUBECONFORM_CACHE" "$@"
}

# Fresh namespace for a test file; the old one is removed first so reruns start clean.
recreate_namespace() {
  k delete namespace "$1" --ignore-not-found --wait=true >/dev/null
  k create namespace "$1" >/dev/null
}

# Puts a locally built image onto the kind node, so pods start without a registry.
kind_load() {
  require_tool kind
  kind load docker-image "$1" --name "$KIND_CLUSTER" >/dev/null
}
