# Shared settings for the scripts of kubernetes/05-deployments; sourced, not run.
#
# Every script uses an explicit --context, so your current kubectl context is never used.

# Git Bash on Windows: stop MSYS from rewriting /paths in arguments of Windows programs
# (kubectl, docker, kind) and use C:/... paths and temp files instead.
if [[ "$(uname -s)" == MINGW* || "$(uname -s)" == MSYS* ]]; then
  export MSYS_NO_PATHCONV=1
  TMPDIR="$(cygpath -m "${TEMP:-/tmp}")"
  export TMPDIR
fi

KIND_CLUSTER="${KIND_CLUSTER:-learn}"
CTX="${KUBE_CONTEXT:-kind-$KIND_CLUSTER}"
NS="${NS:-learn-05}"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && { pwd -W 2>/dev/null || pwd; })"

k() { kubectl --context "$CTX" "$@"; }

# A clean web Deployment (nginx:1.28, 3 replicas): each script starts from revision 1.
fresh_web() {
  k create namespace "$NS" --dry-run=client -o yaml | k apply -f - >/dev/null
  k -n "$NS" delete deployment web --ignore-not-found --wait=true >/dev/null
  k -n "$NS" wait --for=delete pod -l app=web --timeout=120s >/dev/null 2>&1 || true
  k -n "$NS" apply -f "$HERE/01-web.yaml" >/dev/null
  k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
}

# ReplicaSets as "name image desired current ready", oldest first.
rs_table() {
  k -n "$NS" get rs -l app=web --sort-by=.metadata.creationTimestamp --no-headers \
    -o custom-columns=NAME:.metadata.name,IMAGE:.spec.template.spec.containers[0].image,DESIRED:.spec.replicas,CURRENT:.status.replicas,READY:.status.readyReplicas
}
