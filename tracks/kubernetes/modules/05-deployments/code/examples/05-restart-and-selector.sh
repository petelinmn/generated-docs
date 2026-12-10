#!/usr/bin/env bash
# Example: rollout restart is a template change; the selector cannot change.
#
# Module: kubernetes/05-deployments (advanced, expert)
# Run:    bash examples/05-restart-and-selector.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
fresh_web

echo "== rollout restart"
k -n "$NS" rollout restart deploy/web
# The "restart" is an annotation in the pod template: new hash, new ReplicaSet,
# pods replaced by the normal rolling update — not all at once.
k -n "$NS" get deploy web -o jsonpath='{.spec.template.metadata.annotations}{"\n"}'
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "replicasets: $(rs_table | wc -l)"

echo "== change the selector"
k -n "$NS" patch deploy web --type=merge -p '{"spec":{"selector":{"matchLabels":{"app":"other"}}}}' 2>&1 || true
