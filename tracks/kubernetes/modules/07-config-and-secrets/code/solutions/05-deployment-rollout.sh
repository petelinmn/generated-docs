#!/usr/bin/env bash
# Solution: exercise 5 — a ConfigMap edit reaches a Deployment only through a new rollout.
#
# Module: kubernetes/07-config-and-secrets (exercises)
# Run:    bash solutions/05-deployment-rollout.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_objects
# The state exercise 3 leaves behind: MODE=dev.
k -n "$NS" patch cm app-config -p '{"data":{"MODE":"dev"}}' >/dev/null
k -n "$NS" delete deployment web --ignore-not-found --wait=true >/dev/null
k -n "$NS" create deployment web --image=alpine:3.22 -- sleep 3600 >/dev/null
# Copies the keys into the template as valueFrom references (invalid names such as nginx.conf
# are renamed, with a warning) — a template change, so this is already the second ReplicaSet.
k -n "$NS" set env deploy/web --from=configmap/app-config >/dev/null 2>&1
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null

before=$(k -n "$NS" get rs -l app=web --no-headers | wc -l)
k -n "$NS" patch cm app-config -p '{"data":{"MODE":"changed"}}' >/dev/null
sleep 5
echo "RS count before=$before after=$(k -n "$NS" get rs -l app=web --no-headers | wc -l)"
echo "MODE=$(web_mode)"

# restart writes kubectl.kubernetes.io/restartedAt into the template: a new ReplicaSet, new pods.
k -n "$NS" rollout restart deploy/web >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "after rollout restart: MODE=$(web_mode), RS count=$(k -n "$NS" get rs -l app=web --no-headers | wc -l)"
