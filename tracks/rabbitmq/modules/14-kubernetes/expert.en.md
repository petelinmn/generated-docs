---
title: "RabbitMQ on Kubernetes: expert"
lang: en
track: rabbitmq
kind: module
doc: expert
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ on Kubernetes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## `RabbitmqCluster` fields

| Field | Purpose | Default (per the docs) |
|---|---|---|
| `spec.replicas` | number of nodes | 1; can go to 0 and back, cannot be reduced; even numbers are discouraged |
| `spec.image` | image | the community image with management |
| `spec.resources` | CPU and memory | requests 1 CPU and 2Gi, limits 2 CPU and 2Gi |
| `spec.persistence.storage` | volume size | 10Gi; `0` disables |
| `spec.persistence.storageClassName` | storage class | the cluster default |
| `spec.rabbitmq.additionalConfig` | `rabbitmq.conf` lines | none |
| `spec.rabbitmq.additionalPlugins` | plugins | none beyond the operator's own |

There are two operators: the **Cluster Operator** manages the cluster, the **Messaging Topology Operator** manages queues, exchanges and users as Kubernetes resources (not checked here).

## Resource status

The `AllReplicasReady`, `ClusterAvailable`, `NoWarnings` and `ReconcileSuccess` conditions in `status.conditions`; failure reasons appear there and in events.

## Pitfalls

1. **No cert-manager** — the operator does not come up.
2. **Reducing replicas** is accepted by the API but not performed: check `ReconcileSuccess`.
3. **Deleting the resource deletes the data.**
4. **A volume smaller than `disk_free_limit`** (2GB from the operator) — expect the disk alarm and blocked publishing.
5. **The default image may lag** behind the newest broker release.
6. **`podManagementPolicy: Parallel`** — pods start together, do not rely on order.
7. **Replicas do not protect a classic queue**: it lives on one node; use quorum queues or streams ([module 07](../07-queue-types/overview.en.md)).

## Interview questions

<details><summary>1. Why an operator when there is a StatefulSet?</summary>

It knows how to stop safely and builds configuration, secrets and peer discovery.

</details>
<details><summary>2. What is the headless service for?</summary>

Stable DNS names of pods, which form the node names.

</details>
<details><summary>3. Why do a stable volume and pod name matter?</summary>

The data directory is tied to the node name.

</details>
<details><summary>4. How do you limit broker memory?</summary>

By the container limit; in the checked configuration the operator gave the broker 80% of it.

</details>
<details><summary>5. What happens when replicas are reduced?</summary>

An `UnsupportedOperation` refusal.

</details>
<details><summary>6. How do you back up the topology?</summary>

`rabbitmqctl export_definitions` or the HTTP API; messages are not included.

</details>
<details><summary>7. Why such a long grace period?</summary>

To avoid stopping a node while that would break quorum.

</details>
<details><summary>8. Why an odd number of replicas?</summary>

Because of the Raft majority.

</details>
<details><summary>9. Where does an application get the password?</summary>

From the `<name>-default-user` secret; better create a separate user with narrow permissions.

</details>
<details><summary>10. Trick question: three replicas mean three copies of every message?</summary>

No, only in replicated queue types.

</details>

## Related materials

- [Monitoring and operations](../09-monitoring/overview.en.md)

## Sources

- [Installing the Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/install-operator)
- [Using the Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/using-operator)
