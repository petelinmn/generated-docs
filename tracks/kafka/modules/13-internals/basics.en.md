---
title: "Internals: basics"
lang: en
track: kafka
kind: module
doc: basics
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `events` topic with one partition and small segments (`segment.bytes=1048576`) so they are visible. The data directory is set by `log.dirs`; in the container used here it is `/tmp/kafka-logs`.

## Writing data

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092", "linger.ms": 50, "batch.num.messages": 10})
for i in range(4000):
    producer.produce("events", key=f"user-{i % 5}", value=b"x" * 500)
    producer.poll(0)
producer.flush()
print("sent")
```

```text
sent
```

4000 records of 500 bytes are about two megabytes.

## A partition on disk

```console
$ ls -1 /tmp/kafka-logs/events-0
00000000000000000000.index
00000000000000000000.log
00000000000000000000.timeindex
00000000000000002010.index
00000000000000002010.log
00000000000000002010.snapshot
00000000000000002010.timeindex
leader-epoch-checkpoint
partition.metadata
```

A segment is named after the offset of its first record. `.log` holds data, `.index` and `.timeindex` are indexes, `leader-epoch-checkpoint` the leader history, `partition.metadata` the topic id. Writes go only to the last, active segment.

## Batches, not messages

```console
$ kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.log
Dumping /tmp/kafka-logs/events-0/00000000000000000000.log
Log starting offset: 0
baseOffset: 0 lastOffset: 9 count: 10 baseSequence: -1 lastSequence: -1 producerId: -1 producerEpoch: -1 partitionLeaderEpoch: 0 isTransactional: false isControl: false d ...
baseOffset: 10 lastOffset: 19 count: 10 baseSequence: -1 lastSequence: -1 producerId: -1 producerEpoch: -1 partitionLeaderEpoch: 0 isTransactional: false isControl: false ...
```

A `baseOffset … lastOffset` line is one batch: it shares a header, CRC and compression. Here a batch holds up to 10 records because the producer was configured so. Small batches are overhead on disk and on the network.

## Related materials

- [Advanced theory](advanced.en.md)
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
