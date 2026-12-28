---
title: "Internals: basic theory"
lang: en
track: kafka
kind: module
doc: basics
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Internals: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Kafka basics](../01-kafka-basics/basics.en.md), [04 · Topics and retention](../04-topics-and-retention/basics.en.md), [10 · Performance](../10-performance/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The earlier modules explained how to use Kafka: records live in a log, retention deletes old ones, compaction keeps the last value of a key, batches speed up writes. But why does deletion happen in chunks, why does compaction not touch fresh records, where does the speed of reading from an arbitrary place come from? The answers lie in **how the log is stored on disk**. This knowledge is needed to explain behavior that otherwise looks strange and to troubleshoot.

The module answers:

1. **Which files does a partition consist of**, and what is in them?
2. **What is a record batch** on disk, and how can you look at one?
3. **How does Kafka find a record by offset** without reading the file from the start?

[Module 04](../04-topics-and-retention/basics.en.md) set `segment.bytes` and retention, [module 10](../10-performance/basics.en.md) covered batches. Here you see what stands behind them. After this module you can open a partition directory, read segment files with `kafka-dump-log.sh` and explain why deletion and compaction work by segments.

## A partition is a directory of segments

An analogy: an archive of documents in folders. A partition's log does not lie in one huge file: it is cut into **segments**, like folders in a cabinet, each labeled with the number of its first document. New records are added only to the last, **active** folder; when it is full, the next one is started. Old folders are thrown away whole by retention, and that is cheap: a file is deleted, not individual records.

```mermaid
flowchart TB
    T[Topic events] --> P[Partition events-0<br/>a directory on the broker disk]
    P --> S1[Segment 0: records 0–2009<br/>closed]
    P --> S2[Segment 2010: records 2010…<br/>active, written to]
    S2 --> L[.log file: record batches]
    S2 --> I[.index file: offset → position]
    S2 --> TI[.timeindex file: time → offset]
```

Each segment is a set of files with one name: the offset of its first record, padded with zeros to 20 digits. Inside `.log` lie **batches** of records — the very ones the producer assembles ([module 10](../10-performance/basics.en.md)): they reach the disk in the same form, without repacking.

## Preparation

A broker from [module 01](../01-kafka-basics/basics.en.md#preparation) (container `kafka`) and `confluent-kafka` are needed. Create the topic `events` with one partition and small 1 MB segments, so that there are several:

```bash
export MSYS_NO_PATHCONV=1   # Git Bash on Windows: do not rewrite /opt/... paths
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 \
  --create --topic events --partitions 1 --config segment.bytes=1048576
```

`write.py` writes 4000 records of 500 bytes (about two megabytes) in batches of up to 10 records:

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

The data directory is set by the broker parameter `log.dirs`. Where it is on your machine is shown by the tool:

```bash
docker exec kafka /opt/kafka/bin/kafka-log-dirs.sh --bootstrap-server localhost:9092 --describe --topic-list events
```

```text
{"brokers":[{"broker":1,"logDirs":[{"partitions":[{"partition":"events-0","size":2084400,"offsetLag":0,"isFuture":false}],"error":null,"logDir":"/tmp/kafka-logs"}]}],"version":1}
```

`logDir` is `/tmp/kafka-logs`, the partition size is 2,084,400 bytes: 4000 records of 500 bytes plus overhead. The paths below are given for this directory.

## A partition on disk

```bash
docker exec kafka ls -l /tmp/kafka-logs/events-0
```

```text
-rw-r--r-- 1 appuser appuser     1600 Dec 23 13:14 00000000000000000000.index
-rw-r--r-- 1 appuser appuser  1047411 Dec 23 13:14 00000000000000000000.log
-rw-r--r-- 1 appuser appuser      204 Dec 23 13:14 00000000000000000000.timeindex
-rw-r--r-- 1 appuser appuser 10485760 Dec 23 13:14 00000000000000002010.index
-rw-r--r-- 1 appuser appuser  1036989 Dec 23 13:14 00000000000000002010.log
-rw-r--r-- 1 appuser appuser       10 Dec 23 13:14 00000000000000002010.snapshot
-rw-r--r-- 1 appuser appuser 10485756 Dec 23 13:14 00000000000000002010.timeindex
-rw-r--r-- 1 appuser appuser        8 Dec 23 13:14 leader-epoch-checkpoint
-rw-r--r-- 1 appuser appuser       43 Dec 23 13:14 partition.metadata
```

Walkthrough:

- Two segments: `…0000.*` (records from 0) and `…2010.*` (records from 2010). The name is the offset of the segment's first record. The first segment was closed when the next batch no longer fit into `segment.bytes` (its `.log` is about 1 MB, 2010 records); after that writing went to a new segment.
- Writes go **only to the last, active** segment. A closed segment never changes again — so it can be safely deleted whole or rewritten during compaction (compaction touches only closed segments, [module 04](../04-topics-and-retention/basics.en.md)).
- `.log` holds the records themselves; `.index` and `.timeindex` are indexes (more below). A closed segment's indexes are short (1600 and 204 bytes), the active one's are preallocated to the maximum size (about 10 MB): they fill as writing goes on.
- `leader-epoch-checkpoint` is the history of the partition's leaders (needed in replication, [module 07](../07-replication-and-availability/basics.en.md)), `partition.metadata` is the topic id, `.snapshot` is the producer state for idempotence ([module 05](../05-delivery-semantics/basics.en.md)).

## Batches, not messages

The tool `kafka-dump-log.sh` helps look into `.log`:

```bash
docker exec kafka /opt/kafka/bin/kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.log | head -5 | cut -c1-250
```

```text
Dumping /tmp/kafka-logs/events-0/00000000000000000000.log
Log starting offset: 0
baseOffset: 0 lastOffset: 9 count: 10 baseSequence: -1 lastSequence: -1 producerId: -1 producerEpoch: -1 partitionLeaderEpoch: 0 isTransactional: false isControl: false deleteHorizonMs: OptionalLong.empty position: 0 CreateTime: 1798031659937 size: 5211 magic: …
baseOffset: 10 lastOffset: 19 count: 10 baseSequence: -1 lastSequence: -1 producerId: -1 producerEpoch: -1 partitionLeaderEpoch: 0 isTransactional: false isControl: false deleteHorizonMs: OptionalLong.empty position: 5211 CreateTime: 1798031659937 size: 5211 magic: …
```

Each line `baseOffset … lastOffset` is one **batch**: ten records (`count: 10`), 5211 bytes, starting in the file at position 0, 5211, 10422… A batch has a common header, a checksum (CRC) and common compression: the whole batch is compressed, not individual records. Here a batch holds up to 10 records because the producer is configured so (`batch.num.messages=10`). Small batches are overhead on disk and on the network: a header per every 5000 bytes.

The flag `--print-data-log` shows the records themselves:

```text
| offset: 0 CreateTime: 1798031659937 keySize: 6 valueSize: 500 sequence: -1 headerKeys: [] key: user-0 payload: xxxx…
| offset: 1 CreateTime: 1798031659937 keySize: 6 valueSize: 500 sequence: -1 headerKeys: [] key: user-1 payload: xxxx…
```

The key is 6 bytes (`user-0`), the value 500, the offsets are consecutive.

## How to find a record by offset

To read a record at an arbitrary offset there is no need to read the file from the start. Two steps are needed:

1. **Choose the segment.** The file names are sorted base offsets, so the right segment is found by binary search: record 3000 lies in the segment `…2010` (the last one whose base offset is not greater than 3000).
2. **Find the position in the file.** The `.index` file is a **sparse index**: it does not list every record but stores a pair "offset — position of the batch in `.log`" roughly once per 4096 bytes (the setting `log.index.interval.bytes`). The broker finds the nearest index entry before the needed offset and reads forward from it.

```bash
docker exec kafka /opt/kafka/bin/kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.index | head -5
docker exec kafka /opt/kafka/bin/kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.timeindex | head -4
```

```text
Dumping /tmp/kafka-logs/events-0/00000000000000000000.index
offset: 19 position: 5211
offset: 29 position: 10422
offset: 39 position: 15633
offset: 49 position: 20844
Dumping /tmp/kafka-logs/events-0/00000000000000000000.timeindex
timestamp: 1798031659937 offset: 9
timestamp: 1798031659939 offset: 39
timestamp: 1798031659940 offset: 139
```

- In `.index` a pair "offset — position": batches of 5211 bytes are larger than the 4096 interval, so the index has an entry per batch.
- `.timeindex` holds pairs "time — offset"; it supports searching a record by time (`offsets_for_times`, [module 04](../04-topics-and-retention/basics.en.md)).

Check: reading from the place where the 3000th record lies.

`read_at.py`:

```python
from confluent_kafka import Consumer, TopicPartition

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "peek", "enable.auto.commit": False})
consumer.assign([TopicPartition("events", 0, 3000)])  # jump straight to offset 3000
msg = consumer.poll(10)
print("offset", msg.offset(), "key", msg.key().decode(), "size", len(msg.value()))
consumer.close()
```

```text
offset 3000 key user-0 size 500
```

Record 3000 is obtained at once, with key `user-0`, since `3000 % 5 == 0`.

## What else the broker stores

Besides topics, the data directory holds service logs built the same way — from segments:

- `__cluster_metadata-0` is the cluster metadata log in KRaft mode (topics, configurations, leaders); it is maintained by the controllers ([module 07](../07-replication-and-availability/basics.en.md)).
- `__consumer_offsets-N` are compacted topics that store group positions ([module 03](../03-consumers-and-groups/basics.en.md)); their structure is in the [advanced theory](advanced.en.md).

So Kafka stores both its data and its metadata with the same mechanism — a log.

## Where speed comes from

The properties from [module 10](../10-performance/basics.en.md) follow from this design:

- Writes are **sequential** (always to the end of the active segment) — fast on any disk.
- The broker keeps no cache of its own: data first lands in the operating system's **page cache** (the memory area where the OS keeps recently written and read files), and readers following the end of the log get it from memory.
- Batches are stored in the form they arrived in and in which they will go to the reader, so data can be served without extra transformations.

## When this knowledge helps

| Question | Answer from the log design |
|---|---|
| Why are old records not deleted right after the retention time? | whole segments are deleted when **all** records of a segment are older than the limit; the active segment is closed by `segment.ms` or size ([module 04](../04-topics-and-retention/basics.en.md)) |
| Why does compaction not touch fresh records? | it works only with closed segments |
| Why is a topic of a thousand partitions "heavy"? | every partition has its own files and indexes |
| Why are tiny segments harmful? | many files, frequent switching of the active segment |
| Why are large batches more efficient? | one header and one compression per batch |

| Criterion | Kafka log | [RabbitMQ](../../../rabbitmq/modules/13-internals/basics.en.md) queue | Database write-ahead log (WAL) |
|---|---|---|---|
| Storage | segments on disk, read many times | a message is removed after acknowledgement | a change log for recovery |
| Access by position | yes, by offset via the index | no | by record number (LSN) |
| Data lifetime | by time, size or compaction | until read | until a checkpoint is done |

A similar mechanism is the [WAL in PostgreSQL](../../../postgresql/modules/12-backups-and-recovery/overview.en.md): the same idea of a sequential log, but with a different role.

## Try it yourself

<details>
<summary>1. Create a topic with <code>segment.bytes=1048576</code> and write 4000 records of 500 bytes. How many segments will there be and why?</summary>

Two: 4000 × (500 + headers) ≈ 2 MB, with a segment size of about 1 MB the first one closed at offset 2010 (the next batch no longer fit into it) and the rest went into the second. The number of segments is the data size divided by `segment.bytes`, rounded up.

</details>

<details>
<summary>2. Why does the <code>.index</code> file of the active segment take 10 MB and that of a closed one 1600 bytes?</summary>

For the active segment the index is created in advance at the maximum size (`segment.index.bytes`, 10 MB by default) and fills as writing goes on. When the segment is closed the index is trimmed to the size actually used.

</details>

<details>
<summary>3. What does <code>kafka-dump-log.sh</code> show for a segment if the producer enabled compression?</summary>

The batch lines will show `compresscodec` — the compression codec (in our experiment `none`). The whole batch is compressed at once; the records inside a batch are visible to the tool after decompression.

</details>

## Common beginner mistakes

- ❌ Thinking a record is deleted right after the retention time → ✅ a whole segment is deleted when all its records have expired.
- ❌ Touching a partition's files by hand → ✅ manage through topic settings and tools.
- ❌ Keeping data on a network or slow file system without need → ✅ log speed is the speed of sequential disk writes and the page cache.
- ❌ Creating thousands of tiny segments (`segment.bytes` in kilobytes) → ✅ segments of hundreds of megabytes or gigabytes.
- ❌ Confusing a record's offset with a position in the file → ✅ the offset is the record number in the partition, the position is a byte in `.log`; the index links them.

## Summary

- A partition is a directory of segments; the name of a segment's files is the offset of its first record.
- Writes go only to the active segment; closed segments are immutable, deleted and compacted whole.
- `.log` holds batches of records in the form the producer assembled them; `kafka-dump-log.sh` shows batches and records.
- `.index` and `.timeindex` are sparse indexes: finding a record by offset is a binary search of the segment and a read from the nearest index entry.
- Cluster metadata and group positions are stored by the same logs.
- Speed comes from sequential writes, the OS page cache and batches.

**Next:** the log design is clear; what remains is running Kafka in Kubernetes, where brokers need persistent volumes, stable names and a start order — [module 14 · Kafka on Kubernetes](../14-kubernetes/overview.en.md). Sparse indexes, deletion, compaction and the service offsets topic are covered in detail in the [advanced theory](advanced.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — indexes, deletion, compaction, the offsets topic
- Earlier: [04 · Topics and retention](../04-topics-and-retention/basics.en.md), [07 · Replication and availability](../07-replication-and-availability/basics.en.md), [10 · Performance](../10-performance/basics.en.md)
- Next module: [14 · Kafka on Kubernetes](../14-kubernetes/overview.en.md)
- Analog in RabbitMQ: [Internals](../../../rabbitmq/modules/13-internals/basics.en.md)
- Linux: [memory and performance](../../../linux/modules/15-performance-troubleshooting/overview.en.md)

## Sources

- [Log implementation](https://kafka.apache.org/43/documentation/#log)
- [Design: persistence and efficiency](https://kafka.apache.org/43/documentation/#design)
- [KRaft operations](https://kafka.apache.org/43/documentation/#kraft)
- [Topic configs](https://kafka.apache.org/43/documentation/#topicconfigs)
