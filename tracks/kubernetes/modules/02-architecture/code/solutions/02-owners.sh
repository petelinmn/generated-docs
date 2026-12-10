#!/usr/bin/env bash
# Solution: exercise 2 — owner chain Deployment -> ReplicaSet -> Pod and cascading delete.
#
# Module: kubernetes/02-architecture (exercises)
# Run:    bash solutions/02-owners.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/../examples/common.sh"
ensure_web

k -n "$NS" get pods -l app=web -o custom-columns=NAME:.metadata.name,OWNER:.metadata.ownerReferences[0].kind
k -n "$NS" get rs -l app=web -o custom-columns=NAME:.metadata.name,OWNER:.metadata.ownerReferences[0].kind

# The garbage collector follows ownerReferences: dependents go with their owner.
# --cascade=foreground makes kubectl wait until the dependents are gone too.
k -n "$NS" delete deployment web --cascade=foreground --wait=true >/dev/null
k -n "$NS" get rs,pods -l app=web 2>&1
