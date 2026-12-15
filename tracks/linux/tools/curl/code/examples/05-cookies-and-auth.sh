#!/usr/bin/env bash
# Example: a cookie jar and Basic authentication.
#
# Module: linux/tools/curl (advanced)
# Run:    bash examples/05-cookies-and-auth.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

run 'curl -s -c jar.txt $B/login'
run 'grep sid jar.txt | cut -f6,7'
run 'curl -s -b jar.txt $B/me'
run 'curl -s -u ann:s3cret $B/me'
