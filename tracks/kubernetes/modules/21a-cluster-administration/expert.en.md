---
title: "Cluster administration: expert"
lang: en
track: kubernetes
kind: module
doc: expert
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Cluster administration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood: quorum

etcd uses [Raft](../../../distributed-systems/overview.en.md) consensus: a write is confirmed by a majority of members.

| Members | Quorum | Failures survived |
|---|---|---|
| 1 | 1 | 0 |
| 3 | 2 | 1 |
| 4 | 3 | 1 |
| 5 | 3 | 2 |

An even number adds no resilience. Without quorum the cluster accepts no changes, but running pods keep working.

A HA `kubeadm` cluster needs a shared API address: `kubeadm init --control-plane-endpoint <lb>:6443 --upload-certs`. etcd is either on the control plane nodes (stacked) or separate (external) — costlier, but a node failure does not take two components at once.

## Version skew

| Component | Relative to kube-apiserver |
|---|---|
| other apiservers in HA | within 1 minor |
| controller-manager, scheduler | not newer, at most 1 older |
| kubelet, kube-proxy | not newer, at most 3 older |
| kubectl | ±1 |

## Reference

| Path or command | What is there |
|---|---|
| `/etc/kubernetes/manifests` | static pods |
| `/etc/kubernetes/pki` | CAs and certificates |
| `/etc/kubernetes/*.conf` | components' kubeconfigs |
| `/var/lib/etcd` | etcd data |
| `/var/lib/kubelet` | kubelet state |
| `kubeadm init phase …` | individual installation steps |
| `etcdctl endpoint status -w table` | leader, database size |
| `etcdctl member list` | cluster members |
| `etcdctl defrag` | reclaim space in the database file |

## Gotchas

- `kubeadm certs check-expiration` does not show the kubelet certificate: it rotates separately.
- Changing `kubeadm-config` does not by itself change the manifests already created.
- The etcd database has a quota; on reaching it the cluster goes into read-and-delete mode — compaction and defrag are needed.
- `kubectl delete pod` does not restart a static pod: only its mirror object is deleted.
- The `ca.key` on a node lets anyone mint an administrator.

## Code review

Bad:

```bash
# nightly cron on the control plane node
etcdctl snapshot save /var/lib/etcd/backup.db
```

Comments: the copy sits inside the data directory on the same node, is overwritten, not verified and not encrypted; no certificates are given.

Better: a dated name in a separate directory, a check with `etcdutl snapshot status`, encryption, upload to external storage, removal of old copies and an alert on failure.

## Code review checklist

- Does the backup leave the node and is it encrypted?
- Is restore tested?
- Do the PDBs allow eviction?
- Is no minor version skipped?
- Are components restarted after renewing certificates?
- Are there no snapshots or keys in the repository?

## Interview questions

**1. What is a static pod?**

<details><summary>Answer</summary>

A pod kubelet starts from a local file.

</details>

**2. What is lost without etcd?**

<details><summary>Answer</summary>

The whole description of the cluster; running containers keep working for a while.

</details>

**3. Why an odd number of members?**

<details><summary>Answer</summary>

An even one does not raise the number of tolerated failures.

</details>

**4. `cordon` versus `drain`?**

<details><summary>Answer</summary>

Forbidding scheduling versus forbidding and evicting.

</details>

**5. The upgrade order?**

<details><summary>Answer</summary>

apiserver, then the other control plane components, then kubelet.

</details>

**6. Why did everything break after a year?**

<details><summary>Answer</summary>

The certificates expired.

</details>

**7. Are etcd backups needed in a managed cluster?**

<details><summary>Answer</summary>

There is no access to etcd; you copy objects and application data.

</details>

**8. Why is `drain` stuck?**

<details><summary>Answer</summary>

A PodDisruptionBudget does not permit eviction.

</details>

**9. `etcdctl` or `etcdutl` for restoring?**

<details><summary>Answer</summary>

`etcdutl`.

</details>

**10. Why is a node `NotReady` right after `init`?**

<details><summary>Answer</summary>

No CNI is installed.

</details>

## Cheat sheet

- A backup before any maintenance.
- One minor version at a time.
- drain → work → uncordon.

## Related materials

- [Troubleshooting](../21-troubleshooting/expert.en.md)

## Sources

- [Version skew policy](https://kubernetes.io/releases/version-skew-policy/)
- [HA topology](https://kubernetes.io/docs/setup/production-environment/tools/kubeadm/ha-topology/)
