#!/usr/bin/env bats
# Tests for the examples of kubernetes/04-pods.
# Run from the code/ folder: bats tests   (about 2 minutes: termination tests wait on purpose)
# Cluster tests are skipped unless the kind cluster "learn" is running.

load helpers

NS=learn-04

setup_file() {
  kubectl --context "$KUBE_CONTEXT" get --raw /readyz >/dev/null 2>&1 || return 0
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-04 --ignore-not-found --wait=true >/dev/null
  kubectl --context "$KUBE_CONTEXT" create namespace learn-04 >/dev/null
}

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-04 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

apply() { k -n "$NS" apply -f "$EXAMPLES/$1" >/dev/null; }
# Field of a pod, e.g. jp once '{.status.phase}'.
jp() { k -n "$NS" get pod "$1" -o jsonpath="$2"; }
# Waits until a jsonpath expression equals a value (kubectl wait supports this since 1.23).
wait_jp() { k -n "$NS" wait --for=jsonpath="$2"="$3" pod/"$1" --timeout="${4:-120s}" >/dev/null; }
# Seconds a blocking delete takes.
delete_seconds() {
  local s; s=$(date +%s)
  k -n "$NS" delete pod "$1" --wait=true >/dev/null
  echo $(( $(date +%s) - s ))
}

@test "manifests are valid for Kubernetes $K8S_VERSION" {
  run validate "$EXAMPLES"/*.yaml
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "web: Ready conditions and API defaults" {
  require_cluster
  apply 01-web.yaml
  k -n "$NS" wait --for=condition=Ready pod/web --timeout=180s >/dev/null
  run jp web '{range .status.conditions[*]}{.type}={.status} {end}'
  echo "$output"
  for c in PodReadyToStartContainers Initialized Ready ContainersReady PodScheduled; do
    [[ "$output" == *"$c=True"* ]]
  done
  run jp web '{.status.qosClass} {.spec.restartPolicy} {.spec.dnsPolicy} {.spec.terminationGracePeriodSeconds}'
  echo "$output"
  [ "$output" = "BestEffort Always ClusterFirst 30" ]
}

@test "restart policies: Succeeded, Failed with exit 3, and endless restarts" {
  require_cluster
  apply 02-restart-policies.yaml
  wait_jp once '{.status.phase}' Succeeded
  wait_jp failnever '{.status.phase}' Failed
  [ "$(jp once '{.status.containerStatuses[0].state.terminated.reason}')" = Completed ]
  [ "$(jp failnever '{.status.containerStatuses[0].state.terminated.exitCode}')" = 3 ]
  # crash keeps being restarted, so its phase never leaves Running.
  for _ in $(seq 1 60); do
    [ "$(jp crash '{.status.containerStatuses[0].restartCount}')" -ge 1 ] && break
    sleep 2
  done
  [ "$(jp crash '{.status.containerStatuses[0].restartCount}')" -ge 1 ]
  [ "$(jp crash '{.status.phase}')" = Running ]
  [ "$(jp crash '{.status.containerStatuses[0].lastState.terminated.exitCode}')" = 1 ]
  [ "$(k -n "$NS" logs crash)" = boom ]
}

@test "multi-container pod: one localhost and IP, shared volume, separate filesystems" {
  require_cluster
  apply 03-multi-container.yaml
  k -n "$NS" wait --for=condition=Ready pod/multi --timeout=180s >/dev/null
  sleep 3   # let writer produce index.html
  [[ "$(k -n "$NS" exec multi -c probe -- wget -qO- http://localhost:80)" =~ ^[0-9]{2}:[0-9]{2}:[0-9]{2}$ ]]
  ip_probe=$(k -n "$NS" exec multi -c probe -- hostname -i)
  [ "$ip_probe" = "$(k -n "$NS" exec multi -c web -- hostname -i)" ]
  [ "$(k -n "$NS" exec multi -c web -- sh -c 'echo $POD_NAME $POD_IP')" = "multi $ip_probe" ]
  run k -n "$NS" exec multi -c probe -- ls /usr/share/nginx
  echo "$output"
  [ "$status" -ne 0 ]
  run k -n "$NS" logs multi
  echo "$output"
  [[ "$output" == *'Defaulted container "web" out of: web, writer, probe'* ]]
}

@test "shareProcessNamespace: /pause is PID 1 and neighbours are visible" {
  require_cluster
  apply 04-share-process-namespace.yaml
  k -n "$NS" wait --for=condition=Ready pod/spn --timeout=180s >/dev/null
  run k -n "$NS" exec spn -c a -- ps
  echo "$output"
  [[ "${lines[1]}" =~ ^\ +1\ .*/pause$ ]]
  [[ "$output" == *"sleep 3600"* ]]
  [[ "$output" == *"sleep 3601"* ]]
}

@test "default-container annotation picks the container for logs" {
  require_cluster
  apply 05-default-container.yaml
  k -n "$NS" wait --for=condition=Ready pod/dflt --timeout=180s >/dev/null
  run k -n "$NS" logs dflt
  echo "$output"
  [ "$output" = from-app ]   # no "Defaulted container" notice, not from-helper
}

@test "init containers: run in order; a failing one blocks the app" {
  require_cluster
  apply 06-init-containers.yaml
  k -n "$NS" wait --for=condition=Ready pod/init-demo --timeout=180s >/dev/null
  [ "$(k -n "$NS" logs init-demo -c wait-a)" = init-a ]
  [ "$(k -n "$NS" logs init-demo -c wait-b)" = init-b ]
  [ "$(k -n "$NS" logs init-demo -c app)" = app-started ]
  # wait-b could only start after wait-a had finished.
  a_end=$(jp init-demo '{.status.initContainerStatuses[0].state.terminated.finishedAt}')
  b_start=$(jp init-demo '{.status.initContainerStatuses[1].state.terminated.startedAt}')
  [[ ! "$b_start" < "$a_end" ]]

  for _ in $(seq 1 60); do
    [ "$(jp init-fail '{.status.initContainerStatuses[0].restartCount}')" -ge 1 ] && break
    sleep 2
  done
  [ "$(jp init-fail '{.status.initContainerStatuses[0].restartCount}')" -ge 1 ]
  [ "$(jp init-fail '{.status.containerStatuses[0].state.waiting.reason}')" = PodInitializing ]
  run k -n "$NS" get pod init-fail --no-headers
  echo "$output"
  [[ "$output" =~ Init:(Error|CrashLoopBackOff) ]]
}

@test "native sidecar: the init container keeps running, pod is 2/2" {
  require_cluster
  apply 07-native-sidecar.yaml
  k -n "$NS" wait --for=condition=Ready pod/sidecar-demo --timeout=180s >/dev/null
  [ "$(jp sidecar-demo '{.status.initContainerStatuses[0].ready} {.status.initContainerStatuses[0].started}')" = "true true" ]
  run k -n "$NS" get pod sidecar-demo --no-headers
  echo "$output"
  [[ "$output" =~ ^sidecar-demo\ +2/2\ +Running ]]
  [[ "$(k -n "$NS" logs sidecar-demo -c logger)" == sidecar-alive* ]]
}

@test "termination: ignored SIGTERM waits the grace period, a handler exits at once" {
  require_cluster
  apply 08-termination.yaml
  for p in term-ignore term-trap term-short; do
    k -n "$NS" wait --for=condition=Ready pod/$p --timeout=180s >/dev/null
  done
  sleep 1   # let sh install its trap
  trap_s=$(delete_seconds term-trap)
  short_s=$(delete_seconds term-short)
  ignore_s=$(delete_seconds term-ignore)
  [ "$trap_s" -le 4 ]
  [ "$short_s" -ge 4 ] && [ "$short_s" -le 12 ]
  [ "$ignore_s" -ge 28 ]
}

@test "preStop runs before SIGTERM and counts towards the grace period" {
  require_cluster
  apply 09-prestop.yaml
  k -n "$NS" wait --for=condition=Ready pod/prestop --timeout=180s >/dev/null
  sleep 1
  log="$(mktemp)"
  # The log disappears with the pod, so follow it while deleting.
  k -n "$NS" logs -f prestop > "$log" &
  follower=$!
  secs=$(delete_seconds prestop)
  wait "$follower" || true
  [ "$(cat "$log")" = $'preStop-running\ngot-SIGTERM' ]
  [ "$secs" -ge 3 ] && [ "$secs" -le 10 ]
  rm -f "$log"
}

@test "exits: OOMKilled 137, termination message, DeadlineExceeded" {
  require_cluster
  apply 10-exits.yaml
  wait_jp oom '{.status.phase}' Failed
  [ "$(jp oom '{.status.containerStatuses[0].state.terminated.reason} {.status.containerStatuses[0].state.terminated.exitCode} {.status.qosClass}')" = "OOMKilled 137 Burstable" ]
  wait_jp msg '{.status.phase}' Failed
  [ "$(jp msg '{.status.containerStatuses[0].state.terminated.message}')" = reason-for-exit ]
  wait_jp deadline '{.status.phase}' Failed 90s
  [ "$(jp deadline '{.status.reason}')" = DeadlineExceeded ]
}
