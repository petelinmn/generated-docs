---
title: "Kafka on Kubernetes: basics"
lang: en
track: kafka
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-08
---

# Kafka on Kubernetes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Why Kafka is awkward for Kubernetes and which resources Strimzi uses.

## Broker addresses

A client first connects to the bootstrap address, receives metadata and from then on talks to brokers at the addresses they advertise:

```python
from confluent_kafka.admin import AdminClient

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
metadata = admin.list_topics(timeout=10)
for broker in metadata.brokers.values():
    print("broker", broker.id, "advertises", f"{broker.host}:{broker.port}")
```

```text
broker 1 advertises localhost:9092
```

If an advertised address is unreachable, bootstrap succeeds while producing and consuming hang. It is the most common mistake when reaching Kafka from outside the cluster.

## Installing Strimzi

```bash
kubectl create namespace kafka
kubectl create -f 'https://strimzi.io/install/latest?namespace=kafka' -n kafka
kubectl wait kafka/my-cluster --for=condition=Ready --timeout=300s -n kafka   # after applying a cluster
```

Version 1.3.1 supports Kafka 4.2.x and 4.3.x and was tested on Kubernetes 1.32–1.37. For reproducibility in production install a specific release, not `latest`.

> ⚠️ Check: the commands come from the quickstart and were not executed.

## The cluster

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: controller
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [controller]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 20Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: broker
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [broker]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 100Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: Kafka
metadata:
  name: my-cluster
spec:
  kafka:
    version: 4.3.1
    metadataVersion: 4.3-IV0
    listeners:
      - name: tls
        port: 9093
        type: internal
        tls: true
        authentication:
          type: tls
    authorization:
      type: simple
    rack:
      topologyKey: topology.kubernetes.io/zone
    config:
      default.replication.factor: 3
      min.insync.replicas: 2
      offsets.topic.replication.factor: 3
      transaction.state.log.replication.factor: 3
      transaction.state.log.min.isr: 2
  entityOperator:
    topicOperator: {}
    userOperator: {}
```

A `KafkaNodePool` describes a group of nodes with a role and their volumes; `Kafka` holds the shared settings. Three controllers form a quorum, three brokers host three replicas.

> ⚠️ Check: the manifest was only checked to be valid YAML and was not applied.

## Topics and users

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

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaUser
metadata:
  name: billing
  labels:
    strimzi.io/cluster: my-cluster
spec:
  authentication:
    type: tls
  authorization:
    type: simple
    acls:
      - resource: {type: topic, name: orders}
        operations: [Read, Describe]
      - resource: {type: group, name: billing}
        operations: [Read]
```

The Topic and User Operators reconcile these resources with the cluster; a secret with the user's certificate is created automatically. Do not change the same topics behind the resources' back: the operator restores the manifest values.

> ⚠️ Check: the resources were not applied.

## Related materials

- [Advanced theory](advanced.en.md)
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
