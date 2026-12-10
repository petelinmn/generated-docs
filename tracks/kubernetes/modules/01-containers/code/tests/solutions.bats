#!/usr/bin/env bats
# Tests for the exercise solutions of kubernetes/01-containers.
# Run from the code/ folder: bats tests

load helpers

teardown() {
  docker rm -f learn-01-tr h1 h2 >/dev/null 2>&1 || true
  [ -n "${CTX:-}" ] && rm -rf "$CTX"
  true
}

# A scratch build context with the solution files: tests never write into code/.
make_context() {
  CTX="$(mktemp -d)"
  cp -a "$1/." "$CTX/"
}

@test "exercise 1: two greetings from two containers" {
  require_docker
  run bash "$SOLUTIONS/01-two-containers.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "${lines[0]}" == "Hello from "* ]]
  [[ "${lines[1]}" == "Privet from "* ]]
  # The script removes its containers on exit.
  [ -z "$(docker ps -aq -f name='^h1$' -f name='^h2$')" ]
}

@test "exercise 2: .dockerignore keeps .env and node_modules out" {
  require_docker
  make_context "$SOLUTIONS/02-dockerignore"
  echo a > "$CTX/a.txt"
  echo SECRET=1 > "$CTX/.env"
  mkdir "$CTX/node_modules"
  head -c 5000000 /dev/zero > "$CTX/node_modules/big.bin"

  run docker build --no-cache --progress=plain "$CTX"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"a.txt"* ]]
  [[ "$output" != *".env"* ]]
  [[ "$output" != *"node_modules"* ]]
  # The context shrank from ~5 MB to a few hundred bytes.
  [[ "$output" =~ transferring\ context:\ [0-9]+B ]]
}

@test "exercise 3: trap handles SIGTERM, stop takes under a second" {
  require_docker
  docker build -q -t t:trap "$SOLUTIONS/03-trap" >/dev/null
  docker run -d --name learn-01-tr t:trap >/dev/null
  sleep 0.5   # let the shell install the trap
  start=$(date +%s%N); docker stop -t 10 learn-01-tr >/dev/null; ms=$(( ($(date +%s%N) - start) / 1000000 ))
  [ "$ms" -lt 2000 ]
  [ "$(docker logs learn-01-tr)" = bye ]
}

@test "exercise 4: both fixes are as small as the base image, rm is not" {
  require_docker
  make_context "$SOLUTIONS/04-no-garbage"
  # Random bytes: with the containerd image store .Size is the compressed size,
  # and 20 MB of zeros would compress to almost nothing.
  head -c 20000000 /dev/urandom > "$CTX/big.bin"
  docker pull -q alpine:3.22 >/dev/null
  for v in rm one ms; do
    docker build -q -t "g:$v" -f "$CTX/Dockerfile.$v" "$CTX" >/dev/null
  done
  base=$(docker image inspect alpine:3.22 --format '{{.Size}}')
  size() { docker image inspect "g:$1" --format '{{.Size}}'; }

  # "Same as base" = within 1 MB (fix 2 adds a 7-byte file).
  [ $(( $(size one) - base )) -lt 1000000 ]
  [ $(( $(size ms) - base )) -lt 1000000 ]
  [ $(( $(size rm) - base )) -gt 15000000 ]
}

@test "exercise 4: a build secret is used but not stored" {
  require_docker
  make_context "$SOLUTIONS/04-no-garbage"
  run env TOKEN=abc docker build --no-cache --progress=plain --secret id=token,env=TOKEN \
    -t g:sec -f "$CTX/Dockerfile.secret" "$CTX"
  [ "$status" -eq 0 ]
  [[ "$output" == *"token length: 3"* ]]

  run bash -c "docker history g:sec --no-trunc | grep -c abc"
  echo "$output"
  [ "$output" = 0 ]
  run docker run --rm g:sec ls /run/secrets
  echo "$output"
  [ "$status" -ne 0 ]
}
