#!/usr/bin/env bash
# Solution: exercise 5 — kube-proxy's iptables rules and a never-ready pod.
#
# Module: kubernetes/06-services (exercises)
# Run:    bash solutions/05-kube-proxy-and-readiness.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_app

echo "== iptables rules of Service web on the node"
# 3 pods: the 1st rule fires with p=1/3, the 2nd takes half of the remaining 2/3,
# the 3rd (no condition) gets the rest — a third each.
docker exec "$NODE" sh -c "iptables-save -t nat | grep 'learn-06/web:http ->' | grep -- '-A KUBE-SVC-'" \
  | grep -o -- '-> [0-9.:]*" .*-j' | sed 's/ -m comment.*//; s/-m statistic --mode random //'

echo "== a readiness probe that never passes"
k -n "$NS" patch deploy web --type=json -p '[{"op":"add","path":"/spec/template/spec/containers/0/readinessProbe","value":{"httpGet":{"path":"/ready","port":80},"periodSeconds":2}}]' >/dev/null
sleep 15
k -n "$NS" get pods -l app=web --no-headers | awk '{print $2}' | sort | uniq -c
echo "ready endpoints: $(k -n "$NS" get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{.items[*].endpoints[?(@.conditions.ready==true)].addresses[0]}' | wc -w)"
k -n "$NS" rollout undo deploy/web >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
