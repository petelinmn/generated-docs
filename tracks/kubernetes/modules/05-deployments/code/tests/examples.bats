#!/usr/bin/env bats
# Tests for the examples of kubernetes/05-deployments.
# Run from the code/ folder: bats tests

load helpers

setup_file() {
  kubectl --context "$KUBE_CONTEXT" get --raw /readyz >/dev/null 2>&1 || return 0
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-05 --ignore-not-found --wait=true >/dev/null
  kubectl --context "$KUBE_CONTEXT" create namespace learn-05 >/dev/null
}

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-05 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "manifests are valid for Kubernetes $K8S_VERSION (schema only)" {
  # 03 passes the schema on purpose: only the API server knows the 0/0 rule.
  run validate "$EXAMPLES"/*.yaml
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "API server fills in the strategy defaults" {
  require_cluster
  k -n learn-05 apply -f "$EXAMPLES/01-web.yaml" >/dev/null
  run k -n learn-05 get deploy web -o jsonpath='{.spec.strategy.rollingUpdate.maxSurge} {.spec.strategy.rollingUpdate.maxUnavailable} {.spec.revisionHistoryLimit} {.spec.progressDeadlineSeconds}'
  echo "$output"
  [ "$output" = "25% 25% 10 600" ]
}

@test "maxSurge 0 + maxUnavailable 1 is accepted" {
  require_cluster
  run k -n learn-05 apply --dry-run=server -f "$EXAMPLES/02-max-surge-zero.yaml"
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "maxSurge 0 + maxUnavailable 0 is rejected by the API server" {
  require_cluster
  run k -n learn-05 apply --dry-run=server -f "$EXAMPLES/03-surge-and-unavailable-zero.yaml"
  echo "$output"
  [ "$status" -ne 0 ]
  [[ "$output" == *"may not be 0 when"* ]]
}

@test "history: change-cause, undo renumbers revisions, --record warns" {
  require_cluster
  run bash "$EXAMPLES/04-history.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  after_update="${output#*== history after the update}"; after_update="${after_update%%== revision 2*}"
  [[ "$after_update" =~ 1\ +\<none\> ]]
  [[ "$after_update" =~ 2\ +to\ 1\.29 ]]
  [[ "$output" == *"Image:	nginx:1.29"* || "$output" =~ Image:[[:space:]]+nginx:1\.29 ]]
  after_undo="${output#*== history after undo}"; after_undo="${after_undo%%== --record*}"
  # Revision 1 is gone: its ReplicaSet came back as revision 3.
  [[ ! "$after_undo" =~ (^|$'\n')1\  ]]
  [[ "$after_undo" =~ 3\ +\<none\> ]]
  [[ "${output#*== --record}" == *"--record has been deprecated"* ]]
}

@test "rollout restart adds restartedAt; selector is immutable" {
  require_cluster
  run bash "$EXAMPLES/05-restart-and-selector.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *'deployment.apps/web restarted'* ]]
  [[ "$output" == *'{"kubectl.kubernetes.io/restartedAt":"'* ]]
  [[ "$output" == *"replicasets: 2"* ]]
  [[ "$output" == *'The Deployment "web" is invalid'* ]]
  [[ "$output" == *'`selector` does not match template `labels`'* ]]
}
