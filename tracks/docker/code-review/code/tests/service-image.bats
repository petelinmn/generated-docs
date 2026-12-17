# Task 01: each problem is shown on the original file and checked on the fixed one.
load helpers

setup() {
  require_docker
  new_context
}

teardown() {
  teardown_context
}

fixtures() {
  printf '#!/bin/sh\necho "uid=$(id -u) token=${API_TOKEN:+set}"\n' > "$CTX/app.sh"
  printf '#!/bin/sh\necho "installing deps"\ntouch /app/deps.installed\n' > "$CTX/install.sh"
  echo "libfoo $BATS_TEST_NUMBER $RANDOM" > "$CTX/deps.txt"  # unique, so that no earlier build is reused
  echo "API_TOKEN=s3cret-token-value" > "$CTX/.env"
}

prepare() {
  use_variant "$1" service-image
  fixtures
  build_image
}

@test "original: the token is baked into the image environment" {
  prepare original
  run docker inspect --format '{{.Config.Env}}' "$IMAGE"
  [[ "$output" == *s3cret-token-value* ]]
  run docker history --no-trunc "$IMAGE"
  [[ "$output" == *s3cret-token-value* ]]
}

@test "fixed: the image has no token, the container still gets it at run time" {
  prepare fixed
  run docker inspect --format '{{.Config.Env}}' "$IMAGE"
  [[ "$output" != *s3cret-token-value* ]]
  run docker run --rm -e API_TOKEN=anything "$IMAGE"
  [[ "$output" == *"token=set"* ]]
}

@test "original: the base is the moving tag latest; fixed: a pinned version" {
  grep -q '^FROM alpine:latest' "$ROOT/original/service-image/Dockerfile"
  grep -Eq '^FROM alpine:3\.[0-9]+' "$ROOT/fixed/service-image/Dockerfile"
}

@test "original: a one-line change of app.sh installs the dependencies again" {
  prepare original
  echo '# changed' >> "$CTX/app.sh"
  build_image
  [[ "$output" == *"installing deps"* ]]
}

@test "fixed: a change of app.sh reuses the cached dependencies" {
  prepare fixed
  [[ "$output" == *"installing deps"* ]]
  echo '# changed' >> "$CTX/app.sh"
  build_image
  [[ "$output" != *"installing deps"* ]]
}

@test "original: COPY . puts the local .env file into the image" {
  prepare original
  run docker run --rm --entrypoint ls "$IMAGE" -a /app
  [[ "$output" == *.env* ]]
}

@test "fixed: .dockerignore keeps .env out of the image" {
  prepare fixed
  run docker run --rm --entrypoint ls "$IMAGE" -a /app
  [[ "$output" != *.env* ]]
}

@test "original: the service runs as root; fixed: as an unprivileged user" {
  prepare original
  run docker run --rm --entrypoint id "$IMAGE" -u
  [ "$output" = "0" ]
  prepare fixed
  run docker run --rm --entrypoint id "$IMAGE" -u
  [ "$output" = "10001" ]
}
