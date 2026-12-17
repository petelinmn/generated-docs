# Helpers shared by the tests. Without a Docker daemon every test is skipped.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
export MSYS_NO_PATHCONV=1   # Git Bash on Windows must not rewrite /app into a Windows path

require_docker() {
  command -v docker >/dev/null 2>&1 && docker info >/dev/null 2>&1 || skip "Docker daemon is not available"
}

# native_path: a path the Docker CLI understands (a Windows path in Git Bash, unchanged elsewhere)
native_path() {
  if command -v cygpath >/dev/null 2>&1; then cygpath -m "$1"; else printf '%s' "$1"; fi
}

# new_context: a fresh build context in $CTX (removed in teardown_context)
new_context() {
  CTX="$(mktemp -d)"
}

teardown_context() {
  [ -z "${CTX:-}" ] || rm -rf "$CTX"
  docker rm -f $(docker ps -aq --filter "label=learn.review=$BATS_TEST_NUMBER") >/dev/null 2>&1 || true
  docker rmi -f $(docker images -q "learn/review-*-$BATS_TEST_NUMBER") >/dev/null 2>&1 || true
}

# The reviewed file (original or fixed) of a task, with the files that go with it, copied into $CTX.
use_variant() {  # use_variant original|fixed task [file]
  cp -r "$ROOT/$1/$2/." "$CTX/"
  IMAGE="learn/review-$2-$1-$BATS_TEST_NUMBER"
}

# build_image: builds $CTX with plain output so that "CACHED" steps are visible
build_image() {
  run docker build --progress=plain -t "$IMAGE" "$(native_path "$CTX")"
  [ "$status" -eq 0 ] || { echo "$output" >&2; return 1; }
}
