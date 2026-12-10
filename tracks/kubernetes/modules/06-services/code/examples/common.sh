# Shared settings for the scripts of kubernetes/06-services; sourced, not run.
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
NS="${NS:-learn-06}"
NODE="$KIND_CLUSTER-control-plane"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && { pwd -W 2>/dev/null || pwd; })"

k() { kubectl --context "$CTX" "$@"; }

# The app (3 nginx pods answering "hello from <pod>"), the client pod and Service web.
ensure_app() {
  k create namespace "$NS" --dry-run=client -o yaml | k apply -f - >/dev/null
  k -n "$NS" apply -f "$HERE/01-app.yaml" -f "$HERE/02-service.yaml" >/dev/null
  k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
  k -n "$NS" wait --for=condition=Ready pod/client --timeout=180s >/dev/null
}

# An HTTP GET from inside the cluster (the client pod has busybox wget). A failed request is
# part of the lesson (the error text is printed), so it must not stop a "set -e" script.
get() { k -n "$NS" exec client -- wget -qO- -T 3 "$1" 2>&1 || true; }

# nslookup from the client pod. busybox nslookup also asks for AAAA records and exits 1 when
# there are none (IPv4-only cluster), so the exit code is ignored and only the text is used.
lookup() { k -n "$NS" exec client -- nslookup "$@" 2>&1 || true; }

# Number of A records of the headless Service. Right after it is created the records are not
# there yet (they follow the EndpointSlice), so retry for up to 30 s until all 3 pods appear.
headless_count() {
  local n=0
  for _ in $(seq 1 30); do
    n=$(lookup web-headless | grep -c '^Address: 10\.244\.' || true)
    [ "$n" -ge 3 ] && break
    sleep 1
  done
  echo "$n"
}

# GET node-ip:30080 from inside the kind node. kube-proxy programs the NodePort rules a moment
# after the Service is created, so retry for up to 30 s.
nodeport_get() {
  local ip out=""
  ip=$(k get node "$NODE" -o jsonpath='{.status.addresses[?(@.type=="InternalIP")].address}')
  for _ in $(seq 1 30); do
    out=$(docker exec "$NODE" curl -s -m 3 "http://$ip:30080" || true)
    [ -n "$out" ] && break
    sleep 1
  done
  echo "$out"
}
