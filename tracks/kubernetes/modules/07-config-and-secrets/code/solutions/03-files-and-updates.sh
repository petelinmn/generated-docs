#!/usr/bin/env bash
# Solution: exercise 3 — file permissions, then how long a ConfigMap edit takes to reach the file.
#
# Module: kubernetes/07-config-and-secrets (exercises)
# Run:    bash solutions/03-files-and-updates.sh   (from the code/ folder; up to ~2 min)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
here="$(cd "$(dirname "$0")" && { pwd -W 2>/dev/null || pwd; })"
fresh_objects
fresh_pod "$here/03-files.yaml"

# -L follows the symlink to the real file, whose mode is the one that matters.
k -n "$NS" exec files -- sh -c 'ls -lL /etc/sec/nested | awk "/pw.txt/ {print \$1, \$NF}"; ls /etc/sec'

k -n "$NS" patch cm app-config -p '{"data":{"MODE":"dev"}}' >/dev/null
start=$(date +%s)
until [ "$(k -n "$NS" exec files -- cat /etc/cfg/MODE)" = dev ]; do
  [ $(( $(date +%s) - start )) -gt 180 ] && { echo "volume not updated in 180s"; exit 1; }
  sleep 5
done
echo "volume updated to 'dev' after ~$(( $(date +%s) - start ))s"
echo "env still: $(k -n "$NS" exec files -- sh -c 'echo $APP_MODE')"
