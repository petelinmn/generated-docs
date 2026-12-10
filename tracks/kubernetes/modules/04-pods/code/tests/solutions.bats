#!/usr/bin/env bats
# Tests for the exercise solutions of kubernetes/04-pods.
# Run from the code/ folder: bats tests

load helpers

NS=learn-04s

setup_file() {
  kubectl --context "$KUBE_CONTEXT" get --raw /readyz >/dev/null 2>&1 || return 0
  # A namespace of its own: the example tests use the same pod names.
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-04s --ignore-not-found --wait=true >/dev/null
  kubectl --context "$KUBE_CONTEXT" create namespace learn-04s >/dev/null
}

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-04s --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

apply() { k -n "$NS" apply -f "$SOLUTIONS/$1" >/dev/null; }
jp() { k -n "$NS" get pod "$1" -o jsonpath="$2"; }
wait_jp() { k -n "$NS" wait --for=jsonpath="$2"="$3" pod/"$1" --timeout="${4:-120s}" >/dev/null; }

@test "solutions are valid for Kubernetes $K8S_VERSION" {
  run validate "$SOLUTIONS"/*.yaml
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "exercise 1: Succeeded, Failed/3, restarting" {
  require_cluster
  apply 01-restart-policies.yaml
  wait_jp once '{.status.phase}' Succeeded
  wait_jp failnever '{.status.phase}' Failed
  [ "$(jp failnever '{.status.containerStatuses[0].state.terminated.reason} {.status.containerStatuses[0].state.terminated.exitCode}')" = "Error 3" ]
  for _ in $(seq 1 60); do
    [ "$(jp crash '{.status.containerStatuses[0].restartCount}')" -ge 1 ] && break
    sleep 2
  done
  [ "$(jp crash '{.status.containerStatuses[0].restartCount}')" -ge 1 ]
}

@test "exercise 2: shared localhost, same IP" {
  require_cluster
  apply 02-shared-localhost.yaml
  k -n "$NS" wait --for=condition=Ready pod/multi --timeout=180s >/dev/null
  sleep 3
  [[ "$(k -n "$NS" exec multi -c probe -- wget -qO- http://localhost:80)" =~ ^[0-9]{2}:[0-9]{2}:[0-9]{2}$ ]]
  [ "$(k -n "$NS" exec multi -c probe -- hostname -i)" = "$(k -n "$NS" exec multi -c web -- hostname -i)" ]
}

@test "exercise 3: init-demo runs, init-fail stays in Init" {
  require_cluster
  apply 03-init-containers.yaml
  k -n "$NS" wait --for=condition=Ready pod/init-demo --timeout=180s >/dev/null
  for _ in $(seq 1 60); do
    [ "$(jp init-fail '{.status.initContainerStatuses[0].restartCount}')" -ge 1 ] && break
    sleep 2
  done
  [ "$(jp init-fail '{.status.initContainerStatuses[0].restartCount}')" -ge 1 ]
  [ "$(jp init-fail '{.status.phase}')" = Pending ]
}

@test "exercise 4: delete times ~30 s, ~1 s, ~5 s" {
  require_cluster
  apply 04-termination.yaml
  for p in term-ignore term-trap term-short; do
    k -n "$NS" wait --for=condition=Ready pod/$p --timeout=180s >/dev/null
  done
  sleep 1
  for p in term-trap term-short term-ignore; do
    s=$(date +%s); k -n "$NS" delete pod $p >/dev/null; eval "t_${p//-/_}=$(( $(date +%s) - s ))"
  done
  [ "$t_term_trap" -le 4 ]
  [ "$t_term_short" -ge 4 ] && [ "$t_term_short" -le 12 ]
  [ "$t_term_ignore" -ge 28 ]
}

@test "exercise 5: sidecar 2/2, OOMKilled 137 Burstable" {
  require_cluster
  apply 05-sidecar-and-oom.yaml
  k -n "$NS" wait --for=condition=Ready pod/sidecar-demo --timeout=180s >/dev/null
  [ "$(jp sidecar-demo '{.status.initContainerStatuses[0].started}')" = true ]
  wait_jp oom '{.status.phase}' Failed
  [ "$(jp oom '{.status.containerStatuses[0].state.terminated.reason} {.status.containerStatuses[0].state.terminated.exitCode} {.status.qosClass}')" = "OOMKilled 137 Burstable" ]
}
