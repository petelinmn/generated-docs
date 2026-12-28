---
title: "Kafka on Kubernetes"
lang: en
track: kafka
kind: module
doc: overview
slug: 14-kubernetes
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-28
---

# Kafka on Kubernetes

🌐 [Русский](overview.ru.md) · **English**

> Running Kafka on Kubernetes: the Strimzi operator, broker addresses, volumes, zones and upgrades without downtime.

## In short

Kafka brokers are not interchangeable: each has its own id, address and data, and a client connects to a particular partition leader. So a cluster cannot be assembled from a Deployment and a Service, and the Strimzi operator builds it from declarative resources. The metadata checks ran on a single Kafka 4.3.1 broker in Docker; **Strimzi and the manifests were not run on Kubernetes** and come from the documentation and examples of version 1.3.1.

## Key ideas

- A client needs an address for each broker, not just a shared one.
- Broker data lives on a persistent volume.
- Three replicas, `min.insync.replicas=2` and different zones.
- Restarts go one at a time and only when safe.
- Topics and users are declared as resources too.

## Minimal example

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaTopic
metadata:
  name: orders
  labels:
    strimzi.io/cluster: my-cluster
spec:
  partitions: 12
  replicas: 3
  config:
    retention.ms: 604800000
```

## When to use and when not

| Option | When it fits |
|---|---|
| A managed service (cloud ones included) | you do not want to operate brokers |
| Strimzi | Kubernetes is already there with a team that knows Kafka |
| Virtual machines | big clusters on local disks without stateful Kubernetes experience |
| A single container | development and tests only |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | what is special about Kafka in a cluster and the Strimzi resources |
| [2. Advanced theory](advanced.en.md) | listeners, storage, zones, safe restarts and upgrades |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka 14-kubernetes level 5` |
| 6. Tests | not created yet — `/learn kafka 14-kubernetes level 6` |

## Related materials

- [07 · Replication and availability](../../modules/07-replication-and-availability/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [13 · Internals](../../modules/13-internals/overview.en.md)
- [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)
- [Kubernetes: CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [OpenSearch on Kubernetes](../../../opensearch/modules/14-kubernetes/overview.en.md)
