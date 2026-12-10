#!/usr/bin/env bash
# Solution: exercise 1 — a Service in front of 3 pods; all of them answer.
#
# Module: kubernetes/06-services (exercises)
# Run:    bash solutions/01-first-service.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_app      # examples/01-app.yaml + examples/02-service.yaml

k -n "$NS" get svc web -o wide --no-headers | awk '{print $1, $3, $5, $7}'   # NAME CLUSTER-IP PORT(S) SELECTOR
k -n "$NS" get endpointslices -l kubernetes.io/service-name=web --no-headers | awk '{print $1, $2, $3}'
# The pod is chosen at random per connection, so shares differ between runs.
for _ in $(seq 1 10); do get http://web; done | sort | uniq -c
