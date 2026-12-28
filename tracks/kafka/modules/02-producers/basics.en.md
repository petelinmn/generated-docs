---
title: "Producers: basic level"
lang: en
track: kafka
kind: module
doc: basics
slug: 02-producers
part: 1
tags: [kafka, producer, partitioning, message-key, acks, delivery-report]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Producers: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Kafka basics](../01-kafka-basics/basics.en.md) (topic, partition, offset) · **Time:** ~2 h

## What this module is about

In [module 01](../01-kafka-basics/basics.en.md#writing) the orders service wrote orders into a topic with `produce` and `flush()`. Here the writing is examined in detail. Three questions determine how far the written data can be trusted:

1. **Which partition does a record land in?** Record order and load balance depend on it.
2. **When is a record considered accepted?** Who must confirm what before the producer may consider the work done.
3. **What happens when something goes wrong?** The broker is unavailable, the record is too large, the network drops.

After this module you will be able to choose a record key, configure `acks` confirmations, read a delivery report and handle the main write errors.

## The path of a record from code to disk

The `produce` call does not send the record over the network. A record goes through several steps:

```mermaid
sequenceDiagram
    participant App as Your code
    participant Buf as Client buffer
    participant BG as Background thread
    participant Br as Broker, partition leader
    App->>Buf: produce(topic, key, value)
    Note over App: the call returns at once
    BG->>Buf: takes records as a batch
    BG->>Br: sends the batch
    Br->>Br: writes to the partition log
    Br-->>BG: acknowledgement (per acks)
    BG-->>App: on_delivery(err, msg) inside flush() or poll()
```

- **The client buffer.** `produce` puts the record into an in-memory queue and immediately returns control. The application does not wait for the network.
- **The background thread.** It groups the records of one partition into **batches** to send them in one request, and sends them to the broker.
- **The partition leader.** Every partition has a **leader** broker: all writes to this partition go through it. In a cluster a partition also has copies on other brokers — **replicas**; their role is the subject of [module 07](../07-replication-and-availability/overview.en.md). In the examples there is one broker, and it is the leader of all partitions.
- **The delivery report.** When the broker has answered (or writing failed), the client calls the `on_delivery` function. It runs inside `flush()` or `poll()`, not by itself.

## Preparation

You need the broker from [module 01](../01-kafka-basics/basics.en.md#preparation) and the `confluent-kafka` package. The examples use a shared file with two helpers. Save it as `kafka_utils.py` next to the other programs:

```python
import time

from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"


def fresh_topic(name, partitions=3):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, num_partitions=partitions, replication_factor=1)])[name].result()
            return
        except KafkaException:
            time.sleep(0.5)  # the old topic is still being removed


def send(producer, topic, items, **kwargs):
    """Publish records, wait for delivery, return (error, key, partition, offset) per record.

    An item is a value or a (key, value) pair. Reports arrive in delivery order,
    which can differ from the sending order when records go to different partitions.
    """
    reports = []

    def on_delivery(err, msg):
        reports.append((err, msg.key(), msg.partition(), msg.offset()))

    for item in items:
        key, value = item if isinstance(item, tuple) else (None, item)
        producer.produce(topic, key=key, value=value, on_delivery=on_delivery, **kwargs)
    producer.flush()
    return reports
```

- `fresh_topic` creates an empty topic every time, so the experiments can be repeated.
- `send` publishes records, waits for delivery and returns a tuple of error, key, partition and offset for each record. Reports arrive in **delivery** order, which may differ from sending order, so the record's key is returned too: it shows which report belongs to which record.

## How the partition is chosen

The producer chooses the partition of each record itself, by one of three rules:

| Condition | Partition |
|---|---|
| `partition=` is given in `produce` | the given one |
| the record has a key | determined by the hash of the key: one key — always one partition |
| there is no key | chosen by the client, with no evenness or predictability |

Choosing a partition means choosing guarantees. Record order is preserved inside a partition and not between partitions. If events of one order or one customer must be processed in order, they must have the same key.

### An explicit partition

The partition number can be given directly. This is needed rarely: a key is usually enough, and the number of partitions may change later.

`explicit.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("ex")
producer = Producer({"bootstrap.servers": BOOTSTRAP})

reports = send(producer, "ex", [(b"same-key", b"v")] * 3, partition=2)
print("explicit partition=2:", [partition for _, _, partition, _ in reports])
```

```text
explicit partition=2: [2, 2, 2]
```

All three records went to partition 2, although they have one key. An explicit number is stronger than a key.

### Records with a key

`keys.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("keys")
producer = Producer({"bootstrap.servers": BOOTSTRAP})

customers = ["alice", "boris", "erin", "olga", "max", "grace"]
for round_no in range(2):
    items = [(name.encode(), f"order-{round_no}".encode()) for name in customers]
    reports = send(producer, "keys", items)
    print(f"round {round_no}:", {key.decode(): partition for _, key, partition, _ in sorted(reports, key=lambda r: customers.index(r[1].decode()))})
```

```text
round 0: {'alice': 2, 'boris': 1, 'erin': 0, 'olga': 2, 'max': 2, 'grace': 0}
round 1: {'alice': 2, 'boris': 1, 'erin': 0, 'olga': 2, 'max': 2, 'grace': 0}
```

The program sends one order from each of six customers, twice. In both rounds each customer has **the same** partition: `alice` is always in the 2nd, `boris` in the 1st. The client computes a hash of the key (CRC32 by default in librdkafka) and takes the remainder of division by the number of partitions. So the order of one customer's orders is preserved, and different customers are spread over the partitions more or less evenly. But different keys can share a partition: `alice`, `olga` and `max` ended up together in partition 2.

This binding holds while **the topic's number of partitions does not change**. If a partition is added, the remainder becomes different, and new records of one key go to another partition. That is why the number of partitions is chosen in advance with a margin ([module 04](../04-topics-and-retention/overview.en.md)).

### Records without a key

If there is no key, the client chooses the partition. The program below shows how records without a key are laid out: first 300 records in one stream, then 30 records, each with its own `flush()`.

`keyless.py`:

```python
from collections import Counter

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("keyless")
producer = Producer({"bootstrap.servers": BOOTSTRAP})

# 300 records in one go
reports = send(producer, "keyless", [b"v"] * 300)
print("300 records in one go:", dict(Counter(partition for _, _, partition, _ in reports)))

# 30 records, each flushed on its own
counts = Counter()
for _ in range(30):
    counts.update(partition for _, _, partition, _ in send(producer, "keyless", [b"v"]))
print("30 records one by one:", dict(counts))
```

```text
300 records in one go: {0: 298, 2: 2}
30 records one by one: {2: 11, 1: 5, 0: 14}
```

Records without a key spread over partitions **unevenly and unpredictably**, and the picture is different on every run. In the first line 298 of 300 records went to partition 0, because for a short time the client "sticks" to one partition and collects a large batch for it (the `sticky.partitioning.linger.ms` setting). In large streams the load evens out anyway, but neither the order nor a particular partition can be relied on. If you need order, set a key.

## The delivery callback

The result of each record arrives in the function `on_delivery(err, msg)`:

- on success `err` is `None`, and `msg` holds the topic, partition, offset, key and value;
- on failure `err` describes the reason, and the record is **not written**.

The function is passed to `produce(..., on_delivery=...)` or set once for the whole producer. It is called only inside `flush()` or `poll()`. If neither is called, no reports arrive and the buffer fills up. In short programs `flush()` at the end is enough; in long-running services `poll(0)` is called in a loop.

A typical mistake is not checking `err`: the application believes the records were sent although some of them are lost. A minimal handler prints or counts errors (`send` from "Preparation" returns `err` as the first element of the report for exactly this purpose).

## Broker acknowledgements: `acks`

A broker can acknowledge a write at different stages. The `acks` parameter decides how many acknowledgements the producer waits for before it considers a record delivered:

| Value | What the producer waits for | What it gives |
|---|---|---|
| `0` | nothing: the record was sent over the network, and that is enough | maximum speed, but no guarantees and no offsets in the report |
| `1` | until the partition leader has written it | the record can be lost if the leader fails before the copies get it |
| `all` | until the leader and **all in-sync replicas** have written the record | maximum reliability |

"In-sync replicas" are the copies of a partition that do not lag behind the leader (ISR). Details are in [module 07](../07-replication-and-availability/overview.en.md). For now what matters: the more acknowledgements, the more reliable the write and the longer the wait. The default value depends on the client and its version, so it is better to set `acks` explicitly.

Let us compare the three modes on 20,000 records of 100 bytes.

`acks.py`:

```python
import time

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("acks")
for acks in ["0", "1", "all"]:
    producer = Producer({"bootstrap.servers": BOOTSTRAP, "acks": acks})
    started = time.perf_counter()
    reports = send(producer, "acks", [b"x" * 100] * 20000)
    elapsed = time.perf_counter() - started
    errors = sum(1 for err, *_ in reports if err is not None)
    with_offset = sum(1 for _, _, _, offset in reports if offset is not None and offset >= 0)
    print(f"acks={acks}: 20000 records in {elapsed:.2f} s, errors={errors}, offset known for {with_offset}")
```

```text
acks=0: 20000 records in 0.24 s, errors=0, offset known for 16948
acks=1: 20000 records in 0.17 s, errors=0, offset known for 20000
acks=all: 20000 records in 0.12 s, errors=0, offset known for 20000
```

- **The speed is practically the same.** There is one broker and no other replicas to wait for, so `all` costs nothing. In a cluster `all` is, as a rule, slower. The times in the lines are measurement noise, not a property of the modes.
- **With `acks=0` the offset is not known for every record.** The broker answers nothing, and the client does not know where the record landed (for such records `msg.offset()` is `None`). In this run the offset was learned for 16,948 of 20,000 records; in other runs the numbers were different.
- **With `acks=0` errors are invisible.** If a record did not arrive, the report says nothing about it. Besides, `flush()` returns when the records are sent, not when they are stored: right after it the topic sometimes held fewer records than were sent (19,794 of 20,000 in one of the runs).

Conclusion: for data that must not be lost you need `acks=all`. `acks=0` is suitable only for telemetry where losing part of the records is acceptable.

## Errors

Write errors are of two kinds. Some are visible at once at the `produce` call, others later, in the delivery report.

`errors.py`:

```python
from confluent_kafka import KafkaException, Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("errors")

# 1. A record larger than the limit is rejected at once, in produce()
producer = Producer({"bootstrap.servers": BOOTSTRAP})
try:
    producer.produce("errors", value=b"x" * 2_000_000)
except KafkaException as e:
    print("2 MB record:", e.args[0])

# 2. An unreachable broker: the record is not lost silently, it times out
lost = Producer({"bootstrap.servers": "localhost:1", "message.timeout.ms": 3000})
reports = send(lost, "errors", [b"v"])
print("unreachable broker:", [(err.name(), err.str()) for err, *_ in reports])
```

```text
2 MB record: KafkaError{code=MSG_SIZE_TOO_LARGE,val=10,str="Unable to produce message: Broker: Message size too large"}
unreachable broker: [('_MSG_TIMED_OUT', 'Local: Message timed out')]
```

1. **A record larger than the limit is rejected at once**, at the `produce` call, with a `KafkaException`. By default the limit is about 1 MB; 2 MB does not fit. The way out is to split the data or keep large files outside Kafka and put a reference into the record.
2. **An unavailable broker does not lead to a silent loss.** The client tries to send the record until `message.timeout.ms` expires (here 3 seconds instead of the default), and then calls `on_delivery` with the error `_MSG_TIMED_OUT`. That is why checking `err` is mandatory: it is the only way the application learns the record was not written.

Some temporary failures (a leader change, a dropped connection) the client removes itself by retrying the send. How exactly, and how to avoid duplicates while doing so, is the subject of the [advanced level](advanced.en.md) (idempotence).

## What to use when

**Choosing a key:**

| Task | Key |
|---|---|
| events of one object (an order, a customer, an account) must go in order | the object's identifier |
| order does not matter, even load is needed | no key |
| all records must be "folded" into one partition (little data, a global order is needed) | the same key for all — but then only one consumer per group can read the topic, no scaling |
| the load is skewed: one key gives dozens of times more records than the others | a composite key (for example, customer plus order number) or another attribute |

**Choosing `acks`:**

| Data | `acks` |
|---|---|
| orders, payments, any business events | `all` |
| logs and metrics where losing a small share is acceptable | `1`, sometimes `0` |

**Should you wait for a report on every record?** Calling `flush()` after every record turns the asynchronous client into a synchronous one and slows writing down a lot. A measurement (1000 records of 100 bytes):

```text
1000 records, one flush at the end: 0.11 s
1000 records, flush after each:     2.70 s
ratio: 25x
```

In a repeated run the difference was 11-fold. Practice: queue the records and call `flush()` once at the end (in a long-running service, `poll(0)` in a loop). Waiting for every record is justified only when the next step cannot be taken without the confirmation (for example, before answering an HTTP client "order accepted").

**Comparison with alternatives:**

| Criterion | Writing to Kafka | Publishing to [RabbitMQ](../../../rabbitmq/overview.en.md) | `INSERT` into a DB table | HTTP request to a service |
|---|---|---|---|---|
| Who chooses the destination | the producer by key (partition) | the exchange by routing rules | the table is named in the query | the receiver's URL |
| Confirmation | `acks` + delivery report | publisher confirms | end of the transaction | the service's response |
| Order | inside a partition | inside a queue | by `ORDER BY` on reading | — |
| If the receiver is unavailable | the record is kept, readers catch up later | the message waits in the queue | the record waits in the table | the request fails |

## Try it yourself

<details>
<summary>1. In keys.py change the topic's number of partitions from 3 to 6. Will the keys stay in the same partitions?</summary>

No. The partition is computed as the remainder of the hash divided by the number of partitions, so with another number of partitions some keys get different numbers. In a check run with six partitions `alice`, `olga` and `max` moved from partition 2 to partition 5, `grace` from 0 to 3, while `boris` and `erin` stayed where they were. The rule follows: choose the number of partitions in advance with a margin, and do not change it later on a running topic if order by key matters.

</details>

<details>
<summary>2. Remove `flush()` from send and run explicit.py. What happens?</summary>

The program finishes without a single report, and the topic holds no records (in the check run the `high` of partition 2 stayed 0): `produce` only put the records into the client buffer, and they were lost on exit. `flush()` is exactly what waits for the send and runs `on_delivery`.

</details>

<details>
<summary>3. What happens if in errors.py you set `message.timeout.ms` to 30000?</summary>

The program waits about 30 seconds (31 in the check run) before it gets `_MSG_TIMED_OUT`. All this time the client tries to connect. The larger the timeout, the longer the application does not know about the problem, but the better the chance to survive a short network failure.

</details>

<details>
<summary>4. How to make sure a record written with acks=all really lies in the topic?</summary>

Read the topic with any consumer (for example `kafka-console-consumer.sh`) or compare `high` of the partitions before and after the write, as in [module 01](../01-kafka-basics/basics.en.md#where-each-groups-bookmark-is).

</details>

## Common beginner mistakes

- ❌ Not calling `flush()` before the program exits → ✅ the records stay in the client buffer and never reach the broker.
- ❌ Not checking `err` in the delivery report → ✅ losses remain unnoticed.
- ❌ Expecting even distribution without a key → ✅ evenness exists only in large streams, there is no order; if you need order, set a key.
- ❌ Using `acks=0` for important data → ✅ `acks=all`.
- ❌ Calling `flush()` after every record "for reliability" → ✅ `acks=all` and one `flush()` per batch.
- ❌ Publishing records larger than the limit (about 1 MB) → ✅ split the data or keep large objects outside Kafka.
- ❌ Changing the number of partitions when order by key matters → ✅ choose the number of partitions in advance with a margin.

## Summary

- A write goes through the client buffer: `produce` queues it, a background thread sends batches, `flush()` waits for the result.
- The partition is determined by a number, a key or the client. One key — one partition, while their number does not change.
- Records without a key spread unevenly and unpredictably.
- `acks` sets what must be acknowledged: `0` — nothing, `1` — the leader, `all` — all in-sync replicas. Important data needs `all`.
- The result of each record arrives in `on_delivery`; `err` must always be checked.
- Errors are visible at once (a record too large) or later, when `message.timeout.ms` expires.

**Next:** so far there was a single reader. [Module 03 · Consumers and groups](../03-consumers-and-groups/overview.en.md) covers how several instances of a service share partitions between them, how progress is committed and what happens on restart. And how to make a write reliable under retries and without duplicates is in the [advanced theory](advanced.en.md) of this module.

## Related materials

- Next: [advanced theory](advanced.en.md) — idempotence, batches, compression
- Earlier: [01 · Kafka basics](../01-kafka-basics/basics.en.md)
- Next module: [03 · Consumers and groups](../03-consumers-and-groups/overview.en.md)
- Acknowledgements in another broker: [RabbitMQ: reliability](../../../rabbitmq/modules/05-reliability/overview.en.md)

## Sources

- [Apache Kafka: Producer configs — acks](https://kafka.apache.org/documentation/#producerconfigs_acks)
- [Apache Kafka: Design — The Producer](https://kafka.apache.org/documentation/#design_producer)
- [librdkafka: CONFIGURATION.md — partitioner, sticky.partitioning.linger.ms, message.timeout.ms](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
- [confluent-kafka-python: Producer](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#confluent_kafka.Producer)
