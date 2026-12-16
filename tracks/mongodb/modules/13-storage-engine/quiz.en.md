---
title: "Quiz: the storage engine"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
status: draft
updated: 2026-12-16
---

# Quiz: the storage engine

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The default engine?

- A) WiredTiger
- B) InnoDB
- C) MyISAM
- D) RocksDB

<details><summary>Answer</summary>

**A.** Since 3.2.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What compresses by default?

- A) zip
- B) snappy
- C) nothing
- D) gzip

<details><summary>Answer</summary>

**B.** A balance of speed and size.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the journal give?

- A) Replication
- B) Encryption
- C) Recovery after a crash
- D) Indexes

<details><summary>Answer</summary>

**C.** On top of the checkpoint.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is `storageSize`?

- A) Cache size
- B) The number of documents
- C) Server RAM
- D) Disk used

<details><summary>Answer</summary>

**D.** With compression.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How often are checkpoints?

- A) Every 60 seconds
- B) After every write
- C) Once a day
- D) Never

<details><summary>Answer</summary>

**A.** By default.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 The cache size with 9 GB of RAM?

- A) 256 MB
- B) 4 GB
- C) 9 GB
- D) 1 GB

<details><summary>Answer</summary>

**B.** Half of 8.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why did the disk not shrink after deletion?

- A) The data was not deleted
- B) A restart is always needed
- C) Blocks are reused
- D) An error

<details><summary>Answer</summary>

**C.** Use compact if needed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a "dirty" page mean?

- A) Corrupted
- B) Encrypted
- C) Deleted
- D) Changed in the cache, not yet written

<details><summary>Answer</summary>

**D.** It waits for a checkpoint.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens at 95% of the cache?

- A) Application threads take part in eviction
- B) The server crashes
- C) Indexes are deleted
- D) Nothing

<details><summary>Answer</summary>

**A.** Latencies grow.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is a long transaction harmful?

- A) It is not
- B) It keeps old versions in the cache
- C) It raises compression
- D) It switches the journal off

<details><summary>Answer</summary>

**B.** Pressure on the cache.
→ [Expert](expert.en.md)

</details>
