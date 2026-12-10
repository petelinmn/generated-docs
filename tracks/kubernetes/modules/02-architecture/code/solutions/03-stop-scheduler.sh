#!/usr/bin/env bash
# Solution: exercise 3 — without the scheduler a new pod stays Pending, silently.
#
# Module: kubernetes/02-architecture (exercises)
# Run:    bash solutions/03-stop-scheduler.sh   (from the code/ folder)
# WARNING: stops kube-scheduler. Only for the disposable kind cluster;
#          the script refuses other contexts and restores the manifest on exit.
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
require_kind
ensure_web
k -n "$NS" scale deploy/web --replicas=2 >/dev/null
k -n "$NS" rollout status deploy/web --timeout=120s >/dev/null

manifest=/etc/kubernetes/manifests/kube-scheduler.yaml
restore() {
  docker exec "$NODE" sh -c "[ -f /tmp/ks.yaml ] && mv /tmp/ks.yaml $manifest || true"
}
trap restore EXIT

docker exec "$NODE" mv "$manifest" /tmp/ks.yaml
# Wait until kubelet has really stopped the static pod (the text uses sleep 20).
for _ in $(seq 1 60); do
  k -n kube-system get pod "kube-scheduler-$NODE" >/dev/null 2>&1 || break
  sleep 1
done

k -n "$NS" scale deploy/web --replicas=3 >/dev/null
sleep 5
echo "== scheduler stopped"
k -n "$NS" get pods -l app=web -o custom-columns=NAME:.metadata.name,STATUS:.status.phase --no-headers
# FailedScheduling is emitted by the scheduler itself, so there is none.
echo "FailedScheduling events: $(k -n "$NS" get events --field-selector reason=FailedScheduling --no-headers 2>/dev/null | wc -l)"

restore
trap - EXIT
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "== scheduler restored"
k -n "$NS" get pods -l app=web -o custom-columns=NAME:.metadata.name,STATUS:.status.phase --no-headers
k -n "$NS" scale deploy/web --replicas=2 >/dev/null
