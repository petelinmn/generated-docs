#!/usr/bin/env bash
# Example: a pod that is not Ready gets no traffic — and a rollout stops on it.
#
# Module: kubernetes/06-services (advanced, expert)
# Run:    bash examples/08-readiness.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_app
old=$(k -n "$NS" get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{.items[*].endpoints[*].addresses[0]}' | tr ' ' '\n' | sort)

# /ready does not exist in nginx (404), so the probe never passes.
k -n "$NS" patch deploy web --type=json -p '[{"op":"add","path":"/spec/template/spec/containers/0/readinessProbe","value":{"httpGet":{"path":"/ready","port":80},"periodSeconds":2}}]' >/dev/null
sleep 15
echo "== pods: the new one runs but is not ready"
k -n "$NS" get pods -l app=web --no-headers | awk '{print $2, $3}' | sort | uniq -c
now=$(k -n "$NS" get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{.items[*].endpoints[?(@.conditions.ready==true)].addresses[0]}' | tr ' ' '\n' | sort)
[ "$old" = "$now" ] && echo "ready endpoints unchanged: the old 3 pods"

k -n "$NS" rollout undo deploy/web >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "== rolled back"
