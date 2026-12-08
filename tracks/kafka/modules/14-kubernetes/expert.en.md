---
title: "Kafka on Kubernetes: expert"
lang: en
track: kafka
kind: module
doc: expert
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-08
---

# Kafka on Kubernetes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Upgrades, rebalancing, monitoring and gotchas.

## Upgrade order

1. Upgrade the Strimzi operator (it must support the current Kafka version).
2. Raise `spec.kafka.version`: brokers restart one at a time.
3. Make sure everything is stable and only then raise `metadataVersion`.

```console
$ kafka-features.sh --bootstrap-server localhost:9092 describe
Feature: metadata.version SupportedMinVersion: 3.3-IV3 SupportedMaxVersion: 4.3-IV0 FinalizedVersionLevel: 4.3-IV0
```

While `metadataVersion` stays old the binary version can be rolled back; after raising it a downgrade is usually impossible.

> ⚠️ Check: an upgrade through Strimzi was not performed.

## Scaling and rebalancing

A new broker is empty: existing partitions do not move to it on their own. Strimzi uses Cruise Control: it is enabled in `spec.cruiseControl`, and a `KafkaRebalance` resource requests a plan that is approved before execution. Before removing brokers their partitions must be moved away. Adding partitions to a topic changes key distribution, and the number cannot be reduced.

> ⚠️ Check: Cruise Control and KafkaRebalance were not run.

## Resources and monitoring

- A few gigabytes of heap usually suffice for a broker (`jvmOptions`); the rest of the container memory is page cache: see [internals](../13-internals/overview.en.md).
- A CPU limit causes throttling and rising replication latency.
- Metrics are enabled with `metricsConfig`; group lag is collected by Kafka Exporter (`spec.kafkaExporter`).
- The key signals: under-replicated and under-min-ISR partitions, lag, disk usage, controller availability.

> ⚠️ Check: the monitoring settings were not tested.

## Gotchas

- Deleting a `KafkaTopic` deletes the topic and its data.
- Removing the CRDs when uninstalling the operator removes every cluster described by them.
- Without explicit anti-affinity different nodes are not guaranteed.
- A PodDisruptionBudget limits voluntary evictions only.
- Old examples with `v1beta2`, ZooKeeper or StatefulSets do not match current versions: take examples from the same release as the operator.
- Cluster certificates expire; clients must pick up the renewed CA.

## Interview questions

<details><summary>1. Why does bootstrap work while sending hangs?</summary>

The advertised addresses are unreachable.

→ [basics](basics.en.md#broker-addresses)

</details>

<details><summary>2. What does a `KafkaNodePool` describe?</summary>

A group of nodes with roles and volumes.

→ [basics](basics.en.md#the-cluster)

</details>

<details><summary>3. What happens to a manual change of a managed topic?</summary>

The manifest value comes back.

→ [basics](basics.en.md#topics-and-users)

</details>

<details><summary>4. The downside of a `loadbalancer` listener?</summary>

A paid balancer per broker.

→ [advanced](advanced.en.md#listener-types)

</details>

<details><summary>5. What does `rack` give?</summary>

Replicas in different zones.

→ [advanced](advanced.en.md#zones)

</details>

<details><summary>6. When may a broker restart with RF=3 and min.isr=2?</summary>

When the other replicas are in sync.

→ [advanced](advanced.en.md#a-safe-restart)

</details>

<details><summary>7. Why raise `metadataVersion` last?</summary>

Downgrade becomes impossible.

→ [expert](expert.en.md#upgrade-order)

</details>

<details><summary>8. Do partitions move to a new broker by themselves?</summary>

No.

→ [expert](expert.en.md#scaling-and-rebalancing)

</details>

<details><summary>9. What happens when a `KafkaTopic` is deleted?</summary>

The topic is deleted.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Replication and availability](../../modules/07-replication-and-availability/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [13 · Internals](../../modules/13-internals/overview.en.md)
- [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)
- [Kubernetes: CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [OpenSearch on Kubernetes](../../../opensearch/modules/14-kubernetes/overview.en.md)

## Sources

- [Strimzi supported versions](https://strimzi.io/downloads/)
- [Strimzi quickstart](https://strimzi.io/quickstarts/)
- [Persistent cluster example 1.3.1](https://github.com/strimzi/strimzi-kafka-operator/blob/1.3.1/examples/kafka/kafka-persistent.yaml)
- [Deploying and managing Strimzi](https://strimzi.io/docs/operators/latest/deploying)
