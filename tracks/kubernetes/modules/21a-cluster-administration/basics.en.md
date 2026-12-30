---
title: "Cluster administration: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Cluster administration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [architecture](../02-architecture/basics.en.md) · **Time:** ~2 h

**Practicum:** all commands step by step are in the [practicum](practice.en.md).

## What this module is about

So far the cluster was a given: kind created it with one command. Here is what happens inside on real servers. By the end you know where the manifests and certificates are and can back up etcd.

## The model: a building and its archive

Nodes are rooms, the control plane is management, etcd is the archive. The building can be rebuilt, a lost archive cannot be restored.

```mermaid
flowchart TB
  subgraph CP["control plane node"]
    A["kube-apiserver"] --> E[("etcd")]
    C["controller-manager"] --> A
    S["scheduler"] --> A
    K1["kubelet"] -.starts static pods.-> A
  end
  W["worker: kubelet, kube-proxy"] --> A
```

Only the API server talks to etcd.

## What kubeadm does

`kubeadm` turns a prepared machine (container runtime and `kubelet` already installed) into a cluster node.

| Command | Action |
|---|---|
| `kubeadm init` | create the first control plane node |
| `kubeadm join` | join a node |
| `kubeadm token create --print-join-command` | get a new join command |
| `kubeadm upgrade` | upgrade the cluster |
| `kubeadm reset` | remove what `kubeadm` did to the machine |

`kubeadm` does not install the pod network (CNI): until there is a plugin, nodes stay `NotReady`.

## Static pods

`kubelet` itself starts pods from files in `/etc/kubernetes/manifests`, without the API server. This is how the API server comes up. Change a file and the pod is recreated; remove it and the pod stops.

```text
etcd.yaml
kube-apiserver.yaml
```

This is a fragment: a real node also has `kube-controller-manager.yaml` and `kube-scheduler.yaml`. The etcd manifest shows `--data-dir=/var/lib/etcd`, and the API server reaches it at `https://127.0.0.1:2379` with a client certificate.

## Certificates

```text
CERTIFICATE                  EXPIRES                  RESIDUAL TIME   CERTIFICATE AUTHORITY
apiserver                    Dec 29, 2027 17:32 UTC   364d            ca
etcd-server                  Dec 29, 2027 17:32 UTC   364d            etcd-ca
...
CERTIFICATE AUTHORITY   EXPIRES                  RESIDUAL TIME
ca                      Dec 26, 2036 17:32 UTC   9y
```

Working certificates last a year, certificate authorities ten. If a cluster is neither upgraded nor its certificates renewed, after a year `kubectl` stops connecting. `kubeadm upgrade` renews them itself.

## Backing up etcd

```bash
etcdctl snapshot save /tmp/snap.db          # from a live member
etcdutl snapshot status /tmp/snap.db -w table
```

```text
+----------+----------+------------+------------+---------+
|   HASH   | REVISION | TOTAL KEYS | TOTAL SIZE | VERSION |
+----------+----------+------------+------------+---------+
| f1d4f732 |        3 |          2 |      20 kB |   3.6.0 |
+----------+----------+------------+------------+---------+
```

`etcdctl` works with a live server over the network, `etcdutl` with files. In a real cluster add `--cacert`, `--cert`, `--key` from `/etc/kubernetes/pki/etcd` to `etcdctl`. A snapshot contains all Secrets, so encrypt it and move it off the node.

## When to use what

| Task | Tool |
|---|---|
| learning and tests | kind |
| your own cluster | kubeadm or a distribution (k3s, RKE2) |
| you do not want to run a control plane | a managed service |
| portable copies of objects and volumes | Velero |

## Try it yourself

<details>
<summary>Remove <code>etcd.yaml</code> from the manifests folder (on a learning cluster only).</summary>

kubelet stops etcd and the API server stops answering requests. Running pods keep working. Put the file back and the cluster returns.

</details>

<details>
<summary>Take a snapshot, create an object, restore the snapshot.</summary>

The object is absent from the restored data: a snapshot is the state at the moment it was taken.

</details>

## Beginner mistakes

- ❌ Treating manifests in Git as a replacement for an etcd backup: they lack what was created by hand and by controllers.
- ❌ Keeping the snapshot on the same node.
- ❌ Never trying a restore.

## Summary

- A `kubeadm` control plane is static pods.
- etcd is the only place of state.
- Certificates expire after a year.

**Next:** upgrading and restoring — in [advanced theory](advanced.en.md).

## Related materials

- [Local cluster](../03-local-cluster-and-kubectl/basics.en.md)

## Sources

- [Creating a cluster with kubeadm](https://kubernetes.io/docs/setup/production-environment/tools/kubeadm/create-cluster-kubeadm/)
- [Certificate management with kubeadm](https://kubernetes.io/docs/tasks/administer-cluster/kubeadm/kubeadm-certs/)
- [Operating etcd clusters](https://kubernetes.io/docs/tasks/administer-cluster/configure-upgrade-etcd/)
