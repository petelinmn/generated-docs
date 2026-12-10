# Shared settings for the scripts of kubernetes/02-architecture; sourced, not run.
#
# Every script talks to one cluster through an explicit --context,
# so running an example never changes or uses your current kubectl context.

# Git Bash on Windows: stop MSYS from rewriting /paths in arguments of Windows programs
# (kubectl, docker, kind) and use C:/... paths and temp files instead.
if [[ "$(uname -s)" == MINGW* || "$(uname -s)" == MSYS* ]]; then
  export MSYS_NO_PATHCONV=1
  TMPDIR="$(cygpath -m "${TEMP:-/tmp}")"
  export TMPDIR
fi

KIND_CLUSTER="${KIND_CLUSTER:-learn}"
CTX="${KUBE_CONTEXT:-kind-$KIND_CLUSTER}"
NS="${NS:-learn-02}"
# kind runs each node as a Docker container named <cluster>-<role>.
NODE="$KIND_CLUSTER-control-plane"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && { pwd -W 2>/dev/null || pwd; })"

k() { kubectl --context "$CTX" "$@"; }

ensure_namespace() {
  k create namespace "$NS" --dry-run=client -o yaml | k apply -f - >/dev/null
}

# The Deployment most examples observe: applied idempotently, then waited for.
ensure_web() {
  ensure_namespace
  k -n "$NS" apply -f "$HERE/01-web-deployment.yaml" >/dev/null
  k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
}

# Scripts that stop control-plane parts refuse to touch anything but a kind cluster.
require_kind() {
  if [[ "$CTX" != kind-* ]] || ! docker inspect "$NODE" >/dev/null 2>&1; then
    echo "refusing: $CTX is not a disposable kind cluster with node $NODE" >&2
    exit 1
  fi
}
