#!/usr/bin/env bats
# Tests for the examples of kubernetes/03-local-cluster-and-kubectl.
# Run from the code/ folder: bats tests

load helpers

setup_file() {
  kubectl --context "$KUBE_CONTEXT" get --raw /readyz >/dev/null 2>&1 || return 0
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-03 --ignore-not-found --wait=true >/dev/null
}

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-03 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "pod manifest is valid for Kubernetes $K8S_VERSION" {
  # 06-kind-multi.yaml is a kind config, not a Kubernetes object: not validated here.
  run validate "$EXAMPLES/01-pod.yaml"
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "first pod: ErrImagePull, then Running after kind load; logs, port-forward, labels" {
  require_cluster
  require_docker
  require_tool kind
  run bash "$EXAMPLES/02-first-pod.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" =~ status:\ (ErrImagePull|ImagePullBackOff) ]]
  [[ "$output" == *"listening on :8080"* ]]
  # Inside a pod the hostname is the pod name.
  [[ "$output" == *"Hello from hello"* ]]
  [[ "$output" == *"pod/hello"* ]]
  [[ "$output" == *"No resources found in learn-03 namespace."* ]]
}

@test "create is not idempotent, apply is; diff shows a forbidden change" {
  require_cluster
  require_docker
  require_tool kind
  run bash "$EXAMPLES/03-create-vs-apply.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"pod/hello created"* ]]
  [[ "$output" == *'(AlreadyExists)'*'pods "hello" already exists'* ]]
  [[ "$output" == *"missing the kubectl.kubernetes.io/last-applied-configuration annotation"* ]]
  [[ "$output" == *"pod/hello configured"* ]]
  [[ "$output" == *"pod/hello unchanged"* ]]
  [[ "$output" == *"Forbidden: pod updates may not change fields other than"* ]]
  [[ "$output" == *'+     "ContainerPort": 8081'* ]]
}

@test "dry-run, explain and output formats" {
  require_cluster
  run bash "$EXAMPLES/04-output-formats.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"kind: Deployment"* ]]
  [[ "$output" == *"deployment.apps/demo created (server dry run)"* ]]
  [[ "$output" == *'deployments.apps "demo" not found'* ]]
  [[ "$output" == *"FIELD: rollingUpdate <RollingUpdateDeployment>"* ]]
  [[ "$output" == *"etcd-learn-control-plane"$'\t'"learn-control-plane"* ]]
  [[ "${lines[-1]}" == "learn-03" ]]
}

@test "kubeconfig: merged files and a per-context namespace, on a scratch copy" {
  require_cluster
  require_tool kind
  before="$(kubectl config view --raw 2>/dev/null | sha256sum)"
  run bash "$EXAMPLES/05-kubeconfig.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"kind-learn"*"other"* ]]
  [[ "$output" == *$'\nlearn-03\n'* ]]
  # The real kubeconfig is byte-for-byte the same.
  [ "$(kubectl config view --raw 2>/dev/null | sha256sum)" = "$before" ]
}

@test "kubectl finds plugins on PATH" {
  require_tool kubectl
  # PATH entries are separated by ":", so a C:/... path must be turned into /c/... first.
  local dir="$EXAMPLES/07-kubectl-plugin"
  command -v cygpath >/dev/null && dir="$(cygpath -u "$dir")"
  PATH="$dir:$PATH" run kubectl hello a b
  [ "$status" -eq 0 ]
  # On Windows kubectl runs kubectl-hello.cmd, which ends lines with CRLF.
  [ "${output%$'\r'}" = "plugin hello, args: a b" ]
}

@test "pitfalls: get all hides ConfigMaps, a bare pod stays deleted" {
  require_cluster
  require_docker
  require_tool kind
  run bash "$EXAMPLES/08-pitfalls.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  all="${output#*get all skips*}"; all="${all%%configmap/cm1*}"
  [[ "$all" == *"pod/hello"* ]]
  [[ "$all" != *"configmap"* ]]
  [[ "$output" == *"configmap/cm1"* ]]
  [[ "${lines[-1]}" == "No resources found in learn-03 namespace." ]]
}
