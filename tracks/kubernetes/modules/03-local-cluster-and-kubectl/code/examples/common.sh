# Shared settings for the scripts of kubernetes/03-local-cluster-and-kubectl; sourced, not run.
#
# Scripts address the cluster through an explicit --context: they work the same
# whatever your current context is, and never switch it.

# Git Bash on Windows: stop MSYS from rewriting /paths in arguments of Windows programs
# (kubectl, docker, kind) and use C:/... paths and temp files instead.
if [[ "$(uname -s)" == MINGW* || "$(uname -s)" == MSYS* ]]; then
  export MSYS_NO_PATHCONV=1
  TMPDIR="$(cygpath -m "${TEMP:-/tmp}")"
  export TMPDIR
fi

KIND_CLUSTER="${KIND_CLUSTER:-learn}"
CTX="${KUBE_CONTEXT:-kind-$KIND_CLUSTER}"
NS="${NS:-learn-03}"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && { pwd -W 2>/dev/null || pwd; })"

k() { kubectl --context "$CTX" "$@"; }

ensure_namespace() {
  k create namespace "$NS" --dry-run=client -o yaml | k apply -f - >/dev/null
}

# Builds hello:multi from app/ and copies it onto the kind node.
# Without `kind load` the kubelet looks for docker.io/library/hello and fails.
load_hello_image() {
  docker build -q -t hello:multi "$HERE/app" >/dev/null
  kind load docker-image hello:multi --name "$KIND_CLUSTER" >/dev/null 2>&1
}

# Recreates the hello pod from 01-pod.yaml and waits until it serves.
fresh_hello_pod() {
  ensure_namespace
  k -n "$NS" delete pod hello --ignore-not-found --now >/dev/null
  k -n "$NS" apply -f "$HERE/01-pod.yaml" >/dev/null
  k -n "$NS" wait --for=condition=Ready pod/hello --timeout=90s >/dev/null
}
