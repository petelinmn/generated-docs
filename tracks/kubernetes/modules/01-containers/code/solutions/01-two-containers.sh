#!/usr/bin/env bash
# Solution: exercise 1 — two containers from one image.
#
# Module: kubernetes/01-containers (exercises)
# Folder: tracks/kubernetes/modules/01-containers/code
# Run:    bash solutions/01-two-containers.sh
# Prints: Hello from <id1> / Privet from <id2>, then removes both containers.
# Tests:  bats tests (from the code/ folder)
set -euo pipefail
# Git Bash on Windows: stop MSYS from rewriting /paths in arguments of Windows programs
# (kubectl, docker, kind) and use C:/... paths and temp files instead.
if [[ "$(uname -s)" == MINGW* || "$(uname -s)" == MSYS* ]]; then
  export MSYS_NO_PATHCONV=1
  TMPDIR="$(cygpath -m "${TEMP:-/tmp}")"
  export TMPDIR
fi

here="$(cd "$(dirname "$0")/.." && { pwd -W 2>/dev/null || pwd; })"
docker build -q -t hello:multi "$here/examples/01-hello" >/dev/null

# Clean up even when a step fails, so a rerun does not hit "name already in use".
trap 'docker rm -f h1 h2 >/dev/null 2>&1 || true' EXIT

# One image, two containers: each gets its own writable layer, env and hostname.
docker run -d --name h1 -p 18080:8080 hello:multi >/dev/null
docker run -d --name h2 -p 18081:8080 -e GREETING=Privet hello:multi >/dev/null

# The server needs a moment to bind the port.
for port in 18080 18081; do
  for _ in $(seq 1 40); do
    curl -fs "localhost:$port" && break
    sleep 0.25
  done
done
