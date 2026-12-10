#!/usr/bin/env bash
# Example: after editing a ConfigMap only the volume file follows, after about a minute.
#
# Module: kubernetes/07-config-and-secrets (advanced)
# Run:    bash examples/06-update-propagation.sh   (from the code/ folder; up to ~2 min)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
fresh_objects
fresh_pod "$HERE/05-update-propagation.yaml"

k -n "$NS" patch cm app-config -p '{"data":{"MODE":"dev"}}' >/dev/null
start=$(date +%s)
# kubelet re-syncs mounted ConfigMaps periodically (sync period + cache TTL), not instantly.
until [ "$(k -n "$NS" exec watcher -- cat /etc/cfg/MODE)" = dev ]; do
  [ $(( $(date +%s) - start )) -gt 180 ] && { echo "volume not updated in 180s"; exit 1; }
  sleep 3
done
echo "volume file: dev (after ~$(( $(date +%s) - start ))s)"
echo "env:         $(k -n "$NS" exec watcher -- sh -c 'echo $APP_MODE')"
echo "subPath:     $(k -n "$NS" exec watcher -- cat /etc/mode.txt)"
