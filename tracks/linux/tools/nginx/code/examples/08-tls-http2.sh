#!/usr/bin/env bash
# Example: HTTPS with a self-signed certificate, and HTTP/2.
#
# Module: linux/tools/nginx (advanced)
# Run:    bash examples/08-tls-http2.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

mkdir -p "$WORK/tls"
openssl req -x509 -newkey rsa:2048 -nodes -days 30 -keyout "$WORK/tls/app.key" -out "$WORK/tls/app.crt" \
  -subj /CN=app.test -addext subjectAltName=DNS:app.test 2>/dev/null
start_nginx 08-tls.conf
run 'curl -s --resolve app.test:8443:127.0.0.1 https://app.test:8443/; echo "exit $?"'   # untrusted: exit 60
run 'curl -s --cacert "$WORK/tls/app.crt" --resolve app.test:8443:127.0.0.1 https://app.test:8443/'
