#!/usr/bin/env bash
# Example: kubectl get is a REST call, and lists come in pages.
#
# Module: kubernetes/02-architecture (advanced)
# Run:    bash examples/05-api-paging.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_web

echo "== -v=6 logs the HTTP request behind kubectl get"
# kubectl asks for 500 items at a time (limit=500) and follows continue tokens.
k -n "$NS" get pods -v=6 2>&1 >/dev/null | grep -o 'verb="GET" url="[^"]*pods[^"]*"' | sed 's#https://[^/]*#https://API#'

echo "== limit=1: the answer carries a continue token for the next page"
k get --raw "/api/v1/namespaces/$NS/pods?limit=1" | grep -o '"remainingItemCount":[0-9]*'
k get --raw "/api/v1/namespaces/$NS/pods?limit=1" | grep -q '"continue":"' && echo "continue token: present"
