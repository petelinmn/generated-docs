---
title: "Quiz: the toy database"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 15-toy-database
part: 3
tags: [write-ahead-log, memtable, sstable, lsm-tree, crash-recovery, compaction, tombstone, fsync, crc32, key-value-store]
status: draft
updated: 2026-12-15
---

# Quiz: the toy database

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is written to the log before it is applied to memory?

- A) nothing
- B) a header (length and CRC32) and content
- C) only the key
- D) only a hash

<details><summary>Answer</summary>

**B.** And `fsync`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happened to the key `last` after the torn sixth record?

- A) it stayed
- B) it stayed with an old value
- C) it is gone: the record was incomplete and unacknowledged
- D) it damaged the others

<details><summary>Answer</summary>

**C.** `k0…k4` remained. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is `from + to` after the torn third batch?

- A) 100
- B) 0
- C) 70
- D) 30

<details><summary>Answer</summary>

**A.** The second batch's version is visible: 70/30. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What did recovery do on a corrupted byte of the first record?

- A) fixed the byte
- B) skipped the record and went on
- C) reported an error and crashed
- D) stopped there and discarded everything after

<details><summary>Answer</summary>

**D.** No keys remained. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How is a new table published at a flush?

- A) writing straight to the file
- B) a temporary file, `fsync`, `os.replace`
- C) copying the log
- D) through a database

<details><summary>Answer</summary>

**B.** A reader never sees a partial table. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `get('user1')` return after the delete if the value is in an older table?

- A) the old value
- B) an error
- C) `v1`
- D) `None`: the tombstone hides the value

<details><summary>Answer</summary>

**D.** The search goes from newest to oldest. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many entries remained after compacting three tables with 9 entries?

- A) 6
- B) 9
- C) 3
- D) 7

<details><summary>Answer</summary>

**A.** Overwritten values and the tombstone were dropped. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is a failure between `os.replace` and resetting the log safe?

- A) the log is not needed
- B) the table is immutable
- C) replay is idempotent
- D) the OS will fix it

<details><summary>Answer</summary>

**C.** The same values are applied again. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does the database answer after a "crash" with two tables and a log, for `k0` deleted by a tombstone?

- A) the value 0
- B) `None`
- C) an error
- D) the value from the table

<details><summary>Answer</summary>

**B.** The log was replayed into the memtable. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why is "add 1" not suitable as an operation of the simple `ToyDB` log?

- A) slow
- B) long
- C) no type
- D) not idempotent: a replay doubles the effect

<details><summary>Answer</summary>

**D.** Real logs store the LSN. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does `fsync` guarantee and what does this environment not guarantee?

- A) delivery to the device; a real power failure was not tested
- B) nothing
- C) encryption
- D) batch atomicity

<details><summary>Answer</summary>

**A.** The experiments imitate failure by truncation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What is needed after `os.replace` of a new file to keep the name safe?

- A) nothing
- B) delete the log
- C) a directory `fsync`
- D) rename again

<details><summary>Answer</summary>

**C.** `ToyDB` does not do this. ⚠️ From OS documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
