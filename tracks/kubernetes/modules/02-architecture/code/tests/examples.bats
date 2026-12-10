#!/usr/bin/env bats
# Tests for the examples of kubernetes/02-architecture.
# Run from the code/ folder: bats tests
# Cluster tests are skipped unless the kind cluster "learn" is running.

load helpers

setup_file() {
  kubectl --context "$KUBE_CONTEXT" get --raw /readyz >/dev/null 2>&1 || return 0
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-02 --ignore-not-found --wait=true >/dev/null
}

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-02 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "manifests are valid for Kubernetes $K8S_VERSION" {
  run validate "$EXAMPLES"/*.yaml
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "control plane: static pods, readyz and version" {
  require_cluster
  require_docker
  run bash "$EXAMPLES/02-control-plane.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"kube-apiserver-learn-control-plane"* ]]
  [[ "$output" == *"kube-scheduler.yaml"* ]]
  [[ "$output" == *"[+]ping ok"* ]]
  [[ "$output" == *'"gitVersion": "v1.37'* ]]
}

@test "self-healing: a deleted pod is replaced" {
  require_cluster
  run bash "$EXAMPLES/03-self-healing.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  victim="${lines[0]#deleting }"
  # Two pods again, and the deleted one is not among them.
  [ "${#lines[@]}" -eq 3 ]
  [[ "$output" != *"$victim "* ]]
}

@test "controller-manager down: no replacement, stale status, recovery after restore" {
  require_cluster
  require_docker
  run bash "$EXAMPLES/04-controller-manager-down.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"pods: 1"* ]]
  [[ "$output" == *"deployment says ready: 2"* ]]
  [[ "$output" == *"after restore pods: 2"* ]]
  # The component is back on the node.
  k -n kube-system wait --for=condition=Ready pod/kube-controller-manager-learn-control-plane --timeout=120s
}

@test "API lists are paged" {
  require_cluster
  run bash "$EXAMPLES/05-api-paging.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"/api/v1/namespaces/learn-02/pods?limit=500"* ]]
  [[ "$output" == *'"remainingItemCount":1'* ]]
  [[ "$output" == *"continue token: present"* ]]
}

@test "etcd keeps objects under /registry as protobuf" {
  require_cluster
  run bash "$EXAMPLES/06-etcd-keys.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"/registry/deployments/learn-02/web"* ]]
  [[ "$output" == *"/registry/pods/learn-02/web-"* ]]
  [[ "$output" == *'k   8   s  \0'* ]]
}

@test "nodeName bypasses the scheduler: no Scheduled event" {
  require_cluster
  k create namespace learn-02 --dry-run=client -o yaml | k apply -f - >/dev/null
  k -n learn-02 apply -f "$EXAMPLES/07-manual-nodename.yaml" >/dev/null
  k -n learn-02 wait --for=condition=Ready pod/manual --timeout=180s
  run k -n learn-02 get events --field-selector involvedObject.name=manual -o jsonpath='{range .items[*]}{.reason}/{.source.component} {end}'
  echo "$output"
  [[ "$output" == *"Started/kubelet"* ]]
  [[ "$output" != *"Scheduled"* ]]
  k -n learn-02 delete pod manual --wait=false >/dev/null
}
