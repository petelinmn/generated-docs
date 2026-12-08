---
title: "Stream processing: basics"
lang: en
track: kafka
kind: module
doc: basics
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Stream processing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

From transforming a record to state. The `produce` and `read_all` helpers are used by every Python example.

## Helper functions

```python
import json
from confluent_kafka import Consumer, Producer, TopicPartition, OFFSET_BEGINNING


def produce(topic, records):
    p = Producer({"bootstrap.servers": "localhost:9092"})
    for key, value, *ts in records:
        p.produce(topic, key=key, value=json.dumps(value), **({"timestamp": ts[0]} if ts else {}))
    p.flush()


def read_all(topic):
    c = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "reader", "enable.auto.commit": False})
    c.assign([TopicPartition(topic, 0, OFFSET_BEGINNING)])
    end = c.get_watermark_offsets(TopicPartition(topic, 0), timeout=10)[1]
    out = []
    while len(out) < end:
        m = c.poll(1.0)
        if m is not None and m.error() is None:
            out.append((m.key().decode() if m.key() else None, json.loads(m.value()), m.timestamp()[1]))
    c.close()
    return out
```

`read_all` reads the single partition from start to end so the example output is reproducible. A real processor subscribes as a group and runs forever.

## Stateless processing

```python
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])

# stateless step: filter and enrich every record on its own
out = [(key, {**value, "flag": "big"}) for key, value, _ in read_all("orders") if value["total"] >= 500]
produce("big-orders", out)
for key, value, _ in read_all("big-orders"):
    print(key, value)
```

```text
bob {'total': 900, 'flag': 'big'}
ann {'total': 700, 'flag': 'big'}
```

Each record is processed on its own: you can run as many instances as there are partitions.

## State

```python
def count_orders(records, state):
    for key, _, _ in records:
        state[key] = state.get(key, 0) + 1
    return state


records = read_all("orders")
state = count_orders(records[:2], {})
print("before restart:", state)
state = count_orders(records[2:], {})      # a new process, offsets were committed, memory is empty
print("after restart: ", state)
print("correct:       ", count_orders(records, {}))
```

```text
before restart: {'ann': 1, 'bob': 1}
after restart:  {'ann': 1}
correct:        {'ann': 2, 'bob': 1}
```

After the restart the counter started from zero: the offsets were already committed while the state lived in memory. The cures are recomputing from the beginning or saving the state together with the offset.

## Kafka Streams

It is a Java library, not a separate cluster: the application itself reads and writes topics. The distribution includes a WordCount demo. Three lines were written to the input topic: `to be or not to be`, `kafka streams keeps state`, `to keep state`.

```console
$ kafka-run-class.sh org.apache.kafka.streams.examples.wordcount.WordCountDemo
```

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic streams-wordcount-output --from-beginning \
    --formatter-property print.key=true \
    --formatter-property value.deserializer=org.apache.kafka.common.serialization.LongDeserializer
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

The output is a changelog of a table: the key is the word, the value the current count (`to` went 1, 2, 3). Because of caching and the commit interval intermediate values may also be collapsed.

An image gotcha: `apache/kafka` is built on Alpine without `libstdc++`, and the local RocksDB store fails with `UnsatisfiedLinkError`. For this run the library had to be added to the disposable container: `docker exec -u root <broker> apk add --no-cache libstdc++`. In your own Alpine-based application images add it explicitly, or use a glibc image.

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md)
- module 13 of the roadmap (Internals)
- [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)

## Sources

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)
