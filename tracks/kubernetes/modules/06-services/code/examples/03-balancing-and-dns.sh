#!/usr/bin/env bash
# Example: endpoints, load balancing, DNS names and a ClusterIP that outlives the pods.
#
# Module: kubernetes/06-services (basics, expert)
# Run:    bash examples/03-balancing-and-dns.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_app

echo "== endpoints: the IPs of ready pods"
k -n "$NS" get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{range .items[*].endpoints[*]}{.addresses[0]}{"\n"}{end}' | sort

echo "== 12 requests: kube-proxy picks a pod at random for each connection"
for _ in $(seq 1 12); do get http://web; done | sort | uniq -c

echo "== names that work inside the namespace (search list in resolv.conf)"
for n in web web.learn-06 web.learn-06.svc web.learn-06.svc.cluster.local; do
  printf '%-32s %s\n' "$n" "$(get "http://$n" | cut -d' ' -f1-2)"
done
k -n "$NS" exec client -- cat /etc/resolv.conf | grep -E '^(search|nameserver|options)'

echo "== SRV record of the named port"
lookup -type=SRV _http._tcp.web.learn-06.svc.cluster.local | grep 'service ='

echo "== ClusterIP survives replacing every pod"
before=$(k -n "$NS" get svc web -o jsonpath='{.spec.clusterIP}')
k -n "$NS" delete pod -l app=web --wait=true >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
after=$(k -n "$NS" get svc web -o jsonpath='{.spec.clusterIP}')
echo "clusterIP before=$before after=$after"

echo "== port-forward to the Service from your machine"
# kubectl directly, not the k() wrapper: $! must be kubectl itself, or kill leaves it running.
kubectl --context "$CTX" -n "$NS" port-forward svc/web 18086:80 >/dev/null &
pf=$!
trap 'kill $pf 2>/dev/null || true' EXIT
for _ in $(seq 1 40); do curl -fs localhost:18086 && break; sleep 0.25; done
