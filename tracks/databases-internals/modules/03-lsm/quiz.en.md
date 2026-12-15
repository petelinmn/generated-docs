---
title: "Quiz: lSM trees"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
status: draft
updated: 2026-12-15
---

# Quiz: lSM trees

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is an SSTable?

- A) a mutable in-memory table
- B) a transaction log
- C) an immutable sorted file
- D) a table index

<details><summary>Answer</summary>

**C.** Created by flushing a memtable.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does an LSM delete a key?

- A) writes a tombstone
- B) erases it from the file at once
- C) rebuilds the table
- D) deletes the memtable

<details><summary>Answer</summary>

**A.** Files are immutable.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 In what order is data read?

- A) old to new
- B) random
- C) memtable only
- D) new to old

<details><summary>Answer</summary>

**D.** The new version shadows the old.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Does a Bloom filter have false negatives?

- A) yes, often
- B) no
- C) only on overflow
- D) only for numbers

<details><summary>Answer</summary>

**B.** Measured: 0.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What false positive rate at 10 bits per key?

- A) about 15%
- B) about 0.8%
- C) about 0.04%
- D) 0%

<details><summary>Answer</summary>

**B.** Measured 0.83%.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which compaction policy writes more but keeps fewer files?

- A) size-tiered
- B) FIFO
- C) no merging
- D) leveling

<details><summary>Answer</summary>

**D.** 8.5–12.3 against 3.6–4.7.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Does a Bloom filter help a range query?

- A) no
- B) yes, always
- C) only with LIMIT
- D) only in leveling

<details><summary>Answer</summary>

**A.** It is about an exact key.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many table searches did a thousand missing-key lookups take with filters?

- A) 20000
- B) 1000
- C) 180
- D) 0

<details><summary>Answer</summary>

**C.** Without filters — 20000.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why can't a tombstone be dropped when merging two top tables?

- A) it takes little space
- B) lower tables may hold the value
- C) the Bloom filter forbids it
- D) the key is still in the memtable

<details><summary>Answer</summary>

**B.** Otherwise the value "resurrects".
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What is a write stall?

- A) a disk write error
- B) a log failure
- C) a write stop when compaction lags
- D) a memtable flush

<details><summary>Answer</summary>

**C.** Too many level-0 files.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does the RUM conjecture state?

- A) read, update and memory cannot be minimized at once
- B) LSM is always faster than a B-tree
- C) Bloom filters are not needed
- D) compaction can be skipped

<details><summary>Answer</summary>

**A.** Improving two worsens the third.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What is `gc_grace_seconds` in Cassandra for?

- A) to compress data
- B) to speed up reads
- C) to encrypt tombstones
- D) to let replicas receive the tombstone before it is removed

<details><summary>Answer</summary>

**D.** Otherwise the deleted value resurrects.
→ [Expert](expert.en.md)

</details>
