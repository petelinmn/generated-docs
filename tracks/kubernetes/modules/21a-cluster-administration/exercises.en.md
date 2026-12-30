---
title: "Exercises: Cluster administration"
lang: en
track: kubernetes
kind: module
doc: exercises
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Exercises: Cluster administration

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Certificate expiry

**Task:** in the container from the practicum find out when certificates expire.

**Expected result:** a table with about a year remaining.

<details><summary>Hint</summary>

`kubeadm certs`.

</details>

<details><summary>Solution</summary>

```bash
docker exec learn-kubeadm kubeadm certs check-expiration
```

</details>

## 2. 🟡 A dated copy

**Task:** save an etcd snapshot to a file with the date in its name and check it.

**Expected result:** the `snapshot status` table.

<details><summary>Hint</summary>

`date` is evaluated on the host.

</details>

<details><summary>Solution</summary>

```bash
F=/tmp/snap-$(date +%F).db
MSYS_NO_PATHCONV=1 docker exec learn-etcd etcdctl snapshot save "$F"
MSYS_NO_PATHCONV=1 docker exec learn-etcd etcdutl snapshot status "$F" -w table
```

</details>

## 3. 🔴 A maintenance plan

**Task:** write the order for replacing memory on one worker node.

**Expected result:** steps with checks.

<details><summary>Hint</summary>

PDBs and spare capacity.

</details>

<details><summary>Solution</summary>

1. Check that the other nodes have enough resources and that PDBs permit eviction.
2. `kubectl drain <node> --ignore-daemonsets`.
3. Power off, replace the memory, power on.
4. Wait for `Ready`, run `kubectl uncordon <node>`.

</details>
