---
title: "Kafka performance"
lang: en
track: kafka
kind: module
doc: overview
slug: 10-performance
part: 3
levels: [1, 2, 3, 4]
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Kafka performance

🌐 [Русский](overview.ru.md) · **English**

> What determines Kafka's speed: batching and compression on the producer, fetching on the consumer, partitions, the broker's disk and page cache. And why laptop measurements cannot be trusted without caveats.

## In short

Kafka is fast because of **batches**: a producer accumulates records into a batch and compresses it whole, the broker writes the batch to disk as it is and serves it to consumers without repacking. The main levers: `linger.ms` and batch size (latency against throughput), `compression.type` (network and disk against CPU), the consumer's `fetch.*` and the number of partitions. Client defaults differ (Java and librdkafka), so numbers from other people's advice must be checked against your own client.

## Key ideas

- **Without batching Kafka is slow:** one record per batch gave 35 times fewer records per second (8k against 295k).
- **`linger.ms` changes latency**: at 500 ms delivering a single record took about 510 ms, at `0` milliseconds.
- **Compression works on a batch** and is stored compressed on the broker: on JSON-like records gzip left 29 %, zstd 26 %, lz4 45 %, snappy 48 %; gzip slowed the producer noticeably.
- **The bottleneck is not always the broker:** on one local broker the Python client hit its own limit, so the partition count and `fetch.*` changed nothing.
- **A single measurement proves nothing:** on this machine the speed of the same setting varied twofold between runs.
- **Disk and page cache:** the broker relies on the OS cache, so memory is needed beyond the heap; do not tune `log.flush.*`.
- **Quotas and `acks`** change guarantees and behaviour under load; their effect was not measured in this module.

## Minimal example

```python
producer = Producer({"bootstrap.servers": BOOTSTRAP, "compression.type": "zstd", "linger.ms": 20})
```

Everything was run against a real Apache Kafka 4.3.1 in Docker (see the [basic theory](basics.en.md)).

## When to use and when not

| Task | Setting |
|---|---|
| A large stream of similar records | batches, `linger.ms` 5–50, lz4 or zstd compression |
| Minimal latency for a single record | `linger.ms=0`, paying with the number of requests |
| Saving disk and network | `compression.type` |
| A slow consumer | more partitions and consumers, not `fetch.*` |

- ❌ Do not copy settings from other people's benchmarks without measuring your own load.
- ❌ Do not switch batching off for "low latency" without need.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | batches, `linger.ms`, how to measure honestly |
| [2. Advanced theory](advanced.en.md) | compression, partitions, consumer fetching, measurement tools |
| [3. Expert theory](expert.en.md) | reference of settings and defaults, OS and JVM, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka 10-performance level 5` |
| 6. Tests | not created yet — `/learn kafka 10-performance level 6` |

## Related materials

- Prerequisites: [02 · Producers](../02-producers/overview.en.md), [03 · Consumers and groups](../03-consumers-and-groups/overview.en.md)
- Before: [09 · Monitoring and operations](../09-monitoring/overview.en.md)
- Next: [11 · Security](../11-security/overview.en.md)
- RabbitMQ analogue: [10 · Performance](../../../rabbitmq/modules/10-performance/overview.en.md)
- [Linux](../../../linux/overview.en.md) — page cache, file systems
- [Module 13: internals](../../modules/13-internals/overview.en.md)
