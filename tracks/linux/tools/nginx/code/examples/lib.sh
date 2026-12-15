# shellcheck shell=bash
# Shared helpers: a private nginx instance in a temporary directory.
# Source it from a script; it is not run on its own.
#
# Needs: nginx, curl, python3 (for the test backend), openssl (TLS example only).
# Nothing is installed or changed system-wide: nginx runs with its own prefix (-p) and
# configuration (-c) on high ports, and everything is removed on exit.

CODE_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
WORK="$(mktemp -d)"
chmod 755 "$WORK"            # the worker may run as another user (nobody, www-data)
mkdir -p "$WORK/logs" "$WORK/temp" "$WORK/site/assets" "$WORK/site/img"
echo '<h1>home</h1>' > "$WORK/site/index.html"
echo 'body{}'         > "$WORK/site/assets/app.css"
echo 'PNG'            > "$WORK/site/img/a.png"
chmod -R a+rX "$WORK/site"

PIDS=()
cleanup() {
  if [ -f "$WORK/nginx.pid" ]; then kill "$(cat "$WORK/nginx.pid")" 2>/dev/null || true; fi
  for p in "${PIDS[@]}"; do kill "$p" 2>/dev/null || true; done
  rm -rf "$WORK"
}
trap cleanup EXIT

# Prints a command the way a terminal shows it, then runs it with its output merged.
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

# start_nginx FILE... — builds nginx.conf from the base part and the http-level files, then starts it.
start_nginx() {
  {
    cat <<'BASE'
worker_processes 4;
daemon on;
pid nginx.pid;
error_log logs/error.log notice;
events { worker_connections 256; }
http {
    access_log logs/access.log;
    types { text/html html; text/css css; image/png png; }
    client_body_temp_path temp/body;
    proxy_temp_path       temp/proxy;
    fastcgi_temp_path     temp/fastcgi;
    uwsgi_temp_path       temp/uwsgi;
    scgi_temp_path        temp/scgi;
BASE
    for f in "$@"; do cat "$CODE_DIR/examples/conf/$f"; done
    echo '}'
  } > "$WORK/nginx.conf"
  nginx -p "$WORK/" -c nginx.conf -t -q
  nginx -p "$WORK/" -c nginx.conf
}

# reload — re-reads nginx.conf; a broken file is rejected and the old configuration stays.
reload() { nginx -p "$WORK/" -c nginx.conf -s reload 2>&1; sleep 0.5; }

# start_backends PORT... — tiny HTTP servers that answer with their own port (see backend.py).
start_backends() {
  local port
  for port in "$@"; do
    python3 "$CODE_DIR/examples/backend.py" "$port" &
    PIDS+=("$!")
  done
  for port in "$@"; do
    for _ in $(seq 50); do curl -s -o /dev/null "http://127.0.0.1:$port/" && break; sleep 0.1; done
  done
}
