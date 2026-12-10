#!/usr/bin/env bats
# Tests for the exercise solutions of kubernetes/03-local-cluster-and-kubectl.
# Run from the code/ folder: bats tests
# The multi-node test creates a second cluster (1-2 minutes): LEARN_SLOW=1 bats tests

load helpers

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-03 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "exercise 1: the pod answers through port-forward" {
  require_cluster
  require_docker
  require_tool kind
  run bash "$SOLUTIONS/01-first-pod.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "${lines[0]}" = "pod/hello condition met" ]
  [ "${lines[1]}" = "Hello from hello" ]
}

@test "exercise 2: namespace from the context, real kubeconfig untouched" {
  require_cluster
  require_tool kind
  k get pod -n learn-03 hello >/dev/null 2>&1 || skip "needs the pod from exercise 1"
  before="$(kubectl config view --raw 2>/dev/null | sha256sum)"
  run bash "$SOLUTIONS/02-contexts.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *'Context "kind-learn" modified.'*"pod/hello"* ]]
  [[ "${lines[-1]}" == "No resources found in default namespace." ]]
  [ "$(kubectl config view --raw 2>/dev/null | sha256sum)" = "$before" ]
}

@test "exercise 3: AlreadyExists, configured, unchanged, Forbidden" {
  require_cluster
  require_docker
  require_tool kind
  run bash "$SOLUTIONS/03-create-apply-diff.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"pod/hello created"*"AlreadyExists"*"pod/hello configured"*"pod/hello unchanged"* ]]
  [[ "$output" == *"Forbidden"* ]]
}

@test "exercise 4: generated Deployment runs; jsonpath and custom-columns" {
  require_cluster
  run bash "$SOLUTIONS/04-generate-and-output.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"deployment.apps/demo created"* ]]
  [[ "$output" =~ demo-[a-z0-9]+-[a-z0-9]+$'\t'[0-9]+\.[0-9]+\.[0-9]+\.[0-9]+ ]]
  [[ "$output" =~ demo-[a-z0-9]+-[a-z0-9]+\ +nginx:1\.29\ +learn-control-plane ]]
}

@test "exercise 5: replicas land on workers, control plane is tainted" {
  [ "${LEARN_SLOW:-0}" = 1 ] || skip "creates a second cluster; run with LEARN_SLOW=1"
  require_docker
  require_tool kind
  before="$(kubectl config view --raw 2>/dev/null | sha256sum)"
  run bash "$SOLUTIONS/05-multi-node.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [ "$(grep -c 'learn-multi-worker' <<<"$output")" -ge 5 ]   # 3 pods + 2 node lines
  ! grep -qE '^hello-[^ ]+ +learn-multi-control-plane$' <<<"$output"
  [[ "$output" == *'learn-multi-control-plane taints=[{"effect":"NoSchedule","key":"node-role.kubernetes.io/control-plane"}]'* ]]
  # The cluster is gone and ~/.kube/config is as before.
  ! kind get clusters 2>/dev/null | grep -qx learn-multi
  [ "$(kubectl config view --raw 2>/dev/null | sha256sum)" = "$before" ]
}
