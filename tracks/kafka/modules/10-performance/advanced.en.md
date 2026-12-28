---
title: "Performance: advanced"
lang: en
track: kafka
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md) (the same setup). The code was run on Apache Kafka 4.3.1 with `confluent-kafka` 2.16.2.

## Compression

A producer compresses a **whole batch**; the broker checks it (decompressing) but **stores it compressed** and serves it to consumers compressed too (documentation). `gzip`, `snappy`, `lz4` and `zstd` are supported. Experiment: 50,000 records of 1 KB, a mix of repeated text and random values:
```python
N = 50_000
raw = N * 1000
codecs = ("none", "gzip", "snappy", "lz4", "zstd")
for codec in codecs:
    fresh(f"perf-{codec}", 3)
seconds = compare(lambda cfg: send(f"perf-{cfg['compression.type']}", N, **cfg, **{"linger.ms": 20})[0],
                  {c: {"compression.type": c} for c in codecs}, reps=3)
for codec in codecs:
    stored = topic_bytes(f"perf-{codec}") / 3                  # three runs wrote into each topic
    print(f"{codec:<7} {rate(N, seconds[codec]):<26} stored {stored / 1e6:5.1f} MB  ({stored / raw:.0%} of the {raw / 1e6:.0f} MB sent)")
```

```text
none    312,386 msg/s = 312 MB/s   stored  50.5 MB  (101% of the 50 MB sent)
gzip    54,511 msg/s = 55 MB/s     stored  14.3 MB  (29% of the 50 MB sent)
snappy  303,029 msg/s = 303 MB/s   stored  24.1 MB  (48% of the 50 MB sent)
lz4     428,410 msg/s = 428 MB/s   stored  22.7 MB  (45% of the 50 MB sent)
zstd    205,083 msg/s = 205 MB/s   stored  12.9 MB  (26% of the 50 MB sent)
```

- **Size on disk** is a stable result: gzip and zstd left 29 and 26 %, lz4 and snappy 45 and 48 %; without compression the disk holds slightly more than was sent (framing fields).
- **The CPU price**: gzip was five times slower than no compression (55 against 312k records/s) in every run; zstd is clearly faster than gzip and compresses better than lz4, and lz4 and snappy barely slow the producer. The speeds of the other codecs fluctuated between runs.
- The effect depends on the data: on already compressed or random data there is no gain, on repetitive JSON it is large.
- The level is set by `compression.level` (librdkafka) and `compression.gzip.level`, `compression.lz4.level`, `compression.zstd.level` (Java, defaults −1 / 9 / 3).
- Broker-side compression (`compression.type` of the topic or broker) defaults to `producer`: the producer's codec is kept. If the topic's codec differs, the broker repacks batches and spends CPU.

## The number of partitions

Experiment: the same records into topics with 1, 3 and 12 partitions:
```python
N = 100_000
for parts in (1, 3, 12):
    fresh(f"perf-p{parts}", parts)
seconds = compare(lambda cfg: send(f"perf-p{cfg['parts']}", N, **{"linger.ms": 20})[0],
                  {parts: {"parts": parts} for parts in (1, 3, 12)})
for parts, s in seconds.items():
    print(f"{parts:>2} partitions  {rate(N, s)}")
```

```text
 1 partitions  425,999 msg/s = 426 MB/s
 3 partitions  375,550 msg/s = 376 MB/s
12 partitions  386,480 msg/s = 386 MB/s
```

Partitions did not speed writing up: the Python client and a single local broker are not limited by them. That does not mean partitions are useless: they give consumers **parallelism** (one partition, one consumer of a group, [module 03](../03-consumers-and-groups/basics.en.md)) and spread the load over brokers and disks in a cluster. Each partition costs file descriptors and broker memory (per the documentation, at least two `mmap` areas per partition), so the partition count is not raised without need.

## Consumer fetching

Experiment: reading 190,000 records with different fetch settings (interleaved, best of five):
```python
def consume(topic, n, **config):
    c = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": f"g-{time.time_ns()}", "auto.offset.reset": "earliest",
                  "enable.auto.commit": False, **config})
    c.subscribe([topic])
    got, start, idle = 0, None, 0
    while got < n and idle < 30:
        batch = c.consume(500, timeout=1.0)
        if not batch:
            idle += 1                                       # the group join can take a few seconds
            continue
        if start is None:
            start = time.perf_counter()                     # skip the join and the first fetch
        got += sum(1 for m in batch if not m.error())
    seconds = time.perf_counter() - start
    c.close()
    return got, seconds

fresh("perf-read", 3)
send("perf-read", 200_000, **{"linger.ms": 20})
configs = {"defaults": {},
           "fetch.min.bytes=1 MB": {"fetch.min.bytes": 1_000_000},
           "fetch.min.bytes=1 MB, wait 100 ms": {"fetch.min.bytes": 1_000_000, "fetch.wait.max.ms": 100},
           "max.partition.fetch.bytes=64 KB": {"max.partition.fetch.bytes": 65_536}}
for label, seconds in compare(lambda cfg: consume("perf-read", 190_000, **cfg)[1], configs).items():
    print(f"{label:<36} {rate(190_000, seconds)}")
```

```text
defaults                             793,084 msg/s = 793 MB/s
fetch.min.bytes=1 MB                 830,156 msg/s = 830 MB/s
fetch.min.bytes=1 MB, wait 100 ms    840,117 msg/s = 840 MB/s
max.partition.fetch.bytes=64 KB      784,225 msg/s = 784 MB/s
```

All four settings are within noise: reading is faster than writing (≈800k records/s), the data sits in the broker's page cache and arrives over a local network. `fetch.min.bytes` and `fetch.wait.max.ms` (in Java `fetch.max.wait.ms`) control the same trade-off as `linger.ms`: the broker waits for a volume to accumulate at the price of latency; they matter on a slow network and with rare writes. The librdkafka defaults: `fetch.min.bytes` 1, `fetch.wait.max.ms` 500, `fetch.message.max.bytes` (alias `max.partition.fetch.bytes`) 1 MiB.

## Measurement tools

The image has `kafka-producer-perf-test.sh` and `kafka-consumer-perf-test.sh`: they run on Java and load the broker harder than a Python client:
```python
out = kafka("kafka-producer-perf-test.sh", "--topic", "perf", "--num-records", "200000", "--record-size", "1000",
            "--throughput", "-1", "--producer-props", "bootstrap.servers=localhost:9092", "linger.ms=20")
print(out.splitlines()[-1])
print(kafka("kafka-consumer-perf-test.sh", "--topic", "perf", "--messages", "200000", "--group", "perf-tool").splitlines()[-2:])
```

```text
200000 records sent, 131752.305665 records/sec (125.65 MB/sec), 150.51 ms avg latency, 269.00 ms max latency, 152 ms 50th, 174 ms 95th, 184 ms 99th, 186 ms 99.9th.
['start.time, end.time, data.consumed.in.MB, MB.sec, data.consumed.in.nMsg, nMsg.sec, rebalance.time.ms, fetch.time.ms, fetch.MB.sec, fetch.nMsg.sec', '2026-12-02 13:41:48:621, 2026-12-02 13:41:52:417, 190.7959, 50.2624, 200064, 52703.8988, 3309, 487, 391.7780, 410809.0349']
```

The producer: 131k records/s and an average latency of 150 ms (it includes waiting for the batch). The consumer prints two pairs of numbers: the overall speed, which includes the rebalance (3309 ms), and the reading speed after it — `fetch.MB.sec` 392 MB/s, `fetch.nMsg.sec` 410k records/s. The second pair is the one to compare.

## The broker: threads, disk, memory

The defaults most often touched (documentation 4.3): `num.network.threads` 3 (per listener), `num.io.threads` 8, `num.replica.fetchers` 1. Do not tune `log.flush.*`: the documentation advises the defaults, under which Kafka does not call `fsync` itself and relies on replication and the OS. The broker reads from disk through the OS page cache, so free memory matters as much as the JVM heap. Request and network thread idle time below 0.3 ([module 09](../09-monitoring/advanced.en.md#broker-metrics-over-jmx)) points to a shortage of threads.

## Best practices

- Measure on the target hardware, repeat the measurements, compare in turn.
- Switch batching on (`linger.ms` 5–50) and use `lz4` or `zstd` compression for large similar records.
- Do not carry defaults between clients: Java and librdkafka differ.
- Choose the partition count from consumer parallelism and throughput, not "with a reserve".
- Broker memory goes to the heap and to the page cache; fast disks, the XFS file system (documentation).
- Monitor thread idle time, request latencies and lag ([module 09](../09-monitoring/basics.en.md)).

## Common mistakes

- ❌ Deriving broker speed from a Python client's speed → ✅ Java load tools or several clients.
- ❌ `compression.type=gzip` on a hot path without measuring → ✅ lz4 or zstd, measure the CPU.
- ❌ Expecting partitions to help a single consumer → ✅ partitions give parallelism only with several consumers.
- ❌ Fine-tuning `fetch.*` without measurements → ✅ the defaults are fine until a measurement says otherwise.
- ❌ Changing `log.flush.*` → ✅ keep the defaults.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [04 · Topics, retention and compaction](../04-topics-and-retention/basics.en.md) — segments and size on disk
- Next module: [11 · Security](../11-security/overview.en.md)

## Sources

- [Apache Kafka: Producer configs](https://kafka.apache.org/43/configuration/producer-configs/)
- [Apache Kafka: Consumer configs](https://kafka.apache.org/43/configuration/consumer-configs/)
- [Apache Kafka: Hardware and OS](https://kafka.apache.org/43/operations/hardware-and-os/)
- [Apache Kafka: Design (efficiency)](https://kafka.apache.org/43/design/design/)
