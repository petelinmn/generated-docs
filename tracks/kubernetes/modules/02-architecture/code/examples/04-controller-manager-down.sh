#!/usr/bin/env bash
# Example: with controller-manager stopped there is no self-healing and the status goes stale.
#
# Module: kubernetes/02-architecture (advanced)
# Run:    bash examples/04-controller-manager-down.sh   (from the code/ folder)
# WARNING: stops a control-plane component. Only for the disposable kind cluster;
#          the script refuses other contexts and restores the manifest on exit.
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
require_kind
ensure_web

manifest=/etc/kubernetes/manifests/kube-controller-manager.yaml
restore() {
  docker exec "$NODE" sh -c "[ -f /tmp/kcm.yaml ] && mv /tmp/kcm.yaml $manifest || true"
}
# Whatever happens (error, Ctrl+C), the component comes back.
trap restore EXIT

# kubelet watches this folder: a removed file means "stop that static pod".
docker exec "$NODE" mv "$manifest" /tmp/kcm.yaml
for _ in $(seq 1 60); do
  k -n kube-system get pod "kube-controller-manager-$NODE" >/dev/null 2>&1 || break
  sleep 1
done

victim=$(k -n "$NS" get pods -l app=web -o jsonpath='{.items[0].metadata.name}')
k -n "$NS" delete pod "$victim" --wait=true >/dev/null
sleep 5
echo "pods: $(k -n "$NS" get pods -l app=web --no-headers | wc -l)"
# The status is written by the (stopped) controller, so it still says 2 ready.
echo "deployment says ready: $(k -n "$NS" get deploy web -o jsonpath='{.status.readyReplicas}')"

restore
trap - EXIT
# rollout status is useless here: it reads the same stale status. Count the pods instead,
# while the restarted controller-manager takes its lease and catches up.
for _ in $(seq 1 120); do
  [ "$(k -n "$NS" get pods -l app=web --no-headers | wc -l)" -ge 2 ] && break
  sleep 1
done
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "after restore pods: $(k -n "$NS" get pods -l app=web --no-headers | wc -l)"
