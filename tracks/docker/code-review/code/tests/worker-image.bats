# Task 03: each problem is shown on the original file and checked on the fixed one.
load helpers

setup() {
  require_docker
  new_context
}

teardown() {
  teardown_context
}

start() {  # start KIND: builds and starts the worker in $NAME
  use_variant "$1" worker-image
  build_image
  NAME="learn-review-worker-$BATS_TEST_NUMBER"
  docker run -d --name "$NAME" --label "learn.review=$BATS_TEST_NUMBER" "$IMAGE" >/dev/null
}

@test "original: the heartbeat goes to a missing directory, the log has only errors" {
  start original
  sleep 3
  run docker logs "$NAME"
  [[ "$output" == *"can't create /data/heartbeat"* ]]
  [[ "$output" != *"heartbeat "* ]]
}

@test "fixed: the heartbeat is written to the container log" {
  start fixed
  sleep 3
  run docker logs "$NAME"
  [[ "$output" == *"worker started"* ]]
  [[ "$output" == *"heartbeat "* ]]
}

@test "original: PID 1 ignores SIGTERM, docker stop has to kill the process" {
  start original
  sleep 1
  docker stop -t 2 "$NAME" >/dev/null
  run docker inspect --format '{{.State.ExitCode}}' "$NAME"
  [ "$output" = "137" ]
}

@test "fixed: docker stop ends the worker at once with exit code 0" {
  start fixed
  sleep 2
  local began=$SECONDS
  docker stop -t 5 "$NAME" >/dev/null
  [ $((SECONDS - began)) -lt 4 ]
  run docker inspect --format '{{.State.ExitCode}}' "$NAME"
  [ "$output" = "0" ]
  run docker logs "$NAME"
  [[ "$output" == *"worker stopped"* ]]
}

@test "original: the shell form wraps the script in sh -c; fixed: the exec form" {
  use_variant original worker-image
  build_image
  run docker inspect --format '{{json .Config.Cmd}}' "$IMAGE"
  [ "$output" = '["/bin/sh","-c","/worker.sh"]' ]
  use_variant fixed worker-image
  build_image
  run docker inspect --format '{{json .Config.Entrypoint}}' "$IMAGE"
  [ "$output" = '["/worker.sh"]' ]
}

@test "original: the image has no health check" {
  use_variant original worker-image
  build_image
  run docker inspect --format '{{json .Config.Healthcheck}}' "$IMAGE"
  [ "$output" = "null" ]
}

@test "fixed: the container becomes healthy" {
  start fixed
  for _ in $(seq 1 20); do
    status="$(docker inspect --format '{{.State.Health.Status}}' "$NAME")"
    [ "$status" = "healthy" ] && break
    sleep 1
  done
  [ "$status" = "healthy" ]
}

@test "original: chmod is a separate layer; fixed: COPY --chmod makes none" {
  use_variant original worker-image
  build_image
  run docker history --no-trunc --format '{{.CreatedBy}}' "$IMAGE"
  [[ "$output" == *"chmod +x /worker.sh"* ]]
  use_variant fixed worker-image
  build_image
  run docker history --no-trunc --format '{{.CreatedBy}}' "$IMAGE"
  [[ "$output" != *"chmod +x"* ]]
}
