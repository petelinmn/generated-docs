---
title: "Stream processing: basic theory"
lang: en
track: kafka
kind: module
doc: basics
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1 (Kafka Streams 4.3.1); Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Stream processing: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md), [04 · Topics and retention](../04-topics-and-retention/basics.en.md), [05 · Delivery semantics](../05-delivery-semantics/basics.en.md) · **Time:** ~2 h

## What this module is about

Orders sit in the topic `orders`. The shop needs not only the records themselves but derived data: a list of big orders for review, the number of orders per customer, the sales total for an hour. You can export everything to a database and compute with queries, or you can compute **on the fly** while records arrive: that is **stream processing** — reading topics, transforming records and writing the result to other topics.

The module answers:

1. **How does stateless processing differ from stateful**, and why is the latter harder?
2. **What are a stream and a table**, and how are they connected through a topic?
3. **Where to keep state** so that it survives a restart, and how does Kafka Streams do it?

In [module 03](../03-consumers-and-groups/basics.en.md) a consumer reads a topic and commits its position, in [module 04](../04-topics-and-retention/basics.en.md) a compacted topic keeps the last value of each key. These two mechanisms are the basis of stream processing. After this module you can write a simple processor, explain why a counter is lost on restart and how to restore it, and understand what the Kafka Streams library does.

## A stream and a table

A **stream** is a sequence of events: each record is a new event ("order of ann for 40"). A **table** is the state right now: one value per key ("ann has 2 orders"). The two ideas are connected: a table is the result of folding a stream (each event updates the value of its key), and the table's changes written to a topic form a stream again.

An analogy: a bank account. The list of operations is a stream, the balance is a table. The balance can be obtained by adding up all operations, and every change of the balance can be written to a journal.

```mermaid
flowchart LR
    S[Stream orders<br/>ann, bob, ann] -->|stateless:<br/>filter, transform| S2[Stream big-orders]
    S -->|stateful:<br/>counter per key| T[(Table:<br/>ann = 2, bob = 1)]
    T -->|every change| L[Changelog topic<br/>compacted]
    L -->|on restart| T
```

- **Stateless**: each record is processed by itself — a filter, a transformation, enrichment. As many processor instances can run as there are partitions ([module 03](../03-consumers-and-groups/basics.en.md)).
- **Stateful**: the result depends on past records — a counter, a sum, a join of two streams. The state has to be stored somewhere.

## Preparation

A broker from [module 01](../01-kafka-basics/basics.en.md#preparation) and `confluent-kafka` are needed. Helpers — file `stream_utils.py`:

```python
import json
import time

from confluent_kafka import Consumer, OFFSET_BEGINNING, Producer, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"


def fresh_topic(name, config=None):
    """Delete the topic if it exists and create it again with one partition."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, 1, 1, config=config or {})])[name].result()
            break
        except Exception as e:
            if "ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


def produce(topic, records):
    """Write (key, value[, timestamp_ms]) tuples; values are JSON."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for key, value, *timestamp in records:
        producer.produce(topic, key=key, value=json.dumps(value),
                         **({"timestamp": timestamp[0]} if timestamp else {}))
    producer.flush()


def read_all(topic):
    """Read the single partition from the start to its current end: [(key, value, timestamp_ms), ...]."""
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "reader", "enable.auto.commit": False})
    partition = TopicPartition(topic, 0, OFFSET_BEGINNING)
    consumer.assign([partition])
    end = consumer.get_watermark_offsets(partition, timeout=10)[1]
    result = []
    position = 0
    while position < end:
        msg = consumer.poll(1.0)
        if msg is None or msg.error():
            continue
        position = msg.offset() + 1
        value = json.loads(msg.value()) if msg.value() is not None else None
        result.append((msg.key().decode(), value, msg.timestamp()[1]))
    consumer.close()
    return result
```

- `fresh_topic` re-creates an empty one-partition topic (with settings, if given).
- `produce` writes "key, value" tuples (optionally with a record timestamp), the values are JSON.
- `read_all` reads the single partition from the start to its end at the time of the call, so the output of the examples is reproducible. A real processor subscribes with a group and runs forever.

## Stateless processing

Select the big orders (500 and up) and flag them.

`stateless.py`:

```python
from stream_utils import fresh_topic, produce, read_all

for topic in ("orders", "big-orders"):
    fresh_topic(topic)
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])

# Stateless step: each record is judged on its own, nothing is remembered between records
big = [(key, {**value, "flag": "big"}) for key, value, _ in read_all("orders") if value["total"] >= 500]
produce("big-orders", big)
for key, value, _ in read_all("big-orders"):
    print(key, value)
```

```text
bob {'total': 900, 'flag': 'big'}
ann {'total': 700, 'flag': 'big'}
```

Two of the three orders reached the topic `big-orders`; the order of `ann` for 40 was filtered out. The record itself was enough to decide: nothing needs to be remembered.

## State

Now count the orders of each customer. The processor stops after two records and starts again (a new process): the offsets of the first two are committed, and the counter lived in memory.

`stateful.py`:

```python
from stream_utils import fresh_topic, produce, read_all

fresh_topic("orders")
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])


def count_orders(records, state):
    for key, _, _ in records:
        state[key] = state.get(key, 0) + 1
    return state


records = read_all("orders")
print("before restart:", count_orders(records[:2], {}))
# A new process: offsets of the first two records were committed, memory is empty
print("after restart: ", count_orders(records[2:], {}))
print("correct:       ", count_orders(records, {}))
```

```text
before restart: {'ann': 1, 'bob': 1}
after restart:  {'ann': 1}
correct:        {'ann': 2, 'bob': 1}
```

After the restart `ann` has 1 instead of 2: the new `ann` record was added to zero, because the counter did not survive the restart, and there is no need to read past records again — the position is already committed. There are two solutions: recompute everything from the start of the topic (slow, and impossible if the old records have already expired) or **save the state together with the position**.

## State in a topic: the changelog

State can be stored in Kafka itself. Every change of the counter is written to a **changelog** topic keyed by the customer. The topic is **compacted** ([module 04](../04-topics-and-retention/basics.en.md)): Kafka keeps the last value of each key, and the changelog does not grow with the number of records. On start the processor reads the changelog and restores the state: the last value of a key wins.

`changelog.py`:

```python
from confluent_kafka import Producer

from stream_utils import BOOTSTRAP, fresh_topic, produce, read_all

fresh_topic("orders")
fresh_topic("order-counts", config={"cleanup.policy": "compact"})  # the changelog of the state
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])


def restore():
    """Rebuild the state from the changelog: the last value of each key wins."""
    return {key: value for key, value, _ in read_all("order-counts")}


def process(records, state):
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for key, _, _ in records:
        state[key] = state.get(key, 0) + 1
        producer.produce("order-counts", key=key, value=str(state[key]))  # every change is logged
    producer.flush()
    return state


records = read_all("orders")
print("before restart:", process(records[:2], {}))
state = restore()  # a new process starts from the changelog
print("restored:      ", state)
print("after restart: ", process(records[2:], state))
```

```text
before restart: {'ann': 1, 'bob': 1}
restored:       {'ann': 1, 'bob': 1}
after restart:  {'ann': 2, 'bob': 1}
```

Now the result after the restart is right: `ann` = 2. The changelog `order-counts` is a table of counters written as a stream of changes: this is where the connection between stream and table shows. A catch: in this simplified code writing to the changelog and committing the position are separate actions, and a failure between them gives repeated or lost processing. Strict guarantees come from combining with transactions ([module 05](../05-delivery-semantics/basics.en.md), [the exactly-once recipe](../../recipes/exactly-once-pipeline/overview.en.md)); in Kafka Streams this logic is built in.

## Kafka Streams

**Kafka Streams** is a Java stream processing library, not a separate cluster: the application itself reads and writes topics and connects to brokers as an ordinary client. The library does what we assembled by hand: it keeps state locally (in RocksDB, an embedded key-value database), writes every change of it to a compacted changelog topic, and on restart or a move to another instance restores the state from the changelog. It scales like a consumer group: instances share partitions ([module 03](../03-consumers-and-groups/basics.en.md)).

The distribution includes a WordCount demonstration: it counts words in an input topic. The image `apache/kafka` is built on Alpine without the library `libstdc++`, and RocksDB fails with `UnsatisfiedLinkError`, so it has to be added to a disposable broker container (add it explicitly in your own Alpine images). Commands (the broker container is `kafka`):

```bash
docker exec -u root kafka apk add --no-cache libstdc++
export MSYS_NO_PATHCONV=1
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --create --topic streams-plaintext-input --partitions 1
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --create --topic streams-wordcount-output --partitions 1
printf 'to be or not to be\nkafka streams keeps state\nto keep state\n' | docker exec -i kafka /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server localhost:9092 --topic streams-plaintext-input
docker exec -d kafka sh -c "timeout 40 /opt/kafka/bin/kafka-run-class.sh org.apache.kafka.streams.examples.wordcount.WordCountDemo"
sleep 25
docker exec kafka /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic streams-wordcount-output --from-beginning \
  --formatter-property print.key=true \
  --formatter-property value.deserializer=org.apache.kafka.common.serialization.LongDeserializer --timeout-ms 8000
```

```text
to	1
be	1
or	1
not	1
to	2
be	2
kafka	1
streams	1
keeps	1
state	1
to	3
keep	1
state	2
```

Walkthrough:

- The input topic holds three lines; the demo splits them into words and counts.
- The output is a **stream of table changes**: the key is the word, the value is the current counter. The word `to` went 1, 2, 3: each new occurrence produces a new record.
- Because of internal buffering and the commit interval, intermediate values sometimes collapse: some of them may be missing from the output.
- The application created service topics. The command `kafka-topics.sh --list` shows, among others, `streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog` — the changelog with `cleanup.policy=compact` (the same trick as in `changelog.py`) — and `…-repartition`, a topic for redistributing records by key.

## When to use

| Scenario | Is stream processing suitable |
|---|---|
| Filter, enrich, route the records of a topic | yes, a consumer and a producer are enough |
| Counters, sums, joins by key in real time | yes: Kafka Streams, ksqlDB, Flink |
| Aggregates over time windows (per hour, per day) | yes, see the [advanced theory](advanced.en.md) |
| Complex analytics over the whole history, ad-hoc queries | no: load the data into an analytical database, for example [ClickHouse](../../../clickhouse/overview.en.md) |
| One-off data load and export | no: [Kafka Connect](../08-kafka-connect/basics.en.md) |

| Criterion | Own consumer | Kafka Streams | ksqlDB | Flink |
|---|---|---|---|---|
| How it is written | code in any language | a Java/JVM library | SQL-like queries | code (Java, Python, SQL) |
| A separate cluster | no | no, the application itself | yes, a ksqlDB server | yes |
| State and recovery | you implement it | built in | built in | built in |
| Scaling | consumer group | group of application instances | cluster of servers | cluster of tasks |

The comparison table gives guidelines from the product documentation: check current capabilities and licenses before choosing.

## Try it yourself

<details>
<summary>1. Change <code>stateless.py</code> so that orders of 100 and up go to <code>big-orders</code>. How many records will there be?</summary>

Two: the order for 40 is below the threshold of 100 and is filtered out, leaving the orders for 900 (`bob`) and for 700 (`ann`). The threshold of 100 changes nothing in the result because the data has no orders between 100 and 500.

</details>

<details>
<summary>2. What happens if compaction is not enabled in <code>changelog.py</code> (<code>cleanup.policy=delete</code>)?</summary>

The restore result is the same: all changelog records are read and the last one wins. But the changelog grows with every change instead of holding one value per key; by retention time old records can vanish together with values of rarely updated keys, and the state is restored incompletely. Compaction exists exactly for this.

</details>

<details>
<summary>3. Why can't several Kafka Streams instances share the counter of one key?</summary>

All records of one key go to one partition, and a partition belongs to one instance of the group ([module 03](../03-consumers-and-groups/basics.en.md)). So the key's counter lives in one place, and state is divided between instances by partitions.

</details>

## Common beginner mistakes

- ❌ Keeping state only in process memory → ✅ write changes to a compacted changelog topic.
- ❌ Assuming that restarting a processor is safe without restoring state → ✅ restore it from the changelog on start.
- ❌ Processing the records of one key in different partitions → ✅ the key determines the partition; per-key aggregates are computed in one.
- ❌ Taking Kafka Streams for a one-off export → ✅ Connect exists for moving data.
- ❌ Expecting strict guarantees from the pair "wrote to the changelog, committed the position" → ✅ use transactions and Kafka Streams.
- ❌ Running the Streams demo in an Alpine image without `libstdc++` → ✅ add the library or take a glibc-based image.

## Summary

- Stream processing reads topics, transforms records and writes the result to other topics.
- Stateless processing judges each record separately; stateful depends on past records and requires storing state.
- A stream is events, a table is the last value per key; table changes form a stream again.
- State survives a restart if every change of it is written to a compacted changelog topic and restored from it.
- Kafka Streams does this automatically: local store, changelog, recovery, scaling by partitions.
- Strict guarantees need transactions ([module 05](../05-delivery-semantics/basics.en.md)).

**Next:** state can be restored, but how do you compute sums "over the last hour", and what do you do with records that arrive late? Windows and late events are in the [advanced theory](advanced.en.md). And how Kafka stores the log and replicas on disk and where its speed comes from — in [module 13 · Internals](../13-internals/overview.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — windows, late events, internal topics
- Earlier: [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md), [04 · Topics and retention](../04-topics-and-retention/basics.en.md), [05 · Delivery semantics](../05-delivery-semantics/basics.en.md)
- Next module: [13 · Internals](../13-internals/overview.en.md)
- Recipe: [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)

## Sources

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)
