---
title: "Topics, retention and compaction: basic level"
lang: en
track: kafka
kind: module
doc: basics
slug: 04-topics-and-retention
part: 1
tags: [kafka, topic, retention, log-compaction, segment, tombstone, partition]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Topics, retention and compaction: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Kafka basics](../01-kafka-basics/basics.en.md), [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md) · **Time:** ~2 h

## What this module is about

[Module 01](../01-kafka-basics/basics.en.md#a-log-instead-of-a-queue) said that Kafka does not delete records on reading and keeps them "until the retention period expires". Here we see what that means in practice. An online shop accumulates orders every day, and keeping them on disk forever is hardly needed, yet deleting them at once is not an option either: a new service will need the history. Decisions to make:

1. **How long to keep records** and what exactly is deleted when the period ends.
2. **How to keep only the current state**: a customer's latest address instead of all the past ones. Compaction exists for this.
3. **How many partitions to give a topic**, when changing it later is hard.

After this module you will be able to configure a topic's retention, choose between deletion and compaction, find a record by time and choose the number of partitions deliberately.

## What a cleanup policy is

The log of a partition grows and sooner or later takes all the disk space, so a topic has a **cleanup policy** (`cleanup.policy`). It has two values:

| Policy | What it does | What it is for |
|---|---|---|
| `delete` (default) | deletes records older than the retention period (`retention.ms`) or beyond a size limit (`retention.bytes`) | event streams: orders, clicks, logs |
| `compact` | keeps only the last record for each key | state tables: a customer profile, warehouse stock |

Both can be enabled at once (`compact,delete`). But not single records are deleted, whole **segments** are: the log of a partition consists of segment files ([module 01](../01-kafka-basics/basics.en.md#how-it-lies-on-disk)), and cleanup works with segments.

```mermaid
flowchart LR
    subgraph S[Partition]
        A[Segment 1<br/>closed, old] --> B[Segment 2<br/>closed] --> C[Active segment<br/>being written to]
    end
    D[delete: a segment is removed whole<br/>when its period expired] -.-> A
    K[compact: closed segments keep<br/>the last record of each key] -.-> B
```

A segment is **closed** when it reaches the size `segment.bytes` or the age `segment.ms`, and after that new records go to the next one. A closed segment is no longer modified — cleanup works only with it.

## Preparation

The experiments need a broker that checks retention often. The default broker does it every 5 minutes (`log.retention.check.interval.ms=300000`), and you would have to wait for minutes. Start a **separate** broker on port 9094, leaving the broker from the previous modules alone:

```bash
docker run -d --name kafka-fast -p 9094:9094 \
  -e KAFKA_NODE_ID=1 -e KAFKA_PROCESS_ROLES=broker,controller \
  -e KAFKA_LISTENERS=PLAINTEXT://:9094,CONTROLLER://:9093 \
  -e KAFKA_ADVERTISED_LISTENERS=PLAINTEXT://localhost:9094 \
  -e KAFKA_LISTENER_SECURITY_PROTOCOL_MAP=CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT \
  -e KAFKA_CONTROLLER_LISTENER_NAMES=CONTROLLER -e KAFKA_CONTROLLER_QUORUM_VOTERS=1@localhost:9093 \
  -e KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR=1 -e KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR=1 \
  -e KAFKA_TRANSACTION_STATE_LOG_MIN_ISR=1 -e KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS=0 \
  -e KAFKA_LOG_RETENTION_CHECK_INTERVAL_MS=2000 -e KAFKA_LOG_CLEANER_BACKOFF_MS=1000 \
  apache/kafka:4.3.1
```

The last two variables speed up the retention check (to 2 seconds) and the work of compaction (to 1 second; the default is 15 seconds). These are **broker** settings and cannot be changed on the fly, which is why a separate container is needed. On a production broker such values should not be set: frequent checks create extra load.

For this module replace the `kafka_utils.py` file with the version below. It has another broker address, and `fresh_topic` can create a topic with settings:

```python
import time

from confluent_kafka import Consumer, KafkaException, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9094"  # the broker with frequent retention checks


def fresh_topic(name, partitions=1, config=None):
    """Delete the topic if it exists and create it again, empty, with the given settings."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            new_topic = NewTopic(name, num_partitions=partitions, replication_factor=1, config=config or {})
            admin.create_topics([new_topic])[name].result()
            break
        except KafkaException as e:
            if "TOPIC_ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)  # the old topic is still being removed
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)  # wait until the new topic is visible


def watermarks(topic, partition=0):
    """Return (low, high): the first available offset and the offset of the next record."""
    probe = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "probe"})
    try:
        return probe.get_watermark_offsets(TopicPartition(topic, partition), timeout=10)
    finally:
        probe.close()


def read_all(topic, partition=0):
    """Read the partition from its first available offset to the end: [(offset, key, value)]."""
    reader = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "reader", "enable.auto.commit": False})
    low, high = reader.get_watermark_offsets(TopicPartition(topic, partition), timeout=10)
    records = []
    if high > low:
        reader.assign([TopicPartition(topic, partition, low)])
        while True:
            msg = reader.poll(2.0)
            if msg is None:
                break
            if not msg.error():
                key = msg.key().decode() if msg.key() else None
                value = msg.value().decode() if msg.value() is not None else None
                records.append((msg.offset(), key, value))
                if msg.offset() >= high - 1:
                    break
    reader.close()
    return records
```

- `watermarks` returns the pair `(low, high)`: the earliest available offset and the offset the next record will get ([module 01](../01-kafka-basics/basics.en.md#where-each-groups-bookmark-is)).
- `read_all` reads the partition from `low` to the end without groups and commits: it is just a "snapshot" of the content.

When finished, remove the broker: `docker rm -f kafka-fast`.

## Retention

The `delete` policy removes records by age: `retention.ms`. By default the image has `log.retention.hours=168`, that is 7 days. To see deletion in seconds, let us create a topic where records live 4 seconds.

`retention.py`:

```python
import time

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, watermarks

# Keep records for 4 s
fresh_topic("ret", config={"retention.ms": "4000"})
producer = Producer({"bootstrap.servers": BOOTSTRAP})

for i in range(5):
    producer.produce("ret", value=f"old{i}".encode())
producer.flush()
print("t=0s   (low, high) =", watermarks("ret"))

time.sleep(8)
print("t=8s   (low, high) =", watermarks("ret"))

producer.produce("ret", value=b"new0")
producer.produce("ret", value=b"new1")
producer.flush()
print("two new records written:", watermarks("ret"))

time.sleep(8)
print("8 s later:", watermarks("ret"))
```

```text
t=0s   (low, high) = (0, 5)
t=8s   (low, high) = (5, 5)
two new records written: (5, 7)
8 s later: (7, 7)
```

Line by line:

- At the start the partition holds five records: `low=0`, `high=5`.
- After 8 seconds `low` reached 5, that is **all five records are deleted**, while `high` stayed 5. The log is empty.
- New records continued the numbering from 5 (`(5, 7)`): offsets are **not reused** and do not roll back. The old offset 0 will never appear in this partition again.
- After another 8 seconds those were deleted too: `(7, 7)`.

Two conclusions follow from the experiment:

- **Deletion goes by segments.** A segment is deleted whole when the newest record in it has reached the age `retention.ms`. So in a production topic, where a segment is closed only on reaching a gigabyte size, old records can live noticeably longer than the period: while a segment has fresh records, it stays.
- **Do not count on the last records of a topic outliving the period.** The active segment is deleted too: if all its records are older than the period, the broker closes the segment itself and deletes it. In the experiment the whole topic became empty, including the last record.

The retention check is performed periodically (every 5 minutes by default), so deletion does not happen "exactly on a timer".

## Deleting records by hand

Sometimes the start of the log must be removed at once, without waiting for the period: for example, someone else's data was written by mistake. For this there is the "delete records up to an offset" operation.

`delete_records.py`:

```python
from confluent_kafka import Producer, TopicPartition
from confluent_kafka.admin import AdminClient

from kafka_utils import BOOTSTRAP, fresh_topic, watermarks

fresh_topic("dr")
producer = Producer({"bootstrap.servers": BOOTSTRAP})
for i in range(10):
    producer.produce("dr", value=f"m{i}".encode())
producer.flush()
print("before:", watermarks("dr"))

admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
result = admin.delete_records([TopicPartition("dr", 0, 6)])  # delete everything below offset 6
for tp, future in result.items():
    print("new low watermark:", future.result().low_watermark)
print("after: ", watermarks("dr"))
```

```text
before: (0, 10)
new low watermark: 6
after:  (6, 10)
```

The records with offsets 0–5 became unavailable: the log's lower boundary `low` moved to 6, while `high` stayed 10. The operation does not delete "one record from the middle": Kafka can only cut off the beginning of the log. The same operation is done by the `kafka-delete-records.sh` tool.

## Topic settings

A topic has dozens of settings. A value is taken from the first source in order: the topic's own setting, then the broker's setting, then the default. They can be set when the topic is created (as we did above) or changed later.

`settings.py`:

```python
from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient, ConfigResource, ConfigSource, NewTopic

from kafka_utils import BOOTSTRAP, fresh_topic

fresh_topic("cfg", config={"retention.ms": "86400000"})
admin = AdminClient({"bootstrap.servers": BOOTSTRAP})

resource = ConfigResource(ConfigResource.Type.TOPIC, "cfg")
entries = admin.describe_configs([resource])[resource].result()
for name in ["retention.ms", "cleanup.policy", "segment.bytes"]:
    entry = entries[name]
    print(f"{name} = {entry.value}  (source: {ConfigSource(entry.source).name})")

try:
    admin.create_topics([NewTopic("too-small", config={"segment.bytes": "100000"})])["too-small"].result()
except KafkaException as e:
    print("error:", e.args[0].str())
```

```text
retention.ms = 86400000  (source: DYNAMIC_TOPIC_CONFIG)
cleanup.policy = delete  (source: DEFAULT_CONFIG)
segment.bytes = 1073741824  (source: DEFAULT_CONFIG)
error: Invalid value 100000 for configuration segment.bytes: Value must be at least 1048576
```

- `retention.ms` is set for this topic (`DYNAMIC_TOPIC_CONFIG`): 86,400,000 ms is one day.
- `cleanup.policy` and `segment.bytes` come from the defaults (`DEFAULT_CONFIG`): the `delete` policy and a 1 GiB segment.
- The same settings are shown by the command line: `kafka-configs.sh --describe --topic cfg`.

### A segment size limit

A segment cannot be made smaller than 1 MiB: the broker rejects `segment.bytes=100000`. That is why in the experiments the segment size was limited by time (`segment.ms`) and not by size.

## Compaction

Now another task: storing customer profiles. A customer's address changes, and the **latest** version is needed, not the whole history. The `compact` policy keeps only the last record for each key, so such a topic works as a "key → current value" table.

`compact.py`:

```python
import time

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, read_all, watermarks

fresh_topic("profiles", config={
    "cleanup.policy": "compact",
    "segment.ms": "1000",                  # close segments quickly: only closed segments are compacted
    "min.cleanable.dirty.ratio": "0.01",   # start compaction at once
    "delete.retention.ms": "2000",         # how long a tombstone stays visible
})
producer = Producer({"bootstrap.servers": BOOTSTRAP})

# Each round rewrites the address of every customer
for round_no in range(1, 4):
    for customer in ["alice", "boris"]:
        producer.produce("profiles", key=customer.encode(), value=f"address v{round_no}".encode())
    producer.flush()
    time.sleep(1.5)

# One more record in a new segment, so that all earlier segments are closed
producer.produce("profiles", key=b"erin", value=b"address v1")
producer.flush()
print("written:", watermarks("profiles"))
time.sleep(12)
print("after compaction:", read_all("profiles"))

# A tombstone (a record with a key and no value) deletes the key
producer.produce("profiles", key=b"boris", value=None)
producer.flush()
time.sleep(1.5)
producer.produce("profiles", key=b"erin", value=b"address v2")
producer.flush()
time.sleep(12)
print("after tombstone:", read_all("profiles"))
```

```text
written: (0, 7)
after compaction: [(4, 'alice', 'address v3'), (5, 'boris', 'address v3'), (6, 'erin', 'address v1')]
after tombstone: [(4, 'alice', 'address v3'), (6, 'erin', 'address v1'), (7, 'boris', None), (8, 'erin', 'address v2')]
```

Line by line:

- Seven records were written in total: three address versions each for `alice` and `boris` and one for `erin`. After compaction the last versions (`address v3`) remained with their **original offsets** 4 and 5. Offsets 0–3 disappeared, but the other records were not renumbered.
- Compaction handles only closed segments, which is why in the experiment a segment is closed every second, and one more `erin` record is written before the check: it goes to a new segment and "closes" the previous ones.
- A **tombstone** is a record with a key and an empty value (`None`). It is the way to delete a key from a compact topic: the record `boris → None` at offset 7 means `boris` is deleted, and after compaction the earlier values of `boris` vanished (offset 5 is gone).
- The `erin` record at offset 6 remained although `erin` has a newer version `v2` (offset 8): it lies in the active segment, and that one is not compacted. So the log of a compact topic **can always contain stale values** — only the last value of each key is guaranteed to be kept.
- The tombstone itself is removed later too: `delete.retention.ms` after the segment is compacted. In the experiment it is still in the log.

A reader of a compact topic has to take this into account: reading the topic from the beginning, it may meet several values of one key and must take the last one as current, and an empty value as a deletion.

## Searching by time

Every record has a timestamp. It lets you find the offset to read "the last hour" or "since yesterday" from.

`time_search.py`:

```python
import time

from confluent_kafka import Consumer, Producer, TopicPartition

from kafka_utils import BOOTSTRAP, fresh_topic

fresh_topic("tsq")
producer = Producer({"bootstrap.servers": BOOTSTRAP})
producer.produce("tsq", value=b"a")
producer.flush()
time.sleep(2)
middle = int(time.time() * 1000)  # a moment between the two records
time.sleep(2)
producer.produce("tsq", value=b"b")
producer.flush()

consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "ts-search"})
result = consumer.offsets_for_times([TopicPartition("tsq", 0, middle)], timeout=10)
print("first offset with timestamp >= middle:", result[0].offset)
consumer.close()
```

```text
first offset with timestamp >= middle: 1
```

The record `a` was written before `middle`, the record `b` after it. `offsets_for_times` returned the first offset whose timestamp is not earlier than `middle`: it is 1, that is, the record `b`. After that the topic can be read from this offset through `assign` and `seek` ([module 03](../03-consumers-and-groups/basics.en.md#reading-from-a-given-position)). Time is passed in milliseconds.

## How many partitions to give a topic

The number of partitions is set when the topic is created, and changing it later is inconvenient. What you need to know:

- **A group's parallelism is limited by the number of partitions** ([module 03](../03-consumers-and-groups/basics.en.md#more-consumers-than-partitions)). If the warehouse service must run in ten instances, you need at least ten partitions.
- **Partitions can be added but not removed.** Adding changes the "key → partition" mapping ([module 02](../02-producers/basics.en.md#records-with-a-key)): new records of a key may go to another partition, and order by key between old and new records breaks.
- **Every partition is files on disk and work for the broker.** Thousands of extra partitions increase the load, so "take a hundred times more just in case" is bad too.

Practice: estimate the readers' parallelism you need for the next few years, take a number with a margin of 2–3 times and record it in the topic's documentation.

## When to use

**The `delete` policy is for events:** orders, clicks, logs, metrics. The retention period is chosen by the task: how much history is needed for a new or crashed reader to catch up with the stream.

| Task | Retention period |
|---|---|
| readers catch up within hours | days (the default of 7 days fits most often) |
| a recomputation or recovery from the log is possible | weeks and more, mind the disk |
| a buffer topic, data is needed for minutes | minutes or hours |

**The `compact` policy is for state:** profiles, settings, stock, reference data. A new service reads the topic from the beginning and gets the current state, not the whole history of changes. If both the history and the current state matter, two topics are created.

**Comparison of storage approaches:**

| Criterion | A topic with `delete` | A topic with `compact` | A DB table | A [RabbitMQ](../../../rabbitmq/overview.en.md) queue |
|---|---|---|---|---|
| What is stored | events within the period | the last value of each key | the current state | messages until acknowledged |
| Change history | yes, within the period | no | only if kept separately | no |
| A new reader gets | events within the period | the whole current state | a query to the table | only new ones (or what is in the queue) |
| Deleting a record | by period, by segments | a tombstone | `DELETE` | acknowledgement |
| Queries by an arbitrary field | no | no (by key only) | yes | no |

## Try it yourself

<details>
<summary>1. In retention.py set `retention.ms` to 60000 and read the topic after 10 seconds. What remains?</summary>

All records are in place: none is older than a minute yet, and `low` stays 0. The period is counted from the timestamp of the newest record in a segment, so nothing is deleted until it reaches that age.

</details>

<details>
<summary>2. In delete_records.py delete records up to offset 20 with 10 records in the topic. What happens?</summary>

The error comes in `future.result()`: `KafkaError{code=OFFSET_OUT_OF_RANGE,...,str="Broker: Offset out of range"}`. The log cannot be cut beyond `high`.

</details>

<details>
<summary>3. How to give the topic `profiles` both policies at once: compaction and deleting the old?</summary>

Set `cleanup.policy` to `compact,delete`. Then the last record of each key is kept, while records older than `retention.ms` are still deleted, including the last version of a key that has not been touched for a long time.

</details>

<details>
<summary>4. How to read from a topic only the records of the last hour?</summary>

Find the offset with `offsets_for_times` for the moment "now minus an hour" (in milliseconds), then assign the partition with this offset through `assign` and read as in `time_search.py`. If there are several partitions, the offset is looked up for each.

</details>

## Common beginner mistakes

- ❌ Thinking a topic keeps data forever → ✅ `retention.ms` applies (7 days by default).
- ❌ Expecting the last record to outlive the retention period → ✅ segments are deleted whole, and the active one too when all its records are older than the period.
- ❌ Expecting offsets to be reused → ✅ numbering only grows, even when the log is empty.
- ❌ Expecting deletion "exactly on time" → ✅ the check is periodic (every 5 minutes by default), by segments.
- ❌ Expecting a compact topic to hold one record per key → ✅ stale values may remain until compaction cleans them.
- ❌ Deleting a key from a compact topic with a record that has no key or an ordinary value → ✅ a tombstone is needed: a record with this key and an empty value.
- ❌ Adding partitions to a topic where order by key matters → ✅ choose the number of partitions with a margin when creating.

## Summary

- A topic's cleanup policy: `delete` (by period or size) or `compact` (the last record per key).
- Cleanup works with whole segments. Compaction handles only closed segments, while by period the active one is deleted too when all its records have aged.
- Offsets are not reused: `low` grows on deletion, `high` on writing.
- A tombstone — a record with a key and an empty value — deletes a key from a compact topic.
- An offset can be found by time with `offsets_for_times`.
- The number of partitions limits readers' parallelism and affects order by key, so it is chosen in advance.

**Next:** we have seen how records are stored and deleted. But during processing records can still be lost or processed twice. [Module 05 · Delivery semantics](../05-delivery-semantics/overview.en.md) shows which guarantees Kafka gives and how to get "exactly once". How to add partitions and what compaction looks like at the settings level is covered in the [advanced theory](advanced.en.md) of this module.

## Related materials

- Next: [advanced theory](advanced.en.md) — compaction, adding partitions
- Earlier: [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md)
- Next module: [05 · Delivery semantics](../05-delivery-semantics/overview.en.md)
- Analog in another track: [RabbitMQ: TTL and length limits](../../../rabbitmq/modules/03-queues-and-delivery/advanced.en.md)

## Sources

- [Apache Kafka: Topic configs](https://kafka.apache.org/documentation/#topicconfigs)
- [Apache Kafka: Log compaction](https://kafka.apache.org/documentation/#compaction)
- [Apache Kafka: Basic Kafka operations](https://kafka.apache.org/documentation/#basic_ops)
- [confluent-kafka-python: AdminClient](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#adminclient)
