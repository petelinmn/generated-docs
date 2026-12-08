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
updated: 2026-12-08
---

# Quiz: Stream processing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which is stateless processing?

- A) An hourly window
- B) Filtering by order total
- C) Counting a customer's orders
- D) A join with a table

<details><summary>Answer</summary>

**B.** The others remember the past.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is Kafka Streams?

- A) Part of the broker
- B) A connector
- C) A library inside your application
- D) A separate cluster

<details><summary>Answer</summary>

**C.** Brokers just store topics.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does a compacted topic keep?

- A) Only the last 7 days
- B) The first value per key
- C) Aggregates
- D) At least the latest value per key

<details><summary>Answer</summary>

**D.** It is the basis of a table.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The WordCount output is:

- A) A stream of count updates
- B) One final report
- C) A copy of the input
- D) A SQL table in a database

<details><summary>Answer</summary>

**A.** Processing is continuous.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Window 10 s, grace 5 s, stream time 1031. An event stamped 1018:

- A) Raises an error
- B) Is dropped
- C) Is counted
- D) Opens a new window

<details><summary>Answer</summary>

**B.** Window [1010,1020) closed at 1025.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Size 10 s, advance 5 s. How many windows hold one event?

- A) 5
- B) 10
- C) 2
- D) 1

<details><summary>Answer</summary>

**C.** size / advance.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why does `groupBy` create a repartition topic?

- A) For a backup
- B) Because of windows
- C) For compression
- D) The key changed

<details><summary>Answer</summary>

**D.** Records of one key must share a partition.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Join topics with 6 and 3 partitions by key. What is needed?

- A) Repartition one of them
- B) Nothing
- C) Raise retention
- D) Enable transactions

<details><summary>Answer</summary>

**A.** Co-partitioning is required.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 4 partitions, 6 single-thread instances, one sub-topology:

- A) Partitions split into 6
- B) Two sit idle
- C) All work
- D) Startup fails

<details><summary>Answer</summary>

**B.** There are four tasks.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens when `application.id` changes?

- A) State is carried over
- B) Offsets are kept
- C) The application starts as a new one
- D) Only a log name

<details><summary>Answer</summary>

**C.** A different group and internal topics.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A `read_uncommitted` reader of the output under `exactly_once_v2`:

- A) Sees everything exactly once
- B) Sees nothing
- C) Gets an error
- D) May see aborted records

<details><summary>Answer</summary>

**D.** `read_committed` is needed.
→ [Expert theory](expert.en.md)

</details>
