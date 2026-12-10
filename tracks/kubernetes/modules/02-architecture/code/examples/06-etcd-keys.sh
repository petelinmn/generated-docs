#!/usr/bin/env bash
# Example: where the API server keeps objects — etcd keys /registry/<resource>/<ns>/<name>.
#
# Module: kubernetes/02-architecture (expert)
# Run:    bash examples/06-etcd-keys.sh   (from the code/ folder)
# Tests:  bats tests
set -euo pipefail
source "$(dirname "$0")/common.sh"
ensure_web

# etcd accepts only clients with certificates; the etcd pod has them mounted.
etcdctl() {
  k -n kube-system exec "etcd-$NODE" -- etcdctl \
    --cacert=/etc/kubernetes/pki/etcd/ca.crt \
    --cert=/etc/kubernetes/pki/etcd/server.crt \
    --key=/etc/kubernetes/pki/etcd/server.key "$@"
}

etcdctl get "/registry/deployments/$NS" --prefix --keys-only | grep -v '^$'
etcdctl get "/registry/pods/$NS" --prefix --keys-only | grep -v '^$'
# Values are protobuf with a "k8s\0" magic prefix, not JSON or YAML.
etcdctl get "/registry/deployments/$NS/web" --print-value-only | head -c 4 | od -c | head -1
