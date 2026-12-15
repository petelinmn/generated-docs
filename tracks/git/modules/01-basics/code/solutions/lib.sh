# shellcheck shell=bash
# Shared helpers: a throwaway work directory and reproducible commits.
# Source it from a script; it is not run on its own.
#
# Nothing here touches your own Git configuration or repositories: global and system
# config are switched off, and everything happens in a temporary directory.

export GIT_CONFIG_GLOBAL=/dev/null GIT_CONFIG_SYSTEM=/dev/null
export GIT_CONFIG_COUNT=1 GIT_CONFIG_KEY_0=init.defaultBranch GIT_CONFIG_VALUE_0=main
export GIT_AUTHOR_NAME="Ann Dev" GIT_AUTHOR_EMAIL=ann@example.com
export GIT_COMMITTER_NAME="Ann Dev" GIT_COMMITTER_EMAIL=ann@example.com
# Fixed dates make the commit hashes the same on every run.
export GIT_AUTHOR_DATE="2026-12-14T10:00:00Z" GIT_COMMITTER_DATE="2026-12-14T10:00:00Z"
export GIT_PAGER=cat GIT_EDITOR=true

WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

# Prints a command the way a terminal shows it, then runs it with its output merged.
# A failing command does not stop the script: some examples fail on purpose.
run() {
  printf '$ %s\n' "$1"
  eval "$1" 2>&1 || true
}

# Same, but the command must succeed; used by the solutions.
must() {
  printf '$ %s\n' "$1"
  eval "$1" 2>&1
}

check() {
  if [ "$1" = "$2" ]; then echo "OK: $3"; else echo "FAIL: $3 (got '$1', want '$2')" >&2; exit 1; fi
}
