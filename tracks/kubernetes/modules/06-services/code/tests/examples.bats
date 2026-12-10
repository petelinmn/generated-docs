#!/usr/bin/env bats
# Tests for the examples of kubernetes/06-services.
# Run from the code/ folder: bats tests

load helpers

setup_file() {
  kubectl --context "$KUBE_CONTEXT" get --raw /readyz >/dev/null 2>&1 || return 0
  for ns in learn-06 learn-06-b; do
    kubectl --context "$KUBE_CONTEXT" delete namespace $ns --ignore-not-found --wait=true >/dev/null
  done
}

teardown_file() {
  for ns in learn-06 learn-06-b; do
    kubectl --context "$KUBE_CONTEXT" delete namespace $ns --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
  done
}

@test "manifests are valid for Kubernetes $K8S_VERSION" {
  run validate "$EXAMPLES"/*.yaml
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "balancing over 3 pods, DNS names, SRV, stable ClusterIP, port-forward" {
  require_cluster
  run bash "$EXAMPLES/03-balancing-and-dns.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  eps="${output#*== endpoints*$'\n'}"; eps="${eps%%== 12 requests*}"
  [ "$(grep -c '^10\.244\.' <<<"$eps")" -eq 3 ]
  # All 12 answers came from web pods, and more than one pod answered.
  [ "$(grep -cE '^ +[0-9]+ hello from web-' <<<"$output")" -ge 2 ]
  for n in "web " web.learn-06 web.learn-06.svc web.learn-06.svc.cluster.local; do
    [[ "$output" =~ $n\ *hello\ from ]]
  done
  [[ "$output" == *"search learn-06.svc.cluster.local svc.cluster.local cluster.local"* ]]
  [[ "$output" == *"options ndots:5"* ]]
  [[ "$output" == *"service = 0 100 80 web.learn-06.svc.cluster.local"* ]]
  [[ "$output" =~ clusterIP\ before=([0-9.]+)\ after=([0-9.]+) ]]
  [ "${BASH_REMATCH[1]}" = "${BASH_REMATCH[2]}" ]
  [[ "${lines[-1]}" == "hello from web-"* ]]
}

@test "service types: NodePort works in the node, LB pending, headless and ExternalName" {
  require_cluster
  require_docker
  run bash "$EXAMPLES/05-service-types.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" =~ ext\ +ExternalName ]]
  [[ "$output" =~ web-headless\ +ClusterIP\ +None ]]
  [[ "$output" =~ web-lb\ +LoadBalancer ]]
  [[ "$output" =~ web-np\ +NodePort ]]
  [[ "$output" == *$'30080, called from inside the kind node\nhello from'* ]]
  [[ "$output" == *$'external: \nnodePort: 3'* ]]
  [[ "$output" == *$'one A record per ready pod\n3'* ]]
  [[ "$output" == *"canonical name = example.com"* ]]
  [[ "$output" == *"provided port is not in the valid range. The range of valid ports is 30000-32767"* ]]
}

@test "broken services: both refused; slices show no addresses vs port 8081; no ping" {
  require_cluster
  run bash "$EXAMPLES/07-troubleshoot.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  typo="${output#*== web-typo}"; typo="${typo%%== web-badport*}"
  bad="${output#*== web-badport}"; bad="${bad%%== compare*}"
  [[ "$typo" == *"Connection refused"* ]]
  [[ "$typo" == *"addresses= port="* ]]
  [[ "$bad" == *"Connection refused"* ]]
  [[ "$bad" =~ addresses=10\.244\.[0-9.]+.*\ port=8081 ]]
  [[ "$output" == *"app=web,pod-template-hash="* ]]
  [[ "$output" == *"100% packet loss"* ]]
}

@test "a pod that is not Ready is kept out of the endpoints" {
  require_cluster
  run bash "$EXAMPLES/08-readiness.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" =~ 1\ 0/1\ Running ]]
  [[ "$output" =~ 3\ 1/1\ Running ]]
  [[ "$output" == *"ready endpoints unchanged"* ]]
  [[ "${lines[-1]}" == "== rolled back" ]]
}

@test "service env vars for later pods; short name only in its namespace" {
  require_cluster
  run bash "$EXAMPLES/09-env-and-namespaces.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *$'WEB_SERVICE_HOST=<clusterIP>\nWEB_SERVICE_PORT=80'* ]]
  [[ "$output" == *"wget: bad address 'web'"* ]]
  [[ "$output" == *$'\nhello from\n'* ]]
  [[ "${lines[-1]}" == "search learn-06-b.svc.cluster.local svc.cluster.local cluster.local" ]]
}
