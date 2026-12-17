# Helpers shared by the tests. Every test works in a throwaway sandbox; destructive commands are replaced by stubs.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

# new_sandbox: $SB with bin/ (stub commands, first in PATH), home/ (HOME) and work/ (the current directory)
new_sandbox() {
  SB="$(mktemp -d)"
  mkdir -p "$SB/bin" "$SB/home" "$SB/work"
  export HOME="$SB/home"
  export STUB_DIR="$SB"
  cd "$SB/work"
}

teardown_sandbox() {
  cd "$ROOT"
  [ -z "${SB:-}" ] || rm -rf "$SB"
}

# stub NAME 'shell body': a command that replaces the real one for the script under test
stub() {
  printf '#!/bin/sh\n%s\n' "$2" > "$SB/bin/$1"
  chmod +x "$SB/bin/$1"
}

# run_script KIND TASK SCRIPT args...: runs the script with the stubs first in PATH
run_script() {
  local kind="$1" task="$2" script="$3"
  shift 3
  run env PATH="$SB/bin:$PATH" bash "$ROOT/$kind/$task/$script" "$@"
}
