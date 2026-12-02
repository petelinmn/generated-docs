---
title: "Monitoring: basics"
lang: en
track: kafka
kind: module
doc: basics
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Monitoring: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

One Apache Kafka 4.3.1 broker in Docker (`apache/kafka:4.3.1`, container `kafka`, port 9092) and `confluent-kafka` 2.16.2; the outputs are copied from the runs. The common setup with helpers: `kafka` runs a Kafka tool in the container, `fresh` recreates a topic, `produce` publishes records.
```python
import json, subprocess, time
from confluent_kafka import Consumer, Producer, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"
admin = AdminClient({"bootstrap.servers": BOOTSTRAP})

def kafka(tool, *args):
    """Run a Kafka CLI tool inside the container and return its output."""
    cmd = ["docker", "exec", "kafka", f"/opt/kafka/bin/{tool}", "--bootstrap-server", "localhost:9092", *args]
    r = subprocess.run(cmd, capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def fresh(topic, partitions=3):
    if topic in admin.list_topics().topics:
        admin.delete_topics([topic])[topic].result()
    time.sleep(1)
    admin.create_topics([NewTopic(topic, partitions, 1)])[topic].result()
    time.sleep(1)

def produce(topic, n, key_mod=None):
    p = Producer({"bootstrap.servers": BOOTSTRAP})
    for i in range(n):
        p.produce(topic, f"m{i}".encode(), key=None if key_mod is None else str(i % key_mod).encode())
    p.flush()
```

> On Windows in Git Bash set `MSYS_NO_PATHCONV=1` before `docker exec … /opt/kafka/…` commands, otherwise the path gets mangled.

## What lag is

A consumer reads a partition by offset and periodically **commits** it to the group. The end of the log grows while producers write. The difference between the two is the **lag**: how many records the consumer has not processed yet. It is the main health indicator of consumers: it answers "do they keep up".

Experiment: 900 records are written to the topic `mon` with three partitions, a consumer of the group `mon-group` read 600 and committed the offsets:
```python
fresh("mon")
produce("mon", 900)                                         # about 300 per partition, no keys

consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "mon-group",
                     "auto.offset.reset": "earliest", "enable.auto.commit": False})
consumer.subscribe(["mon"])
taken = 0
while taken < 600:                                          # read 600 of 900 and commit
    msg = consumer.poll(2.0)
    if msg is not None and not msg.error():
        taken += 1
consumer.commit(asynchronous=False)
print("consumed and committed:", taken)
```

```text
consumed and committed: 600
```

## The kafka-consumer-groups tool

```python
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group"))
```

```text
GROUP           TOPIC           PARTITION  CURRENT-OFFSET  LOG-END-OFFSET  LAG             CONSUMER-ID                                  HOST            CLIENT-ID
mon-group       mon             0          310             610             300             rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka
mon-group       mon             1          150             150             0               rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka
mon-group       mon             2          140             140             0               rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka
```

- `CURRENT-OFFSET` is the group's committed offset, `LOG-END-OFFSET` the end of the log, `LAG` their difference.
- Records without keys landed in the partitions unevenly (610, 150 and 140; 566, 167 and 167 in another run): only partition 0 has lag, 300 records unread.
- A group's total lag is the sum over partitions; look at **both the sum and the maximum**: one lagging partition hides in the average.
- `CONSUMER-ID`, `HOST` and `CLIENT-ID` show who owns a partition.

## Group state and members

```python
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group", "--state"))
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group", "--members"))
print(kafka("kafka-consumer-groups.sh", "--list"))
```

```text
GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
mon-group       localhost:9092  (1)       range                Stable               1

GROUP           CONSUMER-ID                                  HOST            CLIENT-ID       #PARTITIONS
mon-group       rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka         3
mon-group
```

`Stable` means the group works and partitions are assigned. `Empty` means a group without members (offsets are kept), `PreparingRebalance` and `CompletingRebalance` a rebalance ([module 03](../03-consumers-and-groups/basics.en.md)).

## Lag in application code

The same lag is computed on the client: `get_watermark_offsets` gives the end of the log, `committed` the committed offsets.
```python
def lag(group, topic, brokers=BOOTSTRAP):
    """Lag per partition: end offset minus committed offset (computed on the client)."""
    c = Consumer({"bootstrap.servers": brokers, "group.id": group, "enable.auto.commit": False})
    partitions = [TopicPartition(topic, p) for p in c.list_topics(topic).topics[topic].partitions]
    committed = {tp.partition: tp.offset for tp in c.committed(partitions)}
    result = {}
    for tp in partitions:
        low, high = c.get_watermark_offsets(tp)
        done = committed[tp.partition] if committed[tp.partition] >= 0 else low
        result[tp.partition] = high - done
    c.close()
    return result

print("lag by partition:", lag("mon-group", "mon"), "total:", sum(lag("mon-group", "mon").values()))
```

```text
lag by partition: {0: 300, 1: 0, 2: 0} total: 300
```

If a partition has no committed offset (a negative value), lag is counted from the start of the log; otherwise a new group would show a negative number.

## Growing lag

Stop reading and keep writing:
```python
produce("mon", 300)                                         # the consumer is not polling now
print("after 300 more:  total lag", sum(lag("mon-group", "mon").values()))
time.sleep(3)
print("still stalled:   total lag", sum(lag("mon-group", "mon").values()))
```

```text
after 300 more:  total lag 600
still stalled:   total lag 600
```

Lag grew from 300 to 600 and does not fall: the consumer does not poll the broker. An alert is built not on the value but on the **trend**: lag that grows or does not shrink for several minutes.

## Common beginner mistakes

- ❌ Looking only at the total lag → ✅ per partition and the maximum too.
- ❌ Counting lag from the number of records in a topic → ✅ lag is the log end minus the group's committed offset.
- ❌ Not committing offsets (`enable.auto.commit=False` and a forgotten `commit`) → ✅ otherwise lag does not shrink although the records were processed.
- ❌ Expecting lag to fall without `poll` → ✅ a consumer that does not call `poll` reads nothing.
- ❌ Ignoring the state `PreparingRebalance` → ✅ frequent rebalances stop reading.

## Related materials

- Next: [advanced theory](advanced.en.md) — JMX, broker metrics, client statistics
- Before: [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md)
- Next module: [10 · Performance](../10-performance/overview.en.md)
- RabbitMQ analogue: [Monitoring](../../../rabbitmq/modules/09-monitoring/basics.en.md)

## Sources

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: Basic Kafka operations (consumer groups)](https://kafka.apache.org/43/operations/basic-kafka-operations/)
