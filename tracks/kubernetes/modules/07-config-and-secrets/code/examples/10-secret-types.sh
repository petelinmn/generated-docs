#!/usr/bin/env bash
# Example: Secret types and the keys the API server requires for them.
#
# Module: kubernetes/07-config-and-secrets (advanced, expert)
# Run:    bash examples/10-secret-types.sh   (from the code/ folder; needs openssl)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_ns
k -n "$NS" delete secret regcred demo-tls --ignore-not-found >/dev/null

echo "== docker-registry"
k -n "$NS" create secret docker-registry regcred --docker-server=registry.example.com \
  --docker-username=u --docker-password=p >/dev/null
k -n "$NS" get secret regcred -o jsonpath='{.type}{"\n"}'
k -n "$NS" get secret regcred -o jsonpath='{.data.\.dockerconfigjson}' | base64 -d; echo

echo "== tls"
tmp="$(mktemp -d)"; trap 'rm -rf "$tmp"' EXIT
# A throwaway self-signed pair; MSYS_NO_PATHCONV keeps "/CN=..." intact on Git Bash.
openssl req -x509 -newkey rsa:2048 -nodes -days 1 -subj "/CN=demo" \
  -keyout "$tmp/tls.key" -out "$tmp/tls.crt" 2>/dev/null
k -n "$NS" create secret tls demo-tls --cert="$tmp/tls.crt" --key="$tmp/tls.key" -o jsonpath='{.type}{"\n"}'

echo "== required keys, checked by the API server (dry-run, nothing is stored)"
try() {  # try <type> [extra kubectl args]: create a Secret of that type with key a=b only
  local type="$1"; shift
  printf '%-36s ' "$type"
  k -n "$NS" create secret generic probe --type="$type" --from-literal=a=b "$@" \
    --dry-run=server -o name 2>&1 | sed 's/^error: failed to create secret //' | head -1 || true
}
try kubernetes.io/tls
try kubernetes.io/basic-auth
try kubernetes.io/ssh-auth
try kubernetes.io/service-account-token
try bootstrap.kubernetes.io/token
