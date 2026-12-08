---
title: "Quiz: Internals"
lang: en
track: kafka
kind: module
doc: quiz
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Quiz: Internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does a broker append new records?

- A) To a random file
- B) To the active segment
- C) To the first segment
- D) To the index

<details><summary>Answer</summary>

**B.** The log grows at its end.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does consuming a message delete?

- A) The segment
- B) The index
- C) Nothing
- D) The message

<details><summary>Answer</summary>

**C.** Retention is independent of reading.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `00000000000000002070.log` mean?

- A) It holds 2070 records
- B) It is 2070 bytes
- C) A partition number
- D) The segment starts at offset 2070

<details><summary>Answer</summary>

**D.** The base offset.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 At least how many data and index files does a segment have?

- A) 3
- B) 1
- C) 2
- D) 10

<details><summary>Answer</summary>

**A.** `.log`, `.index`, `.timeindex`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `retention.ms` passed yet records are readable. Why?

- A) A restart is needed
- B) The segment is not rolled or checked yet
- C) Retention is broken
- D) A consumer holds them

<details><summary>Answer</summary>

**B.** Deletion is per segment and periodic.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does compaction guarantee?

- A) Offsets are renumbered
- B) Keys get sorted
- C) At least the latest value of a key survives
- D) Exactly one record per key always

<details><summary>Answer</summary>

**C.** The active segment is not cleaned.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Who coordinates a group?

- A) The first consumer
- B) ZooKeeper
- C) Any controller
- D) The leader of its `__consumer_offsets` partition

<details><summary>Answer</summary>

**D.** Chosen by `group.id`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `delete_records` to offset 2500 do?

- A) Raises the log start to 2500
- B) Deletes record 2500
- C) Deletes the topic
- D) Compacts keys

<details><summary>Answer</summary>

**A.** The lower read bound.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Where does a broker learn of a new topic?

- A) From `__consumer_offsets`
- B) From the metadata log
- C) From ZooKeeper
- D) From a producer

<details><summary>Answer</summary>

**B.** In KRaft metadata is a log.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does TLS raise broker CPU load?

- A) The page cache is disabled
- B) Offsets grow
- C) Encryption is needed and zero-copy is impossible
- D) TLS doubles partitions

<details><summary>Answer</summary>

**C.** Data passes through process memory.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A replica returns with an extra tail after a leader change. What helps truncate it?

- A) The time index
- B) The partition number
- C) The batch size
- D) Leader epoch

<details><summary>Answer</summary>

**D.** Epochs locate the divergence.
→ [Expert theory](expert.en.md)

</details>
