#!/usr/bin/env bash
# Example: Service env vars depend on creation order; short names work only in the same namespace.
#
# Module: kubernetes/06-services (advanced, expert)
# Run:    bash examples/09-env-and-namespaces.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_app

# client2 starts after Service web exists, so kubelet injects WEB_* variables.
k -n "$NS" run client2 --image=alpine:3.22 --restart=Never --overrides='{"spec":{"terminationGracePeriodSeconds":1}}' -- sleep 3600 >/dev/null 2>&1 || true
k -n "$NS" wait --for=condition=Ready pod/client2 --timeout=180s >/dev/null
echo "== env in a pod created after the Service"
k -n "$NS" exec client2 -- env | grep -E '^WEB_SERVICE_(HOST|PORT)=' | sed 's/=10\.96\.[0-9.]*/=<clusterIP>/' | sort

# Another namespace: the search list starts with ITS namespace, so "web" is not found.
other="$NS-b"
k create namespace "$other" --dry-run=client -o yaml | k apply -f - >/dev/null
k -n "$other" run other --image=alpine:3.22 --restart=Never --overrides='{"spec":{"terminationGracePeriodSeconds":1}}' -- sleep 3600 >/dev/null 2>&1 || true
k -n "$other" wait --for=condition=Ready pod/other --timeout=180s >/dev/null
echo "== from namespace $other"
k -n "$other" exec other -- wget -qO- -T 3 http://web 2>&1 || true
k -n "$other" exec other -- wget -qO- -T 3 "http://web.$NS" | cut -d' ' -f1-2
k -n "$other" exec other -- cat /etc/resolv.conf | head -1
