#!/usr/bin/env bash
# Example: what the app pod sees — variables, /proc, files and mount types.
#
# Module: kubernetes/07-config-and-secrets (basics, expert)
# Run:    bash examples/04-inside-the-pod.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
fresh_objects
fresh_pod "$HERE/03-app-pod.yaml"

echo "== variables"
k -n "$NS" exec app -- env | grep -E '^(APP_MODE|DB_PASSWORD|LOG_LEVEL|GREETING)=' | sort
echo "== the secret in /proc/1/environ"
k -n "$NS" exec app -- sh -c 'cat /proc/1/environ | tr "\0" "\n" | grep DB_PASSWORD'
echo "== files: keys are symlinks into ..data, which is swapped atomically on update"
k -n "$NS" exec app -- ls -la /etc/cfg | awk '{print $1, $(NF-2), $(NF-1), $NF}' | grep -E '\.\.data|MODE'
k -n "$NS" exec app -- cat /etc/cfg/MODE
echo "== mounts"
k -n "$NS" exec app -- sh -c 'grep -E " /etc/(cfg|sec) " /proc/mounts' | awk '{print $2, $3}'
