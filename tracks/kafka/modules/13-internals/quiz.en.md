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
updated: 2026-12-07
---

# Quiz: Internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does consuming a message delete?

- A) The index
- B) Nothing
- C) The message
- D) The segment

<details><summary>Answer</summary>

**B.** Retention is independent of reading.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `00000000000000002070.log` mean?

- A) It is 2070 bytes
- B) A partition number
- C) The segment starts at offset 2070
- D) It holds 2070 records

<details><summary>Answer</summary>

**C.** The base offset.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 At least how many data and index files does a segment have?

- A) 1
- B) 2
- C) 10
- D) 3

<details><summary>Answer</summary>

**D.** `.log`, `.index`, `.timeindex`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `retention.ms` passed yet records are readable. Why?

- A) The segment is not rolled or checked yet
- B) Retention is broken
- C) A consumer holds them
- D) A restart is needed

<details><summary>Answer</summary>

**A.** Deletion is per segment and periodic.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does compaction guarantee?

- A) Keys get sorted
- B) At least the latest value of a key survives
- C) Exactly one record per key always
- D) Offsets are renumbered

<details><summary>Answer</summary>

**B.** The active segment is not cleaned.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Who coordinates a group?

- A) ZooKeeper
- B) Any controller
- C) The leader of its `__consumer_offsets` partition
- D) The first consumer

<details><summary>Answer</summary>

**C.** Chosen by `group.id`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `delete_records` to offset 2500 do?

- A) Deletes record 2500
- B) Deletes the topic
- C) Compacts keys
- D) Raises the log start to 2500

<details><summary>Answer</summary>

**D.** The lower read bound.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Where does a broker learn of a new topic?

- A) From the metadata log
- B) From ZooKeeper
- C) From a producer
- D) From `__consumer_offsets`

<details><summary>Answer</summary>

**A.** In KRaft metadata is a log.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why does TLS raise broker CPU load?

- A) Offsets grow
- B) Encryption is needed and zero-copy is impossible
- C) TLS doubles partitions
- D) The page cache is disabled

<details><summary>Answer</summary>

**B.** Data passes through process memory.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A replica returns with an extra tail after a leader change. What helps truncate it?

- A) The partition number
- B) The batch size
- C) Leader epoch
- D) The time index

<details><summary>Answer</summary>

**C.** Epochs locate the divergence.
→ [Expert theory](expert.en.md)

</details>
