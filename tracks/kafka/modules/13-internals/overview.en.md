---
title: "Internals"
lang: en
track: kafka
kind: module
doc: overview
slug: 13-internals
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Internals

🌐 [Русский](overview.ru.md) · **English**

> What sits on a broker's disk and how it works: log segments, indexes, compaction, internal topics and the KRaft metadata cluster.

## In short

A partition is a directory of segments: append-only record files and sparse indexes for them. Whole segments are deleted and compacted. Speed comes from sequential I/O and the OS page cache, and the cluster metadata itself lives in a log replicated with Raft. The files and tool output come from a single Kafka 4.3.1 broker.

## Key ideas

- The log is append-only; reading does not remove records.
- The unit written to disk is a batch, not a message.
- Indexes are sparse: finding an offset is a jump plus a short scan.
- The broker relies on the page cache, not on its heap.
- KRaft controllers keep metadata as a log of events.

## Minimal example

```console
$ ls /tmp/kafka-logs/events-0
00000000000000000000.index  00000000000000000000.log  00000000000000000000.timeindex
```

## When to use and when not

| Question | What from this module helps |
|---|---|
| Why disk was not freed after retention expired | only closed segments are deleted |
| Why a compacted topic still has old values | the active segment is not compacted |
| Why a lagging consumer slows the broker | reads miss the page cache |
| How many partitions a broker can take | each means files, descriptors and metadata |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | a partition on disk: segments, batches and offsets |
| [2. Advanced theory](advanced.en.md) | indexes, segment deletion and compaction, internal topics, KRaft |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka 13-internals level 5` |
| 6. Tests | not created yet — `/learn kafka 13-internals level 6` |

## Related materials

- [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md)
- [07 · Replication and availability](../../modules/07-replication-and-availability/overview.en.md)
- [10 · Performance](../../modules/10-performance/overview.en.md)
- [Linux: performance troubleshooting](../../../linux/modules/15-performance-troubleshooting/overview.en.md)
- [PostgreSQL: backups and WAL](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)
- [Module 14: Kafka on Kubernetes](../../modules/14-kubernetes/overview.en.md)
