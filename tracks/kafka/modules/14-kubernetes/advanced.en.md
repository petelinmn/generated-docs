---
title: "Kafka on Kubernetes: advanced"
lang: en
track: kafka
kind: module
doc: advanced
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-28
---

# Kafka on Kubernetes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). External access, disks, zones and restarts.

## Listener types

| `type` | Access | Note |
|---|---|---|
| `internal` | inside the cluster only | the default for applications nearby |
| `loadbalancer` | a load balancer per broker | simple but costly |
| `nodeport` | ports on nodes | the client needs node addresses |
| `ingress` | through Ingress with TLS passthrough | the controller must support passthrough |
| `route` | OpenShift routes | OpenShift only |
| `cluster-ip` | per-broker services, unpublished | for your own proxy |

For external types the operator creates a bootstrap service and one service per broker and fills in the advertised addresses itself.

> ⚠️ Check: the listener types were not tested.

## Storage

- `jbod` allows adding volumes later; moving partitions between volumes is a separate operation.
- `deleteClaim: false` keeps data when the cluster is deleted.
- Growing a volume needs a StorageClass with `allowVolumeExpansion`; a volume cannot shrink.
- Local NVMe is fast, but losing the machine means re-replicating over the network.
- Watch fill level: a full disk takes that log directory out of service.

## Zones

The `rack.topologyKey` setting passes the node's zone to the broker (`broker.rack`), and Kafka spreads replicas over zones. The pods themselves must be spread with topology spread or anti-affinity rules. Cross-zone replication raises `acks=all` latency and the traffic bill; `replica.selector.class` lets consumers read from the nearest replica.

## A safe restart

```python
from confluent_kafka.admin import AdminClient, ConfigResource

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
topic = admin.list_topics("orders", timeout=10).topics["orders"]
config = list(admin.describe_configs([ConfigResource("topic", "orders")]).values())[0].result()
min_isr = int(config["min.insync.replicas"].value)


def blocks_writes(partition, broker_id):
    remaining = [r for r in partition.isrs if r != broker_id]
    return len(remaining) < min_isr


for partition in topic.partitions.values():
    print(f"partition {partition.id}: isr={partition.isrs} min.isr={min_isr} "
          f"restart of broker 1 blocks writes: {blocks_writes(partition, 1)}")
```

```text
partition 0: isr=[1] min.isr=1 restart of broker 1 blocks writes: True
partition 1: isr=[1] min.isr=1 restart of broker 1 blocks writes: True
partition 2: isr=[1] min.isr=1 restart of broker 1 blocks writes: True
```

There is only one replica here, so restarting the broker stops writes. With three replicas and `min.insync.replicas=2` one broker may restart, a second at the same time may not. Strimzi checks this before every restart; a plain `kubectl delete pod` does not. Check the cluster state like this:

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --describe --under-replicated-partitions
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --describe --under-min-isr-partitions
```

Empty output means every replica is in sync.

## Related materials

- [Expert theory](expert.en.md)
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
