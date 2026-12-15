---
title: "Quiz: mVCC"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
status: draft
updated: 2026-12-15
---

# Quiz: mVCC

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a row version hold in the MVCC model?

- A) only the value
- B) a page number
- C) the creating and deleting transactions and the value
- D) only a timestamp

<details><summary>Answer</summary>

**C.** A version is `(xmin, xmax, value)`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What will a reader that started before the writer's commit see after that commit?

- A) the old value: the snapshot is fixed
- B) the new value
- C) an error
- D) NULL

<details><summary>Answer</summary>

**A.** The reader sees 100, a newcomer 90. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `DELETE` do to a version on a PostgreSQL page?

- A) erases it
- B) moves it to another page
- C) zeroes it
- D) sets `t_xmax`, the version stays

<details><summary>Answer</summary>

**D.** Physically the version stays until `VACUUM`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the second session get at `READ COMMITTED` when it updates a row already changed by an uncommitted session?

- A) an immediate error
- B) a wait, then applying to the new version (85)
- C) a lost update
- D) a deadlock

<details><summary>Answer</summary>

**B.** It waits, re-checks and applies the change: 85. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did the file size not shrink after `VACUUM`?

- A) `VACUUM` does not work
- B) the space stays with the table for reuse and is not returned to the OS
- C) not all versions were removed
- D) the file is protected

<details><summary>Answer</summary>

**B.** The size 5520 kB persisted and the repeated update fit into it. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why did `VACUUM` leave 20,000 dead versions?

- A) the table is too large
- B) `VACUUM FULL` is needed
- C) the versions are not dead
- D) an open `REPEATABLE READ` transaction may still see them

<details><summary>Answer</summary>

**D.** The oldest snapshot holds the cleanup horizon. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which update can be HOT?

- A) of an unindexed column when the page has room
- B) of a primary key column
- C) any
- D) only `DELETE`

<details><summary>Answer</summary>

**A.** Verified: 40 of 40 for the unindexed one, 0 of 40 for the indexed. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `age(datfrozenxid)` show?

- A) the age of the database in days
- B) the number of tables
- C) the number of transactions since the point up to which everything is frozen
- D) the log size

<details><summary>Answer</summary>

**C.** Autovacuum is triggered by `autovacuum_freeze_max_age` (200,000,000). See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How does SQLite's WAL mode work for a reader?

- A) the reader blocks the writer
- B) the reader sees the database as of its start and does not block the writer
- C) the reader sees new writes at once
- D) reading is impossible

<details><summary>Answer</summary>

**B.** The reader saw 0 after the write of 1. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why does the second writer at `REPEATABLE READ` get an error instead of waiting and applying?

- A) it is faster
- B) it does not see the lock
- C) the error is random
- D) its snapshot does not see the new version, and the change cannot be applied without losing the other

<details><summary>Answer</summary>

**D.** Re-checking `WHERE` is possible only at `READ COMMITTED`. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Where does InnoDB keep old row versions?

- A) in the undo log, the table holds the latest version
- B) in the same table, like PostgreSQL
- C) in `tempdb`
- D) it does not

<details><summary>Answer</summary>

**A.** ⚠️ From documentation, not run. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What happens to the 32-bit `xmin` of a very old row without freezing?

- A) nothing
- B) the row is deleted
- C) in time it would end up "in the future" and the row would become invisible
- D) the row is moved

<details><summary>Answer</summary>

**C.** Ids are compared in a circle; hence `VACUUM` freezes versions. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
