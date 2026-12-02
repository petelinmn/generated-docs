---
title: "Exercises: Kafka performance"
lang: en
track: kafka
kind: module
doc: exercises
slug: 10-performance
part: 3
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Exercises: Kafka performance

🌐 [Русский](exercises.ru.md) · **English**

> Work on a disposable broker (`docker run -d --name kafka -p 9092:9092 apache/kafka:4.3.1`); the setup with helpers is in the [basics](basics.en.md#how-the-code-was-verified). Your numbers will differ: compare **ratios**.

## 1. 🟢 The price of no batching

**Task:** send 50,000 records of 1 KB with the defaults and with `batch.num.messages=1`, `linger.ms=0`. Compare the speed.

**Expected output:** without batching there are an order of magnitude fewer records per second (8k against 295k in the check).

<details><summary>Hint</summary>

Run both settings in turn several times and take the best result.

</details>

<details><summary>Solution</summary>

See the code in the [basics](basics.en.md#batching).

</details>

## 2. 🟢 Latency and `linger.ms`

**Task:** measure the delivery latency of a single record at `linger.ms=0` and `linger.ms=500`.

**Expected output:** at 500 ms about half a second; at 0 a few or tens of milliseconds.

<details><summary>Hint</summary>

Wait for the delivery report in a `poll` loop and measure the time from `produce`.

</details>

<details><summary>Solution</summary>

See the `latencies` function in the [basics](basics.en.md#latency-against-throughput).

</details>

## 3. 🟡 Compression

**Task:** write the same 50,000 records to five topics with the codecs `none`, `gzip`, `snappy`, `lz4`, `zstd` and compare the size on disk (`kafka-log-dirs.sh`) and the speed.

**Expected output:** gzip and zstd take about a quarter of the original volume, lz4 and snappy about half; gzip is the slowest.

<details><summary>Hint</summary>

A topic's size is the sum of the partitions' `size` in the `kafka-log-dirs.sh --describe` output; the data must be partly repetitive.

</details>

<details><summary>Solution</summary>

See the code in the [advanced theory](advanced.en.md#compression).

</details>

## 4. 🟡 Measurement tools

**Task:** run `kafka-producer-perf-test.sh` and `kafka-consumer-perf-test.sh` on 200,000 records and compare with your client.

**Expected output:** a comparable order of speed; for the consumer the overall speed is below the reading speed because of the rebalance time.

<details><summary>Hint</summary>

For the consumer look at `fetch.MB.sec` and `fetch.nMsg.sec`.

</details>

<details><summary>Solution</summary>

See the code in the [advanced theory](advanced.en.md#measurement-tools).

</details>

## 5. 🔴 What the measurement did not show

**Task:** repeat the partition-count comparison (1, 3, 12) and explain why there is no difference. Propose how to check the effect of partitions honestly.

**Expected output:** a difference within noise; the explanation is a bottleneck in the client, not the broker.

<details><summary>Hint</summary>

Try several producers in parallel or the Java tool.

</details>

<details><summary>Solution</summary>

Run several producer processes (or several `kafka-producer-perf-test.sh` instances at once) and compare the total speed for 1 and 12 partitions; on a multi-broker cluster partitions also spread the load.

</details>
