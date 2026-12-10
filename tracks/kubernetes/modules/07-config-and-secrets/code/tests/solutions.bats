#!/usr/bin/env bats
# Tests for the exercise solutions of kubernetes/07-config-and-secrets.
# Run from the code/ folder: bats tests

load helpers

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-07 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "exercise 1: APP_MODE and DB_PASSWORD" {
  require_cluster
  run bash "$SOLUTIONS/01-create-and-attach.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "$output" = $'APP_MODE=prod\nDB_PASSWORD=S3cr3t!' ]
}

@test "exercise 2: base64 in YAML, plain text after decoding, sizes in describe" {
  require_cluster
  run bash "$SOLUTIONS/02-base64.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"password: UzNjcjN0IQ=="*"username: YWRtaW4="* ]]
  [[ "$output" == *$'\nS3cr3t!\n'* ]]
  [[ "$output" =~ password:\ +7\ bytes ]]
  [[ "$output" =~ username:\ +5\ bytes ]]
}

@test "exercise 3: 0400 on pw.txt; file follows the edit, env does not" {
  require_cluster
  run bash "$SOLUTIONS/03-files-and-updates.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "${lines[0]}" = "-r-------- pw.txt" ]
  [ "${lines[1]}" = "nested" ]
  [[ "${lines[2]}" =~ ^volume\ updated\ to\ \'dev\'\ after\ ~[0-9]+s$ ]]
  [ "${lines[3]}" = "env still: prod" ]
}

@test "exercise 4: CreateContainerConfigError twice, optional runs, missing recovers" {
  require_cluster
  run bash "$SOLUTIONS/04-missing.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "${lines[0]}" = "missing CreateContainerConfigErrorPending" ]
  [ "${lines[1]}" = "badkey CreateContainerConfigErrorPending" ]
  [ "${lines[2]}" = "optional Running" ]
  [ "${lines[3]}" = 'missing: configmap "nope" not found' ]
  [ "${lines[4]}" = "badkey: couldn't find key nokey in ConfigMap learn-07/app-config" ]
  [[ "${lines[5]}" == "missing pod: Running after ~"* ]]
}

@test "exercise 5: same ReplicaSets and old value until rollout restart" {
  require_cluster
  run bash "$SOLUTIONS/05-deployment-rollout.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "${lines[0]}" = "RS count before=2 after=2" ]
  [ "${lines[1]}" = "MODE=dev" ]
  [ "${lines[2]}" = "after rollout restart: MODE=changed, RS count=3" ]
}
