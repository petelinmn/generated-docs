# shellcheck shell=bash
# Shared helpers: starts the echo server on a free port and sets $B to its address.
# Source it from a script; it is not run on its own.
#
# Needs: curl, python3, jq (only the globbing example). Everything happens in a
# temporary directory that is removed on exit; the current directory is $WORK.

CODE_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
WORK="$(mktemp -d)"
PORT="$(python3 -c 'import socket; s = socket.socket(); s.bind(("127.0.0.1", 0)); print(s.getsockname()[1])')"
B="http://127.0.0.1:$PORT"
python3 "$CODE_DIR/examples/echo_server.py" "$PORT" &
SERVER_PID=$!
trap 'kill "$SERVER_PID" 2>/dev/null || true; rm -rf "$WORK"' EXIT
cd "$WORK" || exit 1
for _ in $(seq 50); do curl -s -o /dev/null "$B/" && break; sleep 0.1; done

# Prints a command the way a terminal shows it ($B stays visible), then runs it.
run() {
  printf '$ %s\n' "$1"
  eval "$1" 2>&1 || true
}
must() {
  printf '$ %s\n' "$1"
  eval "$1" 2>&1
}
check() {
  if [ "$1" = "$2" ]; then echo "OK: $3"; else echo "FAIL: $3 (got '$1', want '$2')" >&2; exit 1; fi
}
