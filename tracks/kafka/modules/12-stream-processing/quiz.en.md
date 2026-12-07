---
title: "Quiz: Stream processing"
lang: en
track: kafka
kind: module
doc: quiz
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Quiz: Stream processing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is Kafka Streams?

- A) A connector
- B) A library inside your application
- C) A separate cluster
- D) Part of the broker

<details><summary>Answer</summary>

**B.** Brokers just store topics.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does a compacted topic keep?

- A) The first value per key
- B) Aggregates
- C) At least the latest value per key
- D) Only the last 7 days

<details><summary>Answer</summary>

**C.** It is the basis of a table.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The WordCount output is:

- A) One final report
- B) A copy of the input
- C) A SQL table in a database
- D) A stream of count updates

<details><summary>Answer</summary>

**D.** Processing is continuous.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Window 10 s, grace 5 s, stream time 1031. An event stamped 1018:

- A) Is dropped
- B) Is counted
- C) Opens a new window
- D) Raises an error

<details><summary>Answer</summary>

**A.** Window [1010,1020) closed at 1025.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Size 10 s, advance 5 s. How many windows hold one event?

- A) 10
- B) 2
- C) 1
- D) 5

<details><summary>Answer</summary>

**B.** size / advance.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why does `groupBy` create a repartition topic?

- A) Because of windows
- B) For compression
- C) The key changed
- D) For a backup

<details><summary>Answer</summary>

**C.** Records of one key must share a partition.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Join topics with 6 and 3 partitions by key. What is needed?

- A) Nothing
- B) Raise retention
- C) Enable transactions
- D) Repartition one of them

<details><summary>Answer</summary>

**D.** Co-partitioning is required.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 4 partitions, 6 single-thread instances, one sub-topology:

- A) Two sit idle
- B) All work
- C) Startup fails
- D) Partitions split into 6

<details><summary>Answer</summary>

**A.** There are four tasks.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What happens when `application.id` changes?

- A) Offsets are kept
- B) The application starts as a new one
- C) Only a log name
- D) State is carried over

<details><summary>Answer</summary>

**B.** A different group and internal topics.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A `read_uncommitted` reader of the output under `exactly_once_v2`:

- A) Sees nothing
- B) Gets an error
- C) May see aborted records
- D) Sees everything exactly once

<details><summary>Answer</summary>

**C.** `read_committed` is needed.
→ [Expert theory](expert.en.md)

</details>
