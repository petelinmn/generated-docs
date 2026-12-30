---
title: "Cluster administration"
lang: en
track: kubernetes
kind: module
doc: overview
slug: 21a-cluster-administration
part: 3
levels: [1, 2, 3, 4]
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Cluster administration

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Managed clusters hide the control plane, but on your own servers you install, upgrade and repair it yourself. The standard tool is `kubeadm`, and the whole state of a cluster lives in etcd.

## Key ideas

- With `kubeadm` the control plane components are static pods from `/etc/kubernetes/manifests`.
- The cluster state is in etcd; without its backup the cluster cannot be restored.
- Upgrade one minor version at a time: control plane first, then nodes.
- Before working on a node run `drain`, afterwards `uncordon`.
- `kubeadm` certificates live for a year.

## Minimal example

```bash
kubeadm certs check-expiration   # on a control plane node
```

## When you need it

- ✅ Your own cluster on virtual machines or hardware, preparing for CKA.
- ❌ EKS, AKS, GKE: the provider runs the control plane and etcd.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | control plane layout, installation, certificates, etcd backup |
| [2. Advanced](advanced.en.md) | version upgrades, node maintenance, restore |
| [3. Expert](expert.en.md) | HA and quorum, version skew, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn kubernetes 21a-cluster-administration level 5` |
| 6. Tests | not generated yet — `/learn kubernetes 21a-cluster-administration level 6` |
| [Practicum](practice.en.md) | all commands in order with comments: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [02 · Architecture](../02-architecture/overview.en.md), [18 · Scheduling](../18-scheduling/overview.en.md)
- Nearby: [21 · Troubleshooting](../21-troubleshooting/overview.en.md)
