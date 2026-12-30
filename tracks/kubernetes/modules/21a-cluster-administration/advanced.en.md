---
title: "Cluster administration: advanced"
lang: en
track: kubernetes
kind: module
doc: advanced
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Cluster administration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Upgrading a cluster

The rule: do not skip minor versions. Order: the first control plane node → the other control plane nodes → worker nodes one at a time. An example 1.36 → 1.37 on Ubuntu with the `pkgs.k8s.io` repository of the target minor version:

```bash
# first control plane node
sudo apt-mark unhold kubeadm && sudo apt-get update && sudo apt-get install -y kubeadm='1.37.x-*' && sudo apt-mark hold kubeadm
sudo kubeadm upgrade plan
sudo kubeadm upgrade apply v1.37.x

# every node, one at a time
kubectl drain <node> --ignore-daemonsets
sudo kubeadm upgrade node          # not needed on the first control plane node
sudo apt-mark unhold kubelet kubectl && sudo apt-get install -y kubelet='1.37.x-*' kubectl='1.37.x-*' && sudo apt-mark hold kubelet kubectl
sudo systemctl daemon-reload && sudo systemctl restart kubelet
kubectl uncordon <node>
```

> ⚠️ Check: the upgrade commands are taken from the documentation and were not run; `x` is the patch version number.

Before upgrading: an etcd backup, release notes, a search for removed APIs in your manifests.

## drain and PodDisruptionBudget

`cordon` forbids new pods on a node, `drain` also evicts the existing ones. Eviction respects a [PodDisruptionBudget](../../recipes/zero-downtime-deploy/overview.en.md): if the budget does not allow it, `drain` waits. A `minAvailable` equal to the replica count blocks maintenance forever. `emptyDir` data is lost on eviction, so `drain` demands `--delete-emptydir-data`; a pod without a controller demands `--force` and will not come back.

> ⚠️ Check: the behaviour of `drain` is described from the documentation.

## Renewing certificates

```bash
kubeadm certs renew all            # on every control plane node
```

`kubeadm certs renew apiserver` answers `certificate for serving the Kubernetes API renewed`. Not all components reload certificates on the fly, so restart the static pods: move the manifest out, wait about 20 seconds, move it back. Update the copy of `admin.conf` in `~/.kube/config`.

## Restoring etcd

```bash
etcdutl --data-dir /var/lib/etcd-restored snapshot restore /tmp/snap.db
```

A restore creates a **new** directory and refuses to write into a non-empty one:

```text
Error: data-dir "/var/lib/etcd-restored" not empty or could not be read
```

The order on a cluster:

1. Stop all API servers (move the manifests out).
2. Restore the data on all etcd members.
3. Point etcd at the new directory (`hostPath` of the `etcd-data` volume in `etcd.yaml`).
4. Return the manifests; restart the scheduler, controller-manager and kubelet so they do not rely on stale data.

Objects created after the snapshot disappear from the API, while their containers and external resources may remain.

## Best practices

- Scheduled backups, outside the cluster, with restore tests.
- Upgrade at least once a year — certificates get renewed too.
- Upgrade a test cluster first.

## Common mistakes

- ❌ Upgrading `kubelet` before the API server.
- ❌ Draining all nodes at once.
- ❌ Restoring etcd while the API server runs.

## Comparison with other tracks

An etcd snapshot is like a [physical PostgreSQL backup](../../../postgresql/modules/12-backups-and-recovery/overview.en.md): the whole thing at a point in time, with no selective restore.

## Related materials

- [Scheduling](../18-scheduling/advanced.en.md)

## Sources

- [Upgrading kubeadm clusters](https://kubernetes.io/docs/tasks/administer-cluster/kubeadm/kubeadm-upgrade/)
- [Safely drain a node](https://kubernetes.io/docs/tasks/administer-cluster/safely-drain-node/)
