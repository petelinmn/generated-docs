#!/usr/bin/env bats
# Tests for the examples of kubernetes/01-containers.
# Run from the code/ folder: bats tests
# Docker tests are skipped without a daemon, cluster tests without the kind cluster "learn".

bats_require_minimum_version 1.5.0
load helpers

setup_file() {
  NS=learn-01
  export NS
}

teardown() {
  # Containers from a failed test must not block the next run.
  docker rm -f learn-01-h1 learn-01-h2 learn-01-p2 learn-01-p3 learn-01-p4 learn-01-hc >/dev/null 2>&1 || true
}

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-01 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

# Polls a URL until the server inside a fresh container answers.
fetch() {
  for _ in $(seq 1 40); do
    curl -fs "$1" && return 0
    sleep 0.25
  done
  return 1
}

@test "manifests are valid for Kubernetes $K8S_VERSION" {
  run validate "$EXAMPLES/06-healthcheck-ignored/pod.yaml" "$EXAMPLES/07-latest-in-kubernetes/pods.yaml"
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "multi-stage image is one layer and far smaller than single-stage" {
  require_docker
  docker build -q -t hello:multi "$EXAMPLES/01-hello" >/dev/null
  docker build -q -t hello:single -f "$EXAMPLES/01-hello/Dockerfile.single" "$EXAMPLES/01-hello" >/dev/null

  [ "$(docker image inspect hello:multi --format '{{len .RootFS.Layers}}')" -eq 1 ]
  multi=$(docker image inspect hello:multi --format '{{.Size}}')
  single=$(docker image inspect hello:single --format '{{.Size}}')
  # Compressed sizes depend on Docker's storage, so compare by ratio, not by exact MB.
  [ $((single / multi)) -ge 10 ]
}

@test "one image, two containers: env changes behaviour, hostnames differ" {
  require_docker
  docker build -q -t hello:multi "$EXAMPLES/01-hello" >/dev/null
  # 127.0.0.1:: publishes on a free random port: tests never fight over 18080.
  docker run -d --name learn-01-h1 -p 127.0.0.1::8080 hello:multi >/dev/null
  docker run -d --name learn-01-h2 -p 127.0.0.1::8080 -e GREETING=Privet hello:multi >/dev/null
  a=$(fetch "$(docker port learn-01-h1 8080)")
  b=$(fetch "$(docker port learn-01-h2 8080)")

  [[ "$a" == "Hello from "* ]]
  [[ "$b" == "Privet from "* ]]
  [ "${a#Hello from }" != "${b#Privet from }" ]
  [ "$(docker logs learn-01-h1)" = "listening on :8080" ]
}

@test "scratch image has no shell" {
  require_docker
  docker build -q -t hello:multi "$EXAMPLES/01-hello" >/dev/null
  docker run -d --name learn-01-h1 hello:multi >/dev/null
  # 127 = "command not found": the runtime has no sh to start.
  run -127 docker exec learn-01-h1 sh -c ls
  echo "$output"
  [[ "$output" == *'"sh": executable file not found'* ]]
}

@test "USER switches the process away from root" {
  require_docker
  docker build -q -t t:user "$EXAMPLES/02-non-root" >/dev/null
  run docker run --rm t:user
  echo "$output"
  [ "$output" = "uid=1000(app) gid=1000(app) groups=1000(app)" ]
}

@test "arguments replace CMD, --entrypoint replaces ENTRYPOINT" {
  require_docker
  docker build -q -t t:cmd "$EXAMPLES/03-entrypoint-cmd" >/dev/null
  [ "$(docker run --rm t:cmd)" = "entry default-arg" ]
  [ "$(docker run --rm t:cmd custom-arg)" = "entry custom-arg" ]
  [ "$(docker run --rm --entrypoint echo t:cmd replaced)" = "replaced" ]
}

@test "PID 1 without a SIGTERM handler waits for SIGKILL, --init stops at once" {
  require_docker
  docker build -q -t t:exec -f "$EXAMPLES/04-pid1/Dockerfile.exec" "$EXAMPLES/04-pid1" >/dev/null
  docker run -d --name learn-01-p2 t:exec >/dev/null
  docker run -d --init --name learn-01-p3 t:exec >/dev/null

  # -t 3 instead of the default 10 s keeps the test short; the effect is the same.
  start=$(date +%s%N); docker stop -t 3 learn-01-p2 >/dev/null; slow=$(( ($(date +%s%N) - start) / 1000000 ))
  start=$(date +%s%N); docker stop -t 3 learn-01-p3 >/dev/null; fast=$(( ($(date +%s%N) - start) / 1000000 ))

  [ "$slow" -ge 2900 ]   # waited the full grace period
  [ "$fast" -lt 2000 ]   # init forwarded SIGTERM, sleep exited
}

@test "shell form with two commands keeps sh as PID 1" {
  require_docker
  docker build -q -t t:shell2 -f "$EXAMPLES/04-pid1/Dockerfile.shell2" "$EXAMPLES/04-pid1" >/dev/null
  docker run -d --name learn-01-p4 t:shell2 >/dev/null
  run docker exec learn-01-p4 ps -o pid,args
  echo "$output"
  [[ "${lines[1]}" == *"1 /bin/sh -c sleep 300; echo done"* ]]
}

@test "ARG is empty at run time but stays in the image history" {
  require_docker
  docker build -q --build-arg TOKEN=abc -t g:arg "$EXAMPLES/05-arg-vs-env" >/dev/null
  [ "$(docker run --rm g:arg)" = "run: TOKEN=[] MODE=[prod]" ]
  run bash -c "docker history g:arg --no-trunc --format '{{.CreatedBy}}' | grep -c 'TOKEN=abc'"
  echo "$output"
  [ "$output" -ge 1 ]
}

@test "Docker marks the HEALTHCHECK unhealthy" {
  require_docker
  docker build -q -t hc:1.0 "$EXAMPLES/06-healthcheck-ignored" >/dev/null
  docker run -d --name learn-01-hc hc:1.0 >/dev/null
  for _ in $(seq 1 30); do
    status=$(docker inspect learn-01-hc --format '{{.State.Health.Status}}')
    [ "$status" = unhealthy ] && break
    sleep 0.5
  done
  [ "$status" = unhealthy ]
}

@test "Kubernetes ignores HEALTHCHECK: the same image is a Ready pod" {
  require_docker
  require_cluster
  docker build -q -t hc:1.0 "$EXAMPLES/06-healthcheck-ignored" >/dev/null
  kind_load hc:1.0
  recreate_namespace "$NS"
  k -n "$NS" apply -f "$EXAMPLES/06-healthcheck-ignored/pod.yaml" >/dev/null
  run k -n "$NS" wait --for=condition=Ready pod/hc --timeout=60s
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "latest pulls Always and fails, a pinned tag runs from the node" {
  require_docker
  require_cluster
  # Built, not re-tagged: kind load cannot import a re-tagged multi-platform image
  # from the containerd image store ("content digest ... not found").
  printf 'FROM alpine:3.22\nCMD ["sleep", "300"]\n' | docker build -q -t g:latest -t g:1.0 - >/dev/null
  kind_load g:latest
  kind_load g:1.0
  k create namespace "$NS" --dry-run=client -o yaml | k apply -f - >/dev/null
  k -n "$NS" delete pod lt pinned --ignore-not-found --wait=true >/dev/null
  k -n "$NS" apply -f "$EXAMPLES/07-latest-in-kubernetes/pods.yaml" >/dev/null

  [ "$(k -n "$NS" get pod lt -o jsonpath='{.spec.containers[0].imagePullPolicy}')" = Always ]
  k -n "$NS" wait --for=condition=Ready pod/pinned --timeout=60s >/dev/null
  for _ in $(seq 1 60); do
    reason=$(k -n "$NS" get pod lt -o jsonpath='{.status.containerStatuses[0].state.waiting.reason}')
    [[ "$reason" == ErrImagePull || "$reason" == ImagePullBackOff ]] && break
    sleep 1
  done
  [[ "$reason" == ErrImagePull || "$reason" == ImagePullBackOff ]]
}
