#!/usr/bin/env bash
# Solution: exercise 2 — a Secret's value is one base64 -d away from plain text.
#
# Module: kubernetes/07-config-and-secrets (exercises)
# Run:    bash solutions/02-base64.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
fresh_objects      # examples/01-config.yaml: Secret db with username=admin, password=S3cr3t!

k -n "$NS" get secret db -o yaml | sed -n '/^data:/,/^kind:/p' | grep -v '^kind:'
k -n "$NS" get secret db -o jsonpath='{.data.password}' | base64 -d; echo
# describe prints sizes only, yet the same user can read the values with get.
k -n "$NS" describe secret db | grep -E '^(password|username):'
