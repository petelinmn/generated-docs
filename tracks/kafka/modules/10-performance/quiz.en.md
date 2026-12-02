---
title: "Quiz: Kafka performance"
lang: en
track: kafka
kind: module
doc: quiz
slug: 10-performance
part: 3
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Quiz: Kafka performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a producer batch?

- A) A copy of a record on a follower
- B) A group of records of one partition sent in one request
- C) A single record
- D) A set of a topic's partitions

<details><summary>Answer</summary>

**B.** A batch is the unit of compression, log writes and replication.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `linger.ms` do?

- A) Limits the record size
- B) Switches compression on
- C) Makes the producer wait for a batch: higher throughput, higher latency
- D) Sets the retention of records

<details><summary>Answer</summary>

**C.** It pays latency for big batches.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happened to speed with one record per batch?

- A) It doubled
- B) It did not change
- C) It grew 35 times
- D) It fell about 35 times

<details><summary>Answer</summary>

**D.** Every record pays for a request of its own.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does the broker store when the producer compresses?

- A) The compressed batch as it is
- B) Decompressed records
- C) Only checksums
- D) An uncompressed copy

<details><summary>Answer</summary>

**A.** The broker checks the batch but stores and serves it compressed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Which codec left the least on disk in the experiment?

- A) None
- B) `zstd` (26 %)
- C) `snappy` (48 %)
- D) `lz4` (45 %)

<details><summary>Answer</summary>

**B.** gzip gave 29 %, zstd 26 %; lz4 and snappy compress less.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What did the experiment show about `gzip` on the producer?

- A) It did not compress the data
- B) It broke the order of records
- C) It compressed well but slowed writing several times
- D) It sped writing up

<details><summary>Answer</summary>

**C.** 55 against 312k records/s without compression.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How does the default `batch.size` in librdkafka differ from the Java client?

- A) They are the same
- B) It is 16 bytes
- C) librdkafka has none
- D) It is 1000000 bytes, in Java 16384

<details><summary>Answer</summary>

**D.** So the advice "raise batch.size from 16 KB" makes no sense for librdkafka.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What did different partition counts (1, 3, 12) show for writing with one Python client?

- A) No difference within noise: the bottleneck was the client
- B) Speed grew proportionally
- C) Speed fell
- D) Writing stopped

<details><summary>Answer</summary>

**A.** Partitions give consumer parallelism, not a speed-up of one client.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What are `fetch.min.bytes` and `fetch.wait.max.ms` for?

- A) They enable compression
- B) The broker waits for a volume to accumulate, at the price of latency
- C) They limit the record size
- D) They set retention

<details><summary>Answer</summary>

**B.** It is the same trade-off as `linger.ms`, on the consumer side.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 A single run gave 300k records/s. What is wrong with "the broker sustains 300k"?

- A) A broker's speed always equals the client's
- B) 300 thousand is Kafka's maximum
- C) One run is noisy and the limit may be in the client
- D) Nothing, one measurement is enough

<details><summary>Answer</summary>

**C.** You need repeats, interleaved settings and a Java load tool.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 When does zero-copy (`sendfile`) not work?

- A) With compression enabled
- B) With `acks=all`
- C) Never
- D) With TLS enabled

<details><summary>Answer</summary>

**D.** Encrypted data cannot go from the cache to the socket without CPU processing.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is `log.flush.*` not tuned?

- A) The documentation advises the defaults: durability comes from replication and the OS flushes to disk
- B) These settings were removed
- C) They disable replication
- D) They work only with ZooKeeper

<details><summary>Answer</summary>

**A.** A forced `fsync` lowers throughput and does not replace replication.
→ [Expert theory](expert.en.md)

</details>
