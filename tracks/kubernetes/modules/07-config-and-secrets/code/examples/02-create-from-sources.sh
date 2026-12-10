#!/usr/bin/env bash
# Example: create ConfigMaps and Secrets from literals, files and env files; base64 is not encryption.
#
# Module: kubernetes/07-config-and-secrets (basics, expert)
# Run:    bash examples/02-create-from-sources.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_ns
k -n "$NS" delete cm cli-config cli-env --ignore-not-found >/dev/null
k -n "$NS" delete secret cli-db --ignore-not-found >/dev/null

echo "== literals + a file: the file name becomes the key"
k -n "$NS" create configmap cli-config --from-literal=MODE=prod --from-literal=TIMEOUT=30 \
  --from-file="$HERE/files/nginx.conf" >/dev/null
k -n "$NS" get cm cli-config -o jsonpath='{.data}{"\n"}'

echo "== an env file: one key per KEY=value line"
k -n "$NS" create configmap cli-env --from-env-file="$HERE/files/app.env" >/dev/null
k -n "$NS" get cm cli-env -o jsonpath='{.data}{"\n"}'

echo "== mixing --from-env-file with other sources"
k -n "$NS" create configmap mixed --from-env-file="$HERE/files/app.env" --from-literal=A=1 --dry-run=client 2>&1 || true

echo "== an invalid key"
k -n "$NS" create configmap badkey --from-literal='bad key=1' --dry-run=client 2>&1 | cut -c1-80 || true

echo "== a Secret: base64 in the API, readable by anyone who can get it"
k -n "$NS" create secret generic cli-db --from-literal=username=admin --from-literal=password='S3cr3t!' >/dev/null
k -n "$NS" get secret cli-db -o jsonpath='{.data.password}{"\n"}'
k -n "$NS" get secret cli-db -o jsonpath='{.data.password}' | base64 -d; echo
# describe shows only sizes, but that is a courtesy of describe, not protection.
k -n "$NS" describe secret cli-db | grep -E '^(password|username):'

echo "== an object larger than 1 MiB"
tmp="$(mktemp -d)"; trap 'rm -rf "$tmp"' EXIT
head -c 1100000 /dev/zero | tr '\0' 'a' > "$tmp/big.txt"
k -n "$NS" create configmap huge --from-file="$tmp/big.txt" --dry-run=server 2>&1 | grep -o 'Too long: .*' || true
