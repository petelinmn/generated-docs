#!/usr/bin/env bats
# Tests for the exercise solutions of kubernetes/06-services.
# Run from the code/ folder: bats tests

load helpers

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-06 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "exercise 1: ClusterIP service, 3 endpoints, several pods answer" {
  require_cluster
  run bash "$SOLUTIONS/01-first-service.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "${lines[0]}" =~ ^web\ 10\.96\.[0-9.]+\ 80/TCP\ app=web$ ]]
  [[ "${lines[1]}" =~ ^web-[a-z0-9]+\ IPv4\ 80$ ]]
  [ "$(grep -cE '^ +[0-9]+ hello from web-' <<<"$output")" -ge 2 ]
}

@test "exercise 2: all four names resolve; CoreDNS at 10.96.0.10" {
  require_cluster
  run bash "$SOLUTIONS/02-dns-names.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "$(grep -c ' -> hello from web-' <<<"$output")" -eq 4 ]
  [[ "$output" == *"nameserver 10.96.0.10"* ]]
  [[ "$output" == *"Name:	web.learn-06.svc.cluster.local"* || "$output" =~ Name:[[:space:]]+web\.learn-06\.svc\.cluster\.local ]]
}

@test "exercise 3: same ClusterIP; typo has no endpoints, badport has port 8081" {
  require_cluster
  run bash "$SOLUTIONS/03-stable-address-and-breakages.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "${lines[0]#before: }" = "${lines[1]#after:  }" ]
  [[ "$output" == *"web-typo: wget: can't connect to remote host"*"Connection refused"* ]]
  [[ "$output" == *"web-typo endpoints:  port="* ]]
  [[ "$output" =~ web-badport\ endpoints:\ 10\.244\.[0-9.\ ]+port=8081 ]]
}

@test "exercise 4: NodePort, 3 headless addresses, CNAME" {
  require_cluster
  require_docker
  run bash "$SOLUTIONS/04-other-types.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "${lines[0]}" == "nodeport: hello from web-"* ]]
  [ "${lines[1]}" = "headless addresses: 3" ]
  [ "${lines[2]}" = "canonical name = example.com" ]
}

@test "exercise 5: probabilities 1/3, 1/2, rest; unready pod outside endpoints" {
  require_cluster
  require_docker
  run bash "$SOLUTIONS/05-kube-proxy-and-readiness.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  rules="${output#*on the node$'\n'}"; rules="${rules%%== a readiness*}"
  [ "$(grep -c '^-> 10\.244\.' <<<"$rules")" -eq 3 ]
  [[ "$(sed -n 1p <<<"$rules")" == *"--probability 0.333"* ]]
  [[ "$(sed -n 2p <<<"$rules")" == *"--probability 0.5"* ]]
  [[ "$(sed -n 3p <<<"$rules")" != *probability* ]]
  [[ "$output" =~ 1\ 0/1 ]]
  [[ "$output" == *"ready endpoints: 3"* ]]
}
