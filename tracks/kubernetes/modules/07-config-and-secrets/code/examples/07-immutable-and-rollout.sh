#!/usr/bin/env bash
# Example: immutable ConfigMaps, and why editing a ConfigMap does not roll a Deployment.
#
# Module: kubernetes/07-config-and-secrets (advanced)
# Run:    bash examples/07-immutable-and-rollout.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
fresh_objects

echo "== immutable"
k -n "$NS" delete cm frozen --ignore-not-found >/dev/null
k -n "$NS" create configmap frozen --from-literal=a=1 >/dev/null
k -n "$NS" patch cm frozen -p '{"immutable":true}' >/dev/null
k -n "$NS" patch cm frozen -p '{"data":{"a":"2"}}' 2>&1 || true
# The flag is one-way: delete and recreate (better: publish a new name, app-config-v2).
k -n "$NS" patch cm frozen -p '{"immutable":false}' 2>&1 || true

echo "== a Deployment does not notice ConfigMap edits"
k -n "$NS" delete deployment web --ignore-not-found --wait=true >/dev/null
k -n "$NS" create deployment web --image=alpine:3.22 -- sleep 3600 >/dev/null
# set env --from copies the keys into the template; invalid names get renamed (with a warning).
k -n "$NS" set env deploy/web --from=configmap/app-config 2>&1 | grep -i warning || true
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
before=$(k -n "$NS" get rs -l app=web --no-headers | wc -l)
k -n "$NS" patch cm app-config -p '{"data":{"MODE":"changed"}}' >/dev/null
sleep 5
echo "RS count before=$before after=$(k -n "$NS" get rs -l app=web --no-headers | wc -l)"
echo "MODE=$(web_mode)"
