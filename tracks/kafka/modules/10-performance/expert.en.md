---
title: "Performance: expert"
lang: en
track: kafka
kind: module
doc: expert
slug: 10-performance
part: 3
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. "Verified" means observed on a single Apache Kafka 4.3.1 broker; defaults and recommendations come from the Kafka 4.3 and librdkafka documentation.

## Reference

### Producer settings

| Setting | Java 4.3 | librdkafka | Meaning |
|---|---|---|---|
| `linger.ms` | 5 | 5 | waiting for a batch to accumulate |
| `batch.size` | 16384 | 1000000 | batch size limit in bytes |
| `batch.num.messages` | — | 10000 | limit on records per batch (at 1 speed fell 35 times — verified) |
| `buffer.memory` / `queue.buffering.max.kbytes` | 33554432 | 1048576 KB | the producer buffer; when full, `BufferError` (librdkafka) or blocking for `max.block.ms` (Java) |
| `queue.buffering.max.messages` | — | 100000 | limit of records in the librdkafka queue |
| `compression.type` | `none` | `none` | `none`, `gzip`, `snappy`, `lz4`, `zstd` (verified) |
| `compression.level` | `compression.gzip.level` −1, `lz4.level` 9, `zstd.level` 3 | −1 | the codec's level |
| `acks` | `all` | `-1` | replica acknowledgements |
| `enable.idempotence` | `true` | `false` | idempotence; implies `acks=all`, `max.in.flight` ≤ 5 |
| `max.in.flight.requests.per.connection` | 5 | 1000000 | requests in flight per connection |
| `delivery.timeout.ms` | 120000 | 300000 (`message.timeout.ms`) | the delivery time limit with retries |
| `request.timeout.ms` | 30000 | — | waiting for a broker reply |
| `send.buffer.bytes` / `socket.send.buffer.bytes` | 131072 | 0 (OS default) | socket buffer |
| `max.request.size` / `message.max.bytes` | 1048576 | 1000000 | request size; the broker limits it by the topic's `max.message.bytes` (1048588) |

### Consumer settings

| Setting | Java 4.3 | librdkafka | Meaning |
|---|---|---|---|
| `fetch.min.bytes` | 1 | 1 | how much to accumulate before replying |
| `fetch.max.wait.ms` / `fetch.wait.max.ms` | 500 | 500 | how long to wait for accumulation |
| `fetch.max.bytes` | 52428800 | 52428800 | the limit of a reply to a request |
| `max.partition.fetch.bytes` | 1048576 | 1048576 (`fetch.message.max.bytes`) | the per-partition limit |
| `max.poll.records` | 500 | — | records per `poll` (Java); does not affect fetching |
| `receive.buffer.bytes` | 65536 | 0 (OS) | socket buffer |
| `queued.min.messages`, `queued.max.messages.kbytes` | — | 100000, 65536 | the local prefetch queue |
| `session.timeout.ms` | (broker) | 45000 | detecting a consumer failure |
| `max.poll.interval.ms` | 300000 | 300000 | the limit between `poll` calls |
| `group.protocol` | `classic` | `classic` | `consumer` enables the new group protocol |

### Broker settings

| Setting | Default | Meaning |
|---|---|---|
| `num.network.threads` | 3 | network threads per listener (except the controller one) |
| `num.io.threads` | 8 | threads for request handling and disk operations |
| `num.replica.fetchers` | 1 | replication threads per source broker |
| `num.recovery.threads.per.data.dir` | 2 | log recovery threads |
| `log.segment.bytes` | 1073741824 | segment size |
| `message.max.bytes` | 1048588 | the largest batch after compression |
| `compression.type` (broker, topic) | `producer` | keep the producer's codec |
| `log.flush.interval.messages`, `log.flush.interval.ms` | unset (≈ no `fsync`) | do not tune |

### OS and JVM advice (documentation 4.3)

| Topic | Advice |
|---|---|
| memory | page cache: estimate `write throughput × 30 s` |
| disks | several drives; flush settings at defaults |
| file system | XFS with no changes; EXT4 has a list of options |
| descriptors | at least 100000 for the broker process |
| `vm.max_map_count` | about 65535 by default; at least two areas per partition, 50000 partitions can crash a broker |
| JVM | Java 17, 21 or 25; example: `-Xmx6g -Xms6g -XX:+UseG1GC -XX:MaxGCPauseMillis=20 -XX:InitiatingHeapOccupancyPercent=35` |

## Internals

- **A single binary format** shared by producer, broker and consumer: the broker does not repack a batch, so it can hand it to a consumer as it is (documentation).
- **Whole-batch compression** works better the larger the batch: so `linger.ms` helps compression too.
- **Zero-copy** (`sendfile`) removes the copy of data in user space when serving from the page cache; **with TLS enabled it is not used** (documentation), so encryption costs broker CPU ([module 11](../11-security/overview.en.md)).
- **Sequential writes and the page cache:** the broker only appends to the end of a segment, and the OS flushes data to disk and keeps hot data in memory.
- **Replication** repeats the consumer's path: followers read from the leader with the same fetch requests.

## Gotchas

### 1. Java and librdkafka defaults differ

Idempotence is on by default in Java and off in librdkafka; `batch.size` 16 KiB against 1 MB; `max.in.flight` 5 against a million.

### 2. One run is not a measurement

The speed of one setting varied twofold between runs (verified). Compare in turn and repeat.

### 3. The client hits its own limit

The Python client on this rig gave 300–400k records/s regardless of partitions, `acks` and `fetch.*`; no conclusion about the broker can be drawn from these numbers.

### 4. Latency at small `linger.ms` is unreliable

Numbers of a few ms depend on OS timers (1.2 and 43.8 ms in different runs at `linger.ms=0`); only large differences are stable (≈510 ms at `linger.ms=500`).

### 5. `gzip` on a hot path

It compresses well but slowed the producer five times (verified); `lz4` or `zstd` is the usual choice for a hot path.

### 6. Compression does not help the incompressible

Random or already compressed data (images, archives) will not shrink, and CPU is spent.

### 7. The batch size is limited

A batch (after compression) cannot exceed the broker's `message.max.bytes` and the topic's `max.message.bytes`.

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| larger `linger.ms` | big batches, better compression, fewer requests | higher latency |
| `zstd` compression | small size, moderate CPU | CPU on producer and consumer |
| `lz4`, `snappy` compression | fast | less compression |
| more partitions | consumer parallelism | memory and descriptors, slower rebalances and recovery |
| `acks=all` | durability | replication latency ([module 07](../07-replication-and-availability/basics.en.md)) |
| TLS | encryption | without zero-copy higher CPU load |

## Interview questions

<details><summary>1. Why is Kafka fast?</summary>

Batches and whole-batch compression, sequential log writes, the OS page cache, a single binary format with no repacking and zero-copy on serving.

→ [Internals](#internals)

</details>

<details><summary>2. What does `linger.ms` do?</summary>

It makes a producer wait for a batch to accumulate: bigger batches and higher throughput at the price of latency.

→ [Basics](basics.en.md#latency-against-throughput)

</details>

<details><summary>3. Trick: you are advised to raise `batch.size` from 16 KB. Will that help in confluent-kafka?</summary>

No: in librdkafka `batch.size` is already 1000000 bytes; `batch.num.messages` (10000) applies as well.

→ [Basics](basics.en.md#defaults-differ-between-clients)

</details>

<details><summary>4. Which compression codec do you choose?</summary>

For a hot path `lz4` or `zstd`; `gzip` compresses well but was five times slower than no compression; look at your data and CPU.

→ [Advanced theory](advanced.en.md#compression)

</details>

<details><summary>5. Trick: does the broker store records compressed or decompress them on write?</summary>

It checks the batch (decompressing) but stores and serves it compressed; it repacks only when the topic's codec differs from the producer's.

→ [Advanced theory](advanced.en.md#compression)

</details>

<details><summary>6. Will partitions speed up writing from one client?</summary>

Not necessarily: in the experiment they did not (the client was the bottleneck). Partitions give parallelism to several consumers of a group and spread load across brokers.

→ [Advanced theory](advanced.en.md#the-number-of-partitions)

</details>

<details><summary>7. Trick: you measured once and got 300k records/s. Can you rely on it?</summary>

No: speed varied twofold between runs; you need repeats, interleaved settings and a comparison with a Java load tool.

→ [Gotcha 2](#2-one-run-is-not-a-measurement)

</details>

<details><summary>8. Why not tune `log.flush.*`?</summary>

The documentation advises the defaults, under which Kafka does not `fsync` itself and relies on replication and the OS.

→ [Advanced theory](advanced.en.md#the-broker-threads-disk-memory)

</details>

<details><summary>9. What does zero-copy give and when does it not work?</summary>

Moving data from the page cache to the socket without copying into user space (`sendfile`); it is not used when TLS is enabled.

→ [Internals](#internals)

</details>

<details><summary>10. How do you pick the partition count?</summary>

From the needed consumer parallelism and throughput, accounting for a partition's price (descriptors, memory, rebalancing).

→ [Advanced theory](advanced.en.md#the-number-of-partitions)

</details>

<details><summary>11. Trick: `fetch.min.bytes` was raised and reading did not speed up. Why?</summary>

In the experiment the broker was fast and the data sat in the cache: the "wait for volume" trade-off matters on a slow network and with rare writes.

→ [Advanced theory](advanced.en.md#consumer-fetching)

</details>

<details><summary>12. How does the `kafka-consumer-perf-test.sh` result differ from the reading speed?</summary>

The overall speed includes the rebalance time (`rebalance.time.ms`); the reading speed is `fetch.MB.sec` and `fetch.nMsg.sec`.

→ [Advanced theory](advanced.en.md#measurement-tools)

</details>

## Cheat sheet

```text
batching   : linger.ms 5-50, batch.size / batch.num.messages; never 1 record per batch (35x slower)
compression: lz4 / zstd for hot paths, gzip only if CPU is free; stored compressed on the broker
defaults   : Java != librdkafka (idempotence, batch.size, max.in.flight) - check your client
measure    : repeat, interleave settings, best-of-N; kafka-producer-perf-test.sh / kafka-consumer-perf-test.sh
broker     : keep log.flush.* default, leave memory to the page cache, XFS, 100000+ file descriptors
```

- Measure repeatedly and in turn.
- Partitions are about parallelism, not about one client's speed.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Before: [09 · Monitoring and operations](../09-monitoring/expert.en.md)
- Next module: [11 · Security](../11-security/overview.en.md)

## Sources

- [Apache Kafka: Producer configs](https://kafka.apache.org/43/configuration/producer-configs/)
- [Apache Kafka: Consumer configs](https://kafka.apache.org/43/configuration/consumer-configs/)
- [Apache Kafka: Broker configs](https://kafka.apache.org/43/configuration/broker-configs/)
- [Apache Kafka: Hardware and OS](https://kafka.apache.org/43/operations/hardware-and-os/)
- [librdkafka: Configuration](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
