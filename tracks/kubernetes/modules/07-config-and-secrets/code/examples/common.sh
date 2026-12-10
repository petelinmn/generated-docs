# Shared settings for the scripts of kubernetes/07-config-and-secrets; sourced, not run.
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
NS="${NS:-learn-07}"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && { pwd -W 2>/dev/null || pwd; })"

k() { kubectl --context "$CTX" "$@"; }

# Creates the namespace; if a previous run is still deleting it, waits for that first.
ensure_ns() {
  if [ "$(k get ns "$NS" -o jsonpath='{.status.phase}' 2>/dev/null)" = Terminating ]; then
    k wait --for=delete "ns/$NS" --timeout=180s >/dev/null
  fi
  k create namespace "$NS" --dry-run=client -o yaml | k apply -f - >/dev/null
}

# ConfigMaps app-config and from-env and Secret db, recreated so every script starts clean.
fresh_objects() {
  ensure_ns
  k -n "$NS" delete cm app-config from-env --ignore-not-found >/dev/null
  k -n "$NS" delete secret db --ignore-not-found >/dev/null
  k -n "$NS" apply -f "$HERE/01-config.yaml" >/dev/null
}

# (Re)creates a pod from a manifest and waits until it is Ready.
fresh_pod() {
  k -n "$NS" delete -f "$1" --ignore-not-found --wait=true >/dev/null
  k -n "$NS" apply -f "$1" >/dev/null
  k -n "$NS" wait --for=condition=Ready -f "$1" --timeout=180s >/dev/null
}

# Prints $MODE from a pod of Deployment web that is not being deleted. "exec deploy/web" may pick
# an old pod that is still terminating ("sleep" as PID 1 ignores SIGTERM and waits for the grace period).
web_mode() {
  local pod
  pod=$(k -n "$NS" get pods -l app=web -o go-template \
    --template='{{range .items}}{{if not .metadata.deletionTimestamp}}{{.metadata.name}}{{"\n"}}{{end}}{{end}}' | tail -1)
  k -n "$NS" exec "$pod" -- sh -c 'echo $MODE'
}
