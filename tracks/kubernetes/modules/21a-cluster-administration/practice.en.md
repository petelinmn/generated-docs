---
title: "Practicum: cluster administration"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Practicum: cluster administration

🌐 [Русский](practice.ru.md) · **English**

All the module's commands in order: from an empty terminal to cleanup. Theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Parts 1 and 2 run in ordinary Docker containers, no cluster needed. Part 3 runs on a temporary kind cluster. Lines after `#` are comments. Output is shortened; your dates, hashes and identifiers will differ.

## Part 0. Preparation

You need Git Bash or Ubuntu in WSL and a running Docker.

```bash
export MSYS_NO_PATHCONV=1   # Git Bash: do not rewrite container paths
docker version --format '{{.Server.Version}}'
```

## Part 1. kubeadm certificates and manifests

The kind node image contains `kubeadm`. Only the phases that create files are run here — no cluster is started.

```bash
docker run -d --rm --name learn-kubeadm --entrypoint sleep kindest/node:v1.34.0 3600
docker exec learn-kubeadm kubeadm init phase certs all --kubernetes-version v1.34.0
docker exec learn-kubeadm kubeadm init phase kubeconfig admin --kubernetes-version v1.34.0
docker exec learn-kubeadm kubeadm init phase kubeconfig controller-manager --kubernetes-version v1.34.0
docker exec learn-kubeadm kubeadm init phase kubeconfig scheduler --kubernetes-version v1.34.0
```

```text
[certs] Generating "ca" certificate and key
[certs] Generating "apiserver" certificate and key
...
[kubeconfig] Writing "scheduler.conf" kubeconfig file
```

Expiry and renewal:

```bash
docker exec learn-kubeadm kubeadm certs check-expiration
docker exec learn-kubeadm kubeadm certs renew apiserver
```

```text
CERTIFICATE                  EXPIRES                  RESIDUAL TIME   CERTIFICATE AUTHORITY
apiserver                    Dec 29, 2027 17:32 UTC   364d            ca
...
certificate for serving the Kubernetes API renewed
```

Static pods:

```bash
docker exec learn-kubeadm kubeadm init phase etcd local
docker exec learn-kubeadm kubeadm init phase control-plane apiserver --kubernetes-version v1.34.0
docker exec learn-kubeadm ls /etc/kubernetes/manifests
docker exec learn-kubeadm grep etcd-servers /etc/kubernetes/manifests/kube-apiserver.yaml
```

```text
etcd.yaml
kube-apiserver.yaml
    - --etcd-servers=https://127.0.0.1:2379
```

## Part 2. Backing up and restoring etcd

```bash
docker run -d --rm --name learn-etcd quay.io/coreos/etcd:v3.6.4 etcd --data-dir /var/lib/etcd
docker exec learn-etcd etcdctl put /registry/demo/orders v1
docker exec learn-etcd etcdctl put /registry/demo/stock v2
docker exec learn-etcd etcdctl snapshot save /tmp/snap.db
docker exec learn-etcd etcdutl snapshot status /tmp/snap.db -w table
docker exec learn-etcd etcdctl del /registry/demo/orders            # the "accident"
docker exec learn-etcd etcdctl get /registry/demo --prefix --keys-only
```

```text
OK
OK
Snapshot saved at /tmp/snap.db
| f1d4f732 |        3 |          2 |      20 kB |   3.6.0 |
1
/registry/demo/stock
```

A restore into a new directory and a second etcd instance on other ports to read the restored data:

```bash
docker exec learn-etcd etcdutl --data-dir /var/lib/etcd-restored snapshot restore /tmp/snap.db
docker exec -d learn-etcd etcd --data-dir /var/lib/etcd-restored \
  --listen-client-urls http://127.0.0.1:12379 --advertise-client-urls http://127.0.0.1:12379 \
  --listen-peer-urls http://127.0.0.1:12380
sleep 5
docker exec learn-etcd etcdctl --endpoints=http://127.0.0.1:12379 get /registry/demo --prefix --keys-only
```

```text
/registry/demo/orders

/registry/demo/stock
```

## Part 3. Node maintenance

> ⚠️ Check: this part needs a kind cluster with worker nodes and was not run.

A separate temporary cluster is created so that `learn` is left alone:

```bash
cat > kind-gap.yaml <<'EOF'
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
nodes:
  - role: control-plane
  - role: worker
  - role: worker
EOF
kind create cluster --name learn-admin --config kind-gap.yaml
kubectl --context kind-learn-admin create deployment web --image=nginx:1.29 --replicas=3
kubectl --context kind-learn-admin drain learn-admin-worker --ignore-daemonsets
kubectl --context kind-learn-admin get pods -o wide       # pods moved to the other worker
kubectl --context kind-learn-admin uncordon learn-admin-worker
```

## Clean up

```bash
docker stop learn-kubeadm learn-etcd
kind delete cluster --name learn-admin   # only if part 3 was done
```

The file `kind-gap.yaml` from part 3 can be deleted by hand.

## Related materials

- [Module overview](overview.en.md)
- [Troubleshooting practicum](../21-troubleshooting/practice.en.md)
