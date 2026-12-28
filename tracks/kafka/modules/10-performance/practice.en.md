---
title: "Practicum: performance"
lang: en
track: kafka
kind: module
doc: practice
slug: 10-performance
part: 2
tags: [kafka, performance, batching, linger, throughput, latency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Practicum: performance

🌐 [Русский](practice.ru.md) · **English**

Kafka load tools: how batching, `linger.ms`, compression and `acks` affect throughput and latency. The numbers depend on the machine, compare the ratios. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker is required. The broker runs in its own container `kafka-practice` with no published ports, and all commands use the tools inside it, so neither Kafka nor any library has to be installed.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name kafka-practice apache/kafka:4.3.1 > /dev/null
k() { docker exec -i kafka-practice /opt/kafka/bin/"$@"; }      # run a Kafka tool inside the container
B='--bootstrap-server localhost:9092'
until k kafka-topics.sh $B --list > /dev/null 2>&1; do sleep 2; done; echo "broker is ready" 
```

```text
broker is ready
```

## Part 1. The producer: batches and linger

```bash
k kafka-topics.sh $B --create --topic perf --partitions 3
P() { n=$1; shift; k kafka-producer-perf-test.sh --topic perf --num-records $n --record-size 1000 --throughput -1 --command-property bootstrap.servers=localhost:9092 "$@" | tail -1 | cut -d, -f1-4; }
P 100000
P 100000 linger.ms=50 batch.size=131072
P 10000 batch.size=0                 # one record per request
```

```text
Created topic perf.
100000 records sent, 29717.682021 records/sec (28.34 MB/sec), 766.99 ms avg latency, 1032.00 ms max latency
100000 records sent, 72780.203785 records/sec (69.41 MB/sec), 80.08 ms avg latency, 476.00 ms max latency
10000 records sent, 3739.715782 records/sec (3.57 MB/sec), 1057.36 ms avg latency, 1994.00 ms max latency
```

## Part 2. acks and compression

```bash
P 100000 acks=1
P 100000 acks=all
P 100000 compression.type=lz4
```

```text
100000 records sent, 42390.843578 records/sec (40.43 MB/sec), 467.55 ms avg latency, 712.00 ms max latency
100000 records sent, 45454.545455 records/sec (43.35 MB/sec), 397.71 ms avg latency, 553.00 ms max latency
100000 records sent, 39261.876718 records/sec (37.44 MB/sec), 427.73 ms avg latency, 638.00 ms max latency
```

## Part 3. Latency at a fixed load

```bash
k kafka-producer-perf-test.sh --topic perf --num-records 5000 --record-size 1000 --throughput 1000 --command-property bootstrap.servers=localhost:9092 linger.ms=0 | tail -1
k kafka-producer-perf-test.sh --topic perf --num-records 5000 --record-size 1000 --throughput 1000 --command-property bootstrap.servers=localhost:9092 linger.ms=500 | tail -1
```

```text
5000 records sent, 996.412914 records/sec (0.95 MB/sec), 3.66 ms avg latency, 518.00 ms max latency, 1 ms 50th, 22 ms 95th, 31 ms 99th, 37 ms 99.9th.
5000 records sent, 991.473329 records/sec (0.95 MB/sec), 12.83 ms avg latency, 524.00 ms max latency, 12 ms 50th, 25 ms 95th, 33 ms 99th, 39 ms 99.9th.
```

**Check:** at a constant load `linger.ms=500` raises latency by roughly the time spent waiting for a batch.

## Part 4. The consumer

```bash
k kafka-consumer-perf-test.sh $B --topic perf --num-records 100000 2>/dev/null | tail -2
```

```text
start.time, end.time, data.consumed.in.MB, MB.sec, data.consumed.in.nMsg, nMsg.sec, rebalance.time.ms, fetch.time.ms, fetch.MB.sec, fetch.nMsg.sec
2026-12-28 18:47:40:373, 2026-12-28 18:47:45:927, 95.6573, 17.2231, 100304, 18059.7767, 4921, 633, 151.1175, 158458.1359
```

## Cleaning up

```bash
docker rm -f -v kafka-practice
```

```text
kafka-practice
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
