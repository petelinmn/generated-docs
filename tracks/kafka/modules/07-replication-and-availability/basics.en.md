---
title: "Replication and availability: basic level"
lang: en
track: kafka
kind: module
doc: basics
slug: 07-replication-and-availability
part: 2
tags: [kafka, replication, isr, leader, min-insync-replicas, availability, fault-tolerance]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Replication and availability: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Producers](../02-producers/basics.en.md), [06 · Schemas and serialization](../06-schemas-and-serialization/basics.en.md) · **Time:** ~2 h

## What this module is about

All previous experiments ran on a single broker. That is not acceptable in production: a disk or a server fails, the orders stored on it are lost, and there is nowhere to write new ones. A failure of one machine must neither stop the shop nor destroy data. The questions:

1. **How does Kafka keep copies of the data** on several brokers, and which one is in charge?
2. **What happens when a broker fails**, and what does the application see?
3. **How many brokers can fail** while writes keep working and no data is lost?

[Module 02](../02-producers/basics.en.md#broker-acknowledgements-acks) already mentioned `acks` and "in-sync replicas". Here those terms get their meaning. After this module you can choose the replication factor and `min.insync.replicas`, read the state of a partition (leader, replicas, ISR) and explain why a write with `acks=all` stops while one with `acks=1` continues.

## Leaders, followers and the ISR

Every partition is stored on several brokers: these are its **replicas**. The number of replicas is the **replication factor** (RF). One replica is the **leader**: all writes and reads of the partition go through it. The others are **followers**: they continuously fetch new records from the leader and keep a copy.

An analogy: the master copy of a document sits in the head office and copies sit in branches. Edits are made only to the master, and branches synchronize with it. If the head office is unreachable, one of the branches with a fresh copy becomes the master.

The **ISR** (in-sync replicas) is the set of replicas that keep up with the leader. The leader is always in the ISR. Only an ISR member can become the new leader without losing acknowledged records: a lagging copy is missing the latest ones.

```mermaid
flowchart LR
    P[Producer] -->|write| L[Broker 3<br/>leader of partition 0]
    L -->|replicates| F1[Broker 1<br/>follower]
    L -->|replicates| F2[Broker 2<br/>follower]
    C[Consumer] -->|read| L
    subgraph ISR[ISR of partition 0: brokers 3, 1, 2]
        L
        F1
        F2
    end
```

## Preparation

A cluster of **three brokers** is needed. Stop the earlier Kafka containers (`docker rm -f kafka`, `docker compose down` in the folder with the file from module 06) to free the ports. Save as `compose.yaml`:

```yaml
services:
  kafka1:
    image: apache/kafka:4.3.1
    container_name: kafka1
    ports: ["9091:9091"]
    environment:
      CLUSTER_ID: MkU3OEVBNTcwNTJENDM2Qk
      KAFKA_NODE_ID: 1
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: HOST://:9091,INTERNAL://:19092,CONTROLLER://:29093
      KAFKA_ADVERTISED_LISTENERS: HOST://localhost:9091,INTERNAL://kafka1:19092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: HOST:PLAINTEXT,INTERNAL:PLAINTEXT,CONTROLLER:PLAINTEXT
      KAFKA_INTER_BROKER_LISTENER_NAME: INTERNAL
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@kafka1:29093,2@kafka2:29093,3@kafka3:29093
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_MIN_ISR: 2
      KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS: 0

  kafka2:
    image: apache/kafka:4.3.1
    container_name: kafka2
    ports: ["9092:9092"]
    environment:
      CLUSTER_ID: MkU3OEVBNTcwNTJENDM2Qk
      KAFKA_NODE_ID: 2
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: HOST://:9092,INTERNAL://:19092,CONTROLLER://:29093
      KAFKA_ADVERTISED_LISTENERS: HOST://localhost:9092,INTERNAL://kafka2:19092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: HOST:PLAINTEXT,INTERNAL:PLAINTEXT,CONTROLLER:PLAINTEXT
      KAFKA_INTER_BROKER_LISTENER_NAME: INTERNAL
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@kafka1:29093,2@kafka2:29093,3@kafka3:29093
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_MIN_ISR: 2
      KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS: 0

  kafka3:
    image: apache/kafka:4.3.1
    container_name: kafka3
    ports: ["9093:9093"]
    environment:
      CLUSTER_ID: MkU3OEVBNTcwNTJENDM2Qk
      KAFKA_NODE_ID: 3
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: HOST://:9093,INTERNAL://:19092,CONTROLLER://:29093
      KAFKA_ADVERTISED_LISTENERS: HOST://localhost:9093,INTERNAL://kafka3:19092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: HOST:PLAINTEXT,INTERNAL:PLAINTEXT,CONTROLLER:PLAINTEXT
      KAFKA_INTER_BROKER_LISTENER_NAME: INTERNAL
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@kafka1:29093,2@kafka2:29093,3@kafka3:29093
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_MIN_ISR: 2
      KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS: 0
```

Each node performs two roles at once (`broker` and `controller`); the three controllers form a quorum that stores cluster metadata ([module 01](../01-kafka-basics/basics.en.md#preparation), KRaft mode). Each broker has its own host port: 9091, 9092 and 9093. Start and check:

```bash
docker compose up -d
docker exec kafka1 /opt/kafka/bin/kafka-broker-api-versions.sh --bootstrap-server kafka1:19092 | grep -c "id:"
```

```text
3
```

All three brokers respond. The shared file `cluster.py` holds helpers for the experiments:

```python
import time

from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient, NewTopic

# Any live broker is enough to find the cluster; list all three so the client survives one failure
BOOTSTRAP = "localhost:9091,localhost:9092,localhost:9093"


def fresh_topic(name, partitions=3, replication=3, config=None):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            new_topic = NewTopic(name, num_partitions=partitions, replication_factor=replication, config=config or {})
            admin.create_topics([new_topic])[name].result()
            break
        except KafkaException as e:
            if "TOPIC_ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


def describe(name):
    """One line per partition: leader, replicas and the in-sync replicas (ISR)."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    topic = admin.list_topics(name, timeout=10).topics[name]
    lines = []
    for partition_id, p in sorted(topic.partitions.items()):
        lines.append(f"p{partition_id} leader={p.leader} replicas={list(p.replicas)} isr={sorted(p.isrs)}")
    return lines
```

- `BOOTSTRAP` lists all three brokers: the client needs any live one, and after a failure it finds the others.
- `fresh_topic` now accepts a replication factor.
- `describe` prints one line per partition: leader, list of replicas and the ISR.

## Replication

Create a topic with three partitions and three copies of each. The setting `min.insync.replicas=2` is needed a little later.

`create.py`:

```python
from cluster import describe, fresh_topic

# 3 partitions, 3 copies of each; a write with acks=all needs at least 2 in-sync copies
fresh_topic("replicated", partitions=3, replication=3, config={"min.insync.replicas": "2"})
print("\n".join(describe("replicated")))
```

```text
p0 leader=3 replicas=[3, 1, 2] isr=[1, 2, 3]
p1 leader=1 replicas=[1, 2, 3] isr=[1, 2, 3]
p2 leader=2 replicas=[2, 3, 1] isr=[1, 2, 3]
```

Reading the line `p0 leader=3 replicas=[3, 1, 2] isr=[1, 2, 3]`:

- `leader=3` — broker 3 serves partition 0. Leaders of different partitions are **spread** across brokers (3, 1, 2): the load is shared between machines.
- `replicas=[3, 1, 2]` — copies live on brokers 3, 1 and 2. The first one in the list is the **preferred leader**: the cluster tries to keep exactly that broker as leader.
- `isr=[1, 2, 3]` — all three copies are in sync.

## A leader failure

Stop broker 3 — the leader of partition 0 — look at the state, then write one record into each partition with `acks=all`. The program `send.py` takes the value of `acks` as an argument.

`state.py`:

```python
from cluster import describe

print("\n".join(describe("replicated")))
```

`send.py`:

```python
import sys

from confluent_kafka import Producer

from cluster import BOOTSTRAP

acks = sys.argv[1]
results = []


def on_delivery(err, msg):
    results.append("ok" if err is None else err.name())


producer = Producer({"bootstrap.servers": BOOTSTRAP, "acks": acks, "message.timeout.ms": 10000})
for i in range(3):
    producer.produce("replicated", value=f"order-{i}".encode(), partition=i, on_delivery=on_delivery)
producer.flush()
print(f"acks={acks}: {sorted(results)}")
```

```bash
docker stop kafka3
python state.py
python send.py all
```

```text
p0 leader=1 replicas=[3, 1, 2] isr=[1, 2]
p1 leader=1 replicas=[1, 2, 3] isr=[1, 2]
p2 leader=2 replicas=[2, 3, 1] isr=[1, 2]
acks=all: ['ok', 'ok', 'ok']
```

A few seconds after the stop:

- Broker 1 became the leader of partition 0: the cluster elected a new leader among the ISR replicas. The client refreshed its metadata and found the new leader itself, so the application needed no reconfiguration.
- Broker 3 dropped out of the ISR (`isr=[1, 2]` for all partitions). The `replicas` list did not change: broker 3 is still a replica, it just lags behind the leaders.
- A write with `acks=all` keeps succeeding: two in-sync replicas remain.

## `acks` and `min.insync.replicas`

Write durability is set by two settings that work only together:

- `acks=all` ([module 02](../02-producers/basics.en.md#broker-acknowledgements-acks)) — a write is acknowledged once **all** replicas currently in the ISR have received it;
- `min.insync.replicas` (a topic setting; 2 for our topic) — the **minimum** ISR size at which the leader accepts a write with `acks=all` at all. If the ISR is smaller, the write is rejected.

Without the second setting `acks=all` guarantees nothing: when the ISR has shrunk to the leader alone, "all in-sync replicas" is just the leader, and the write is acknowledged by one copy. `min.insync.replicas=2` forbids that: a write is acknowledged by at least two brokers.

Stop the second broker too: one of three is left.

```bash
docker stop kafka2
python state.py
python send.py all
python send.py 1
```

```text
p0 leader=1 replicas=[3, 1, 2] isr=[1]
p1 leader=1 replicas=[1, 2, 3] isr=[1]
p2 leader=1 replicas=[2, 3, 1] isr=[1]
acks=all: ['_MSG_TIMED_OUT', '_MSG_TIMED_OUT', '_MSG_TIMED_OUT']
acks=1: ['ok', 'ok', 'ok']
```

- With `acks=all` records are **not accepted**: the ISR has one replica, two are required. The client retries several times and, when `message.timeout.ms` expires, gets `_MSG_TIMED_OUT`. The system chose to stop writing rather than create an illusion of durability.
- With `acks=1` records go through: the leader is alive and that is enough for it. But they are **not protected**: only the leader acknowledged, and if it fails before the copies receive the record, the record is lost.

This is a trade-off between availability and durability: with `acks=all` and `min.insync.replicas=2` Kafka picks durability and stops writing, with `acks=1` it picks availability at the cost of possible loss.

## Recovery

Start the stopped brokers.

```bash
docker start kafka2 kafka3
python state.py
```

```text
p0 leader=1 replicas=[3, 1, 2] isr=[1, 2, 3]
p1 leader=1 replicas=[1, 2, 3] isr=[1, 2, 3]
p2 leader=1 replicas=[2, 3, 1] isr=[1, 2, 3]
```

After half a minute the brokers caught up with the leaders and returned to the ISR: `isr=[1, 2, 3]` everywhere. Writes with `acks=all` work again. The leaders did **not** return to the preferred ones: broker 1 remained the leader of all three partitions. Moving leaders back to the preferred replicas is done separately (a periodic broker check, setting `auto.leader.rebalance.enable`) and had not happened yet in the experiment.

## When to use

Three settings define which failures the system survives:

| RF | `min.insync.replicas` | `acks` | What it tolerates | What it loses |
|---|---|---|---|---|
| 1 | 1 | any | nothing: a single broker | a broker failure = data and availability loss |
| 2 | 2 | `all` | does not allow data loss | writes stop when any broker fails |
| 3 | 2 | `all` | **one broker failure:** writes and reads continue, no data loss | writes stop when two fail (reads remain) |
| 3 | 1 | `all` | two broker failures: writes continue | an acknowledgement may sit on one copy: loss if the leader fails |
| 3 | any | `1` | writes continue under any failure while the leader is alive | acknowledged by the leader alone: loss possible |

The usual choice for important data: RF=3, `min.insync.replicas=2`, `acks=all`. For logs and metrics, where losing a small share is acceptable and availability matters more, `acks=1` or a smaller RF is used.

**How many brokers are needed:** RF cannot exceed the number of brokers. A topic with RF=4 on three brokers cannot be created. RF=3 needs at least three brokers, and to survive one failure without stopping writes at `min.insync.replicas=2` there is no spare: three brokers survive one failure, and a second one already stops writes.

**Comparison with alternatives:**

| Criterion | Kafka partition replication | [RabbitMQ](../../../rabbitmq/overview.en.md) quorum queues | Database replication (primary and replicas) |
|---|---|---|---|
| Unit of replication | partition | queue | whole database or table |
| Who accepts writes | partition leader (different leaders for different partitions) | queue leader | primary node |
| Acknowledgement | `acks` + `min.insync.replicas` | acknowledgement by a majority of nodes | synchronous or asynchronous replication |
| Load across nodes | leaders spread across brokers | queue leaders on different nodes | writes on a single node |
| New leader election | automatic, from the ISR | automatic, by quorum | automatic or manual |

## Try it yourself

<details>
<summary>1. After one broker is stopped, did the replicas list in state.py change?</summary>

No. `replicas` shows where the copies **should** live and stays the same (`replicas=[3, 1, 2]`). Only `isr` changes: broker 3 left the in-sync replicas (`isr=[1, 2]`).

</details>

<details>
<summary>2. What happens when a topic is created with replication=4 on three brokers?</summary>

Creation fails with `INVALID_REPLICATION_FACTOR - Unable to replicate the partition 4 time(s): The target replication factor of 4 cannot be reached because only 3 broker(s) are registered or some brokers have all their log directories cordoned.` There cannot be more copies than brokers.

</details>

<details>
<summary>3. Create a topic with `min.insync.replicas` set to 1, stop two brokers and send records with acks=all. What happens?</summary>

The records go through (`['ok', 'ok', 'ok']`): for an ISR of one leader the minimum of 1 is met. But `acks=all` here means "the leader alone acknowledged", so there is no protection against loss. That is why `acks=all` without `min.insync.replicas` does not guarantee durability.

</details>

<details>
<summary>4. How can leaders be returned to the preferred ones immediately after recovery?</summary>

Run the preferred leader election manually: the tool `kafka-leader-election.sh` with type `PREFERRED`. Automatically this is done by the periodic broker check, but not instantly.

</details>

## Common beginner mistakes

- ❌ RF=1 in production → ✅ at least RF=3 for important topics.
- ❌ `acks=all` with `min.insync.replicas=1` → ✅ `all` protects only together with `min.insync.replicas` of at least 2.
- ❌ `acks=1` for important data → ✅ a record acknowledged by the leader alone is lost if it fails.
- ❌ Assuming leaders return to their places right after recovery → ✅ they may stay on other brokers.
- ❌ Two brokers "for safety" with RF=2 → ✅ with `min.insync.replicas=2` the failure of either one stops writes; to tolerate a failure you need three brokers and RF=3.
- ❌ Confusing `replicas` and `isr` → ✅ `replicas` is where the copies should be, `isr` is which copies are in sync now.

## Summary

- A partition is stored on several brokers: the leader serves writes and reads, followers copy data.
- The ISR is the set of replicas that keep up with the leader; a new leader is chosen only from it.
- When a leader fails, the cluster elects a new one within seconds, and clients find it themselves.
- `acks=all` is reliable only together with `min.insync.replicas` of at least 2: then a write is acknowledged by at least two brokers.
- If the number of in-sync replicas drops below `min.insync.replicas`, writes with `acks=all` stop: durability is chosen over availability.
- For important data: RF=3, `min.insync.replicas=2`, `acks=all`; such a cluster tolerates the failure of one broker.

**Next:** Kafka stores and replicates data, but how do you load the contents of databases and files into it without writing a producer by hand? [Module 08 · Kafka Connect](../08-kafka-connect/overview.en.md) presents a ready-made data transfer mechanism. How the controller quorum and leader election work is covered in the [advanced theory](advanced.en.md) of this module.

## Related materials

- Next: [advanced theory](advanced.en.md) — controller quorum, leader election
- Earlier: [06 · Schemas and serialization](../06-schemas-and-serialization/basics.en.md), [02 · Producers](../02-producers/basics.en.md)
- Next module: [08 · Kafka Connect](../08-kafka-connect/overview.en.md)
- Analog in another track: [RabbitMQ: clustering and quorum queues](../../../rabbitmq/modules/08-clustering/basics.en.md)

## Sources

- [Apache Kafka: Replication](https://kafka.apache.org/documentation/#replication)
- [Apache Kafka: Topic configs — min.insync.replicas](https://kafka.apache.org/documentation/#topicconfigs_min.insync.replicas)
- [Apache Kafka: Producer configs — acks](https://kafka.apache.org/documentation/#producerconfigs_acks)
- [Apache Kafka: Broker configs — auto.leader.rebalance.enable](https://kafka.apache.org/documentation/#brokerconfigs_auto.leader.rebalance.enable)
