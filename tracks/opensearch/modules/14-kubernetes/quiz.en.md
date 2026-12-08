---
title: "Quiz: OpenSearch on Kubernetes"
lang: en
track: opensearch
kind: module
doc: quiz
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-08
---

# Quiz: OpenSearch on Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What keeps a node's data when its pod is recreated?

- A) A Service
- B) A PersistentVolumeClaim
- C) The container layer
- D) A ConfigMap

<details><summary>Answer</summary>

**B.** The volume outlives the pod.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How many cluster managers survive the loss of one?

- A) 1
- B) At least 4
- C) 3
- D) 2

<details><summary>Answer</summary>

**C.** A majority of three is two.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What share of container memory usually goes to the heap?

- A) All of it
- B) 10%
- C) 90%
- D) About half

<details><summary>Answer</summary>

**D.** The rest is the file cache.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens with no TLS settings in the operator manifest?

- A) Demo certificates are used
- B) The cluster is not created
- C) Trusted certificates are issued
- D) TLS is off forever

<details><summary>Answer</summary>

**A.** Demo certificates are not for production.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `cluster.routing.allocation.enable: primaries` do?

- A) Moves primaries
- B) Allows allocating primaries only
- C) Deletes replicas
- D) Stops writes

<details><summary>Answer</summary>

**B.** Replicas are not copied needlessly.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A node is excluded with `exclude._name` but its shards stay. Why?

- A) A restart is needed
- B) The data is already gone
- C) They have nowhere to go
- D) The setting does not apply to nodes

<details><summary>Answer</summary>

**C.** Allocation obeys constraints.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is needed to grow a node's disk?

- A) A new namespace
- B) Deleting the cluster
- C) Only changing the heap
- D) `allowVolumeExpansion` on the StorageClass

<details><summary>Answer</summary>

**D.** Otherwise the PVC cannot grow.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which liveness approach is dangerous?

- A) Requiring `green` status
- B) Checking the TCP port
- C) Setting a startup probe
- D) Raising the timeout

<details><summary>Answer</summary>

**A.** Cluster degradation would restart every pod.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What, besides anti-affinity, protects against losing a zone?

- A) A bigger disk
- B) Allocation awareness on a zone attribute
- C) A PDB
- D) A CPU limit

<details><summary>Answer</summary>

**B.** Shard copies must be in different zones.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why not disable `legacyAPI` while old resources exist?

- A) The password changes
- B) Nothing happens
- C) The CRDs and objects get removed
- D) The operator slows down

<details><summary>Answer</summary>

**C.** Removing a CRD removes its objects.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How to undo a bad major upgrade?

- A) Set `general.version` back
- B) Delete the pods
- C) Turn SmartScaler off
- D) Restore a snapshot into an old-version cluster

<details><summary>Answer</summary>

**D.** Downgrade is unsupported.
→ [Expert theory](expert.en.md)

</details>
