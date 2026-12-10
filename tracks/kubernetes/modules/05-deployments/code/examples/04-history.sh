#!/usr/bin/env bash
# Example: revision history, change-cause and how undo renumbers revisions.
#
# Module: kubernetes/05-deployments (advanced, expert)
# Run:    bash examples/04-history.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
fresh_web

# Annotate AFTER changing the template: the annotation is copied to the current
# ReplicaSet, so annotating first would label the old revision too.
k -n "$NS" set image deploy/web nginx=nginx:1.29 >/dev/null
k -n "$NS" annotate deploy/web kubernetes.io/change-cause="to 1.29" --overwrite >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "== history after the update"
k -n "$NS" rollout history deploy/web | tail -n +2

echo "== revision 2 in detail"
k -n "$NS" rollout history deploy/web --revision=2 | grep -E 'Image:|change-cause'

# Undo reuses the old ReplicaSet and gives it the next number: revision 1 becomes 3.
k -n "$NS" rollout undo deploy/web >/dev/null
k -n "$NS" rollout status deploy/web --timeout=180s >/dev/null
echo "== history after undo"
k -n "$NS" rollout history deploy/web | tail -n +2

echo "== --record"
# Deprecated flag: still accepted, prints a warning.
k -n "$NS" set image deploy/web nginx=nginx:1.28 --record 2>&1 >/dev/null | grep -i record || echo "no warning"
