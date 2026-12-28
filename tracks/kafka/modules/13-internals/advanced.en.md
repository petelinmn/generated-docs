---
title: "Internals: advanced"
lang: en
track: kafka
kind: module
doc: advanced
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). How the broker finds, deletes and compacts data.

## Sparse indexes

```console
$ kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.index
Dumping /tmp/kafka-logs/events-0/00000000000000000000.index
offset: 19 position: 5211
offset: 29 position: 10422
offset: 39 position: 15633
offset: 49 position: 20844
offset: 59 position: 26055
```

```console
$ kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.timeindex
Dumping /tmp/kafka-logs/events-0/00000000000000000000.timeindex
timestamp: 1796637440477 offset: 9
timestamp: 1796637440484 offset: 329
timestamp: 1796637440485 offset: 969
timestamp: 1796637440486 offset: 1669
```

The index stores a point roughly every `index.interval.bytes` (4096 by default): offset → file position. The broker binary-searches the nearest point and reads forward. The time index allows starting to read from a moment.

## Deletion

```console
$ kafka-get-offsets.sh --bootstrap-server localhost:9092 --topic events --time earliest
events:0:0
```

```console
$ kafka-get-offsets.sh --bootstrap-server localhost:9092 --topic events --time latest
events:0:4000
```

```python
from confluent_kafka import TopicPartition
from confluent_kafka.admin import AdminClient, OffsetSpec

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
tp = TopicPartition("events", 0, 2500)
print("new low watermark:", list(admin.delete_records([tp]).values())[0].result().low_watermark)
earliest = admin.list_offsets({TopicPartition("events", 0): OffsetSpec.earliest()})
print("earliest:", list(earliest.values())[0].result().offset)
```

```text
new low watermark: 2500
earliest: 2500
```

`delete_records` moves the lower bound (log start offset): records below it are no longer readable, and files are removed once a whole segment falls below the bound. Time and size retention work the same way — they delete **segments**, not single records, so data lives longer than the configured period.

## Compaction

The `state` topic was created with `cleanup.policy=compact` and very aggressive settings, to see cleaning within seconds.

```python
from confluent_kafka import Consumer, TopicPartition

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "look", "enable.auto.commit": False})
consumer.assign([TopicPartition("state", 0, 0)])
rows = []
while True:
    m = consumer.poll(3.0)
    if m is None:
        break
    rows.append((m.offset(), m.key().decode(), m.value().decode()))
consumer.close()
print(rows)
```

Before and after cleaning:

```text
[(0, 'a', '1'), (1, 'b', '1'), (2, 'a', '2'), (3, 'c', '1'), (4, 'a', '3'), (5, 'b', '2'), (6, 'd', '1')]
[(3, 'c', '1'), (4, 'a', '3'), (5, 'b', '2'), (6, 'd', '1')]
```

The latest values per key remain and offsets are not renumbered — there are holes. The active segment is not cleaned, so recent duplicates of a key may always be there. Do not assume offsets are consecutive.

## The offsets topic

```python
from confluent_kafka import Consumer, TopicPartition

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "billing", "enable.auto.commit": False})
consumer.commit(offsets=[TopicPartition("events", 0, 3000)], asynchronous=False)
print(consumer.committed([TopicPartition("events", 0)], timeout=10)[0].offset)
consumer.close()
```

```text
3000
```

Committing a position is an ordinary write into the compacted `__consumer_offsets` topic:

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic __consumer_offsets --from-beginning --timeout-ms 6000 --formatter org.apache.kafka.tools.consumer.OffsetsMessageFormatter
{"key":{"type":1,"data":{"group":"billing","topic":"events","partition":0}},"value":{"version":4,"data":{"offset":3000,"leaderEpoch":-1,"metadata":"","commitTimestamp":1796637464056,"topicId":"syet78A1TjCtAYnEGalzUg"}}}
```

The partition of that topic is chosen by a hash of `group.id`, and its leader acts as the group coordinator.

## Related materials

- [Expert theory](expert.en.md)
- [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md)
- [07 · Replication and availability](../../modules/07-replication-and-availability/overview.en.md)
- [10 · Performance](../../modules/10-performance/overview.en.md)
- [Linux: performance troubleshooting](../../../linux/modules/15-performance-troubleshooting/overview.en.md)
- [PostgreSQL: backups and WAL](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)

## Sources

- [Log implementation](https://kafka.apache.org/43/documentation/#log)
- [Design: persistence and efficiency](https://kafka.apache.org/43/documentation/#design)
- [KRaft operations](https://kafka.apache.org/43/documentation/#kraft)
- [Topic configs](https://kafka.apache.org/43/documentation/#topicconfigs)
