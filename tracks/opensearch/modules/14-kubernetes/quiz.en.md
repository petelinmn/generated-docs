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
updated: 2026-12-07
---

# Quiz: OpenSearch on Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many cluster managers survive the loss of one?

- A) At least 4
- B) 3
- C) 2
- D) 1

<details><summary>Answer</summary>

**B.** A majority of three is two.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What share of container memory usually goes to the heap?

- A) 10%
- B) 90%
- C) About half
- D) All of it

<details><summary>Answer</summary>

**C.** The rest is the file cache.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens with no TLS settings in the operator manifest?

- A) The cluster is not created
- B) Trusted certificates are issued
- C) TLS is off forever
- D) Demo certificates are used

<details><summary>Answer</summary>

**D.** Demo certificates are not for production.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What does `cluster.routing.allocation.enable: primaries` do?

- A) Allows allocating primaries only
- B) Deletes replicas
- C) Stops writes
- D) Moves primaries

<details><summary>Answer</summary>

**A.** Replicas are not copied needlessly.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A node is excluded with `exclude._name` but its shards stay. Why?

- A) The data is already gone
- B) They have nowhere to go
- C) The setting does not apply to nodes
- D) A restart is needed

<details><summary>Answer</summary>

**B.** Allocation obeys constraints.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is needed to grow a node's disk?

- A) Deleting the cluster
- B) Only changing the heap
- C) `allowVolumeExpansion` on the StorageClass
- D) A new namespace

<details><summary>Answer</summary>

**C.** Otherwise the PVC cannot grow.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which liveness approach is dangerous?

- A) Checking the TCP port
- B) Setting a startup probe
- C) Raising the timeout
- D) Requiring `green` status

<details><summary>Answer</summary>

**D.** Cluster degradation would restart every pod.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What, besides anti-affinity, protects against losing a zone?

- A) Allocation awareness on a zone attribute
- B) A PDB
- C) A CPU limit
- D) A bigger disk

<details><summary>Answer</summary>

**A.** Shard copies must be in different zones.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why not disable `legacyAPI` while old resources exist?

- A) Nothing happens
- B) The CRDs and objects get removed
- C) The operator slows down
- D) The password changes

<details><summary>Answer</summary>

**B.** Removing a CRD removes its objects.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to undo a bad major upgrade?

- A) Delete the pods
- B) Turn SmartScaler off
- C) Restore a snapshot into an old-version cluster
- D) Set `general.version` back

<details><summary>Answer</summary>

**C.** Downgrade is unsupported.
→ [Expert theory](expert.en.md)

</details>
