---
title: "Quiz: RabbitMQ on Kubernetes"
lang: en
track: rabbitmq
kind: module
doc: quiz
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# Quiz: RabbitMQ on Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which resource describes a cluster?

- A) `HelmRelease`
- B) `RabbitmqCluster`
- C) `Deployment`
- D) `RabbitQueue`

<details><summary>Answer</summary>

**B.** The Cluster Operator watches `RabbitmqCluster`; the others are not its resources.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What must be installed before the operator?

- A) Service mesh
- B) Ingress controller
- C) cert-manager
- D) Prometheus

<details><summary>Answer</summary>

**C.** The manifest uses `Certificate` and `Issuer`; the rest is optional.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where is the default user's password?

- A) Always `guest`
- B) In the configuration ConfigMap
- C) In the pod status
- D) In the `<name>-default-user` secret

<details><summary>Answer</summary>

**D.** The operator generates credentials into a secret.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What keeps node data across pod recreation?

- A) The pod's PersistentVolumeClaim
- B) ConfigMap
- C) The cookie Secret
- D) The image layer

<details><summary>Answer</summary>

**A.** The volume outlives the pod; the other objects hold no messages.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 You changed `replicas` from 3 to 1. Result?

- A) Queues move to one node
- B) An `UnsupportedOperation` refusal, pods stay
- C) Two pods are deleted
- D) The cluster is recreated

<details><summary>Answer</summary>

**B.** Scale down is unsupported and nothing is migrated.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happened to PVCs after deleting the cluster resource?

- A) Turned into snapshots
- B) Moved to a new cluster
- C) Deleted with the cluster
- D) Kept forever

<details><summary>Answer</summary>

**C.** The PVCs went to `Terminating`. The habit from plain StatefulSets, where volumes stay, misleads here.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which image did a cluster without `spec.image` get?

- A) Always the newest
- B) One without management
- C) None: the field is mandatory
- D) The one set by the operator (4.3.4 here)

<details><summary>Answer</summary>

**D.** The version depends on the operator, not on what the registry has today.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is the pod's `preStop` for?

- A) Wait for quorum and drain the node
- B) Delete queues
- C) Back up messages
- D) Reissue the cookie

<details><summary>Answer</summary>

**A.** It runs `await_online_quorum_plus_one` and `drain`; it makes no backups.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is a volume smaller than the free disk threshold dangerous?

- A) It is not
- B) The disk alarm blocks publishing
- C) The pod is not scheduled
- D) The volume grows by itself

<details><summary>Answer</summary>

**B.** The operator's threshold is 2GB: the volume mounts, but free space is below it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which queues stay available after losing one node of three?

- A) Exclusive
- B) All kinds
- C) Quorum queues and streams
- D) Classic

<details><summary>Answer</summary>

**C.** Quorum queues and streams are replicated; classic and exclusive ones live on a single node.
→ [Expert theory](expert.en.md)

</details>
