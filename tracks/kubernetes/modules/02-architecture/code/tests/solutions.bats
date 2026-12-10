#!/usr/bin/env bats
# Tests for the exercise solutions of kubernetes/02-architecture.
# Run from the code/ folder: bats tests

load helpers

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-02 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "exercise 1: every component of the chain left an event" {
  require_cluster
  run bash "$SOLUTIONS/01-event-chain.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  for source in deployment-controller replicaset-controller default-scheduler kubelet; do
    [[ "$output" == *"$source"* ]]
  done
}

@test "exercise 2: owners, then cascading delete" {
  require_cluster
  run bash "$SOLUTIONS/02-owners.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" =~ web-[a-z0-9]+-[a-z0-9]+\ +ReplicaSet ]]
  [[ "$output" =~ web-[a-z0-9]+\ +Deployment ]]
  [[ "${lines[-1]}" == "No resources found in learn-02 namespace." ]]
}

@test "exercise 3: Pending without scheduler, Running after restore" {
  require_cluster
  require_docker
  run bash "$SOLUTIONS/03-stop-scheduler.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  stopped="${output%%== scheduler restored*}"
  restored="${output#*== scheduler restored}"
  [ "$(grep -c Pending <<<"$stopped")" -eq 1 ]
  [[ "$stopped" == *"FailedScheduling events: 0"* ]]
  [ "$(grep -c Running <<<"$restored")" -eq 3 ]
  k -n kube-system wait --for=condition=Ready pod/kube-scheduler-learn-control-plane --timeout=120s
}

@test "exercise 4: stale resourceVersion is a Conflict" {
  require_cluster
  run bash "$SOLUTIONS/04-conflict.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"Error from server (Conflict)"*"the object has been modified"* ]]
}

@test "exercise 5: finalizer blocks deletion until removed" {
  require_cluster
  run bash "$SOLUTIONS/05-finalizer.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "${lines[0]}" =~ ^[0-9]{4}-[0-9]{2}-[0-9]{2}T.*Z\ \[\"example.com/block\"\]$ ]]
  [ "${lines[1]}" = 'Error from server (NotFound): configmaps "fin" not found' ]
}
