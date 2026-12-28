---
title: "Monitoring: basics"
lang: en
track: kafka
kind: module
doc: basics
slug: 09-monitoring
part: 2
tags: [kafka, monitoring, consumer-lag, jmx, metrics, operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Monitoring: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md), [07 · Replication and availability](../07-replication-and-availability/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The order system works: producers write, consumers (warehouse, shipping, emails) read. But "works" has to be checked: a consumer may hang or fail to keep up with the stream, and orders will be processed hours late although no error appears anywhere. The broker does not raise an exception when a reader is silent. A metric is needed that tells whether the consumers keep up.

The module answers:

1. **What is lag**, and how do you read it from the console and from code?
2. **How do you learn the state of a consumer group:** who is in it, who owns which partitions?
3. **Which signals besides lag describe cluster health**, and how do you build alerts?

In [module 03](../03-consumers-and-groups/basics.en.md) a consumer commits offsets in the group, and [module 07](../07-replication-and-availability/basics.en.md) introduced the ISR. Here they are used as metrics. After this module you can measure the lag of every group, read the output of `kafka-consumer-groups.sh` and tell a consumer problem from a broker problem.

## What lag is

A consumer reads a partition by offset and periodically **commits** it in the group. The end of the log grows while producers write. The difference between the end of the log and the committed offset is the **lag**: how many records the consumer has not processed yet.

An analogy: the order queue in a warehouse. Receiving puts orders on a shelf (the end of the log), the picker takes them in order and puts a bookmark at the last one picked (the committed offset). The number of orders between the bookmark and the end of the shelf is the lag. If it grows, the picker is too slow or not working.

```mermaid
flowchart LR
    subgraph Partition
        A[0..99<br/>processed] --> B[100..299<br/>lag = 200]
    end
    CO[committed offset = 100] -.-> B
    LE[log end = 300] -.-> B
```

Lag is the main health metric of consumers: it answers the question "do they keep up".

## Preparation

A broker from [module 01](../01-kafka-basics/basics.en.md#preparation) (container `kafka`, port 9092) and `confluent-kafka` are needed. Helpers — file `kafka_utils.py`:

```python
import os
import subprocess
import time

from confluent_kafka import Consumer, Producer, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"
CONTAINER = "kafka"


def kafka(tool, *args):
    """Run a Kafka CLI tool inside the broker container and return its output."""
    command = ["docker", "exec", CONTAINER, f"/opt/kafka/bin/{tool}",
               "--bootstrap-server", "localhost:9092", *args]
    # MSYS_NO_PATHCONV keeps Git Bash on Windows from rewriting the /opt/... path
    result = subprocess.run(command, capture_output=True, text=True,
                            env={**os.environ, "MSYS_NO_PATHCONV": "1"})
    return (result.stdout + result.stderr).strip()


def fresh_topic(name, partitions=3):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, partitions, 1)])[name].result()
            break
        except Exception as e:
            if "ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


def produce(topic, count, partitions=3):
    """Write `count` records, spread evenly: record i goes to partition i % partitions."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for i in range(count):
        producer.produce(topic, f"order-{i}".encode(), partition=i % partitions)
    producer.flush()
```

- `kafka` runs a Kafka tool inside the broker container and returns its output.
- `fresh_topic` re-creates an empty topic.
- `produce` writes records evenly across partitions, so lag in the experiments is predictable.

## Lag in the console

The experiment: 900 records are written to the topic `orders-mon` with three partitions (300 each). The group `shipping` reads them but processes partition 0 slowly: 100 records are read from it, all 300 from the other two. The consumer commits offsets and the group state is shown.

`lag_console.py`:

```python
from confluent_kafka import Consumer, TopicPartition

from kafka_utils import BOOTSTRAP, fresh_topic, kafka, produce

fresh_topic("orders-mon")
produce("orders-mon", 900)  # 300 records in each of the 3 partitions

consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "shipping",
                     "auto.offset.reset": "earliest", "enable.auto.commit": False})
consumer.subscribe(["orders-mon"])

# How many records to read from each partition: partition 0 is processed slowly
limits = {0: 100, 1: 300, 2: 300}
counts = {0: 0, 1: 0, 2: 0}
while counts != limits:
    msg = consumer.poll(2.0)
    if msg is None or msg.error():
        continue
    p = msg.partition()
    counts[p] += 1
    if counts[p] == limits[p]:
        consumer.pause([TopicPartition("orders-mon", p)])  # nothing more from this partition
consumer.commit(asynchronous=False)
print("consumed and committed:", counts)

print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping"))
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping", "--state"))
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping", "--members"))
consumer.close()
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping", "--state"))
```

```text
consumed and committed: {0: 100, 1: 300, 2: 300}
GROUP           TOPIC           PARTITION  CURRENT-OFFSET  LOG-END-OFFSET  LAG             CONSUMER-ID                                  HOST            CLIENT-ID
shipping        orders-mon      0          100             300             200             rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka
shipping        orders-mon      1          300             300             0               rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka
shipping        orders-mon      2          300             300             0               rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka
GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
shipping        localhost:9092  (1)       range                Stable               1
GROUP           CONSUMER-ID                                  HOST            CLIENT-ID       #PARTITIONS     
shipping        rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka         3
GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
shipping        localhost:9092  (1)       -                    Empty                0
```

## The kafka-consumer-groups tool

The first output is the `--describe` table of the group. Reading the columns:

- `CURRENT-OFFSET` is the group's committed offset (the bookmark), `LOG-END-OFFSET` is the end of the log, `LAG` is their difference.
- Partition 0: bookmark at 100, log end 300, lag 200. Partitions 1 and 2 have no lag.
- `CONSUMER-ID`, `HOST`, `CLIENT-ID` show which group member owns the partition.
- The total lag of the group is the sum across partitions (200), but look at **both the sum and the maximum**: a single lagging partition gets lost in an average. That is exactly where the delay of orders whose keys landed in that partition will build up.

## Group state and members

The options `--state` and `--members` answer "who is there and in what state":

- `STATE Stable` — the group works, partitions are assigned, `#MEMBERS 1` is one member; `ASSIGNMENT-STRATEGY range` is the way partitions are distributed ([module 03](../03-consumers-and-groups/basics.en.md)).
- In `--members` the member has `#PARTITIONS 3`: it got all three partitions.
- After the consumer is closed, the last output shows `Empty` and `#MEMBERS 0`: a group with no members, but offsets are kept (the lag is still visible in `--describe`).
- The states `PreparingRebalance` and `CompletingRebalance` mean a rebalance; frequent rebalances stop reading.
- The list of all groups is `kafka-consumer-groups.sh --list`.

## Lag in application code

The console tool suits a human. For automatic alerts lag is computed in code: the end of the log comes from `get_watermark_offsets`, the committed offset from `committed`.

`lag_code.py`:

```python
import time

from confluent_kafka import Consumer, TopicPartition

from kafka_utils import BOOTSTRAP, produce


def lag(group, topic):
    """Lag per partition: end offset minus committed offset, computed on the client."""
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": group, "enable.auto.commit": False})
    partitions = [TopicPartition(topic, p) for p in consumer.list_topics(topic).topics[topic].partitions]
    committed = {tp.partition: tp.offset for tp in consumer.committed(partitions)}
    result = {}
    for tp in partitions:
        low, high = consumer.get_watermark_offsets(tp)
        done = committed[tp.partition] if committed[tp.partition] >= 0 else low  # no commit yet: count from the start
        result[tp.partition] = high - done
    consumer.close()
    return result


per_partition = lag("shipping", "orders-mon")
print("lag by partition:", per_partition, "total:", sum(per_partition.values()), "max:", max(per_partition.values()))
print("new group:", lag("brand-new", "orders-mon"))

produce("orders-mon", 300)  # nobody in the "shipping" group is reading now
print("after 300 more: total", sum(lag("shipping", "orders-mon").values()))
time.sleep(3)
print("a bit later:    total", sum(lag("shipping", "orders-mon").values()))
```

```text
lag by partition: {0: 200, 1: 0, 2: 0} total: 200 max: 200
new group: {0: 300, 1: 300, 2: 300}
after 300 more: total 500
a bit later:    total 500
```

- The first line matches the console output: `{0: 200, 1: 0, 2: 0}`.
- The new group `brand-new` has nothing committed (`committed` returns a negative offset), and lag is counted from the start of the log: 300 per partition. Without this check a negative number would result.
- The helper opens a consumer only to ask for offsets; the group is not changed.

## Growing lag

The last lines of the experiment: 300 more records were appended to the topic, and the `shipping` group has no consumers. Lag grew from 200 to 500 and after three seconds did not change: nobody polls the broker. Alerts are built not on the value (it can be large and normal after a batch load) but on the **trend**: lag that grows or does not shrink for several minutes.

## What to do when lag grows

Growing lag is a symptom. The cause is found from the picture: which partitions lag, what the group looks like and what the stream looks like.

| Picture | Probable cause | What to do |
|---|---|---|
| One partition lags, the others are fine | uneven keys (a "hot" key) or one slow member | check key distribution and `--members`: who owns the partition |
| All partitions lag, there are enough members | processing a record is slower than the stream | speed up processing or add members (no more than the number of partitions, [module 03](../03-consumers-and-groups/basics.en.md)) |
| All lag, the state `PreparingRebalance` keeps repeating | frequent rebalances: members crash or take too long on a batch | find the cause of crashes, check `max.poll.interval.ms` |
| Lag grows, the state is `Empty` | there are no consumers (crashed or not started) | start the consumers |
| Lag jumped and now falls | a write burst (batch load) | nothing, if the trend goes down |

Adding group members does not help when there are fewer partitions: extra members stay idle. That is why the number of partitions is chosen with headroom ([module 04](../04-topics-and-retention/basics.en.md)).

## What to watch besides lag

Lag covers consumers only. The state of brokers and writes is checked by other metrics:

| Metric | What it means | How to look now |
|---|---|---|
| Group lag (sum and maximum) | consumers do not keep up | `kafka-consumer-groups.sh --describe` |
| Under-replicated partitions | the ISR shrank: a broker lags or is down ([module 07](../07-replication-and-availability/basics.en.md)) | `kafka-topics.sh --describe --under-replicated-partitions` (empty output is normal) |
| Group state | rebalances, no members | `--state` |
| Request latency, disk, connection count | the broker is overloaded | broker metrics (JMX), [advanced theory](advanced.en.md) |

Checking under-replicated partitions on a healthy broker:

```bash
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --describe --under-replicated-partitions
```

The command printed nothing: all partitions are in sync.

## When to use

| Method | Suitable | Not suitable, better use … |
|---|---|---|
| `kafka-consumer-groups.sh` | a one-off human check, debugging | permanent alerts → code or a metrics exporter |
| Lag in application code (`committed` + `get_watermark_offsets`) | your own checks and alerts, simple integration | hundreds of groups and dashboards → a ready exporter |
| Broker and client metrics via JMX | broker state, requests, disk | one consumer and a quick look → console |
| A ready monitoring system (Prometheus + exporter, Grafana, Burrow) | permanent monitoring, charts and alerts | a learning setup |

Comparison with [RabbitMQ](../../../rabbitmq/modules/09-monitoring/basics.en.md): there the health metric is queue length and the number of unacknowledged messages; in Kafka the log does not shrink when read, so the metric is the **difference between the group's position and the end of the log**.

## Try it yourself

<details>
<summary>1. What does <code>--describe</code> show for a group that has not committed anything yet?</summary>

Such a group has no committed offsets: the `CURRENT-OFFSET` and `LAG` columns show dashes, and lag has to be counted from the start of the log (in code, from `low`). In the experiment the new group `brand-new` has a lag of 300 per partition.

</details>

<details>
<summary>2. The consumer is closed but the lag did not disappear. Why?</summary>

Committed offsets live in the group, not in the consumer process. After closing, the group is `Empty`, offsets are kept, and the end of the log keeps growing: lag stays or increases.

</details>

<details>
<summary>3. A lag of 5000 records: is that bad?</summary>

The number alone says nothing. If it holds or decreases, the consumer copes (for example, after a batch load). An alert is needed when lag grows or does not shrink for several minutes.

</details>

## Common beginner mistakes

- ❌ Looking only at total lag → ✅ also at partitions and the maximum.
- ❌ Computing lag from the number of records in a topic → ✅ lag is the end of the log minus the group's committed offset.
- ❌ Not committing offsets (`enable.auto.commit=False` and a forgotten `commit`) → ✅ otherwise lag does not shrink although records are processed.
- ❌ Expecting lag to drop without `poll` → ✅ a consumer that does not call `poll` reads nothing.
- ❌ An alert on a value threshold → ✅ an alert on the trend.
- ❌ Ignoring the `PreparingRebalance` state → ✅ frequent rebalances stop reading.

## Summary

- Lag is the difference between the end of the log and the group's committed offset; it shows whether consumers keep up.
- Console: `kafka-consumer-groups.sh --describe`, `--state`, `--members`; code: `committed` and `get_watermark_offsets`.
- Look at both the sum and the maximum across partitions; for a group with no commits, lag is counted from the start of the log.
- Alerts are built on the lag trend, not on its value.
- The state of brokers is shown by other signals: under-replicated partitions, request and disk metrics.

**Next:** there is lag and consumers work — how do you make Kafka faster, and what does throughput depend on? The answer is in [module 10 · Performance](../10-performance/overview.en.md). Broker metrics via JMX and client statistics are in the [advanced theory](advanced.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — JMX, broker metrics, client statistics
- Earlier: [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md), [07 · Replication and availability](../07-replication-and-availability/basics.en.md)
- Next module: [10 · Performance](../10-performance/overview.en.md)
- Analog in RabbitMQ: [Monitoring](../../../rabbitmq/modules/09-monitoring/basics.en.md)

## Sources

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: Basic Kafka operations (consumer groups)](https://kafka.apache.org/43/operations/basic-kafka-operations/)
