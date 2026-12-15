---
title: "Quiz: wAL and recovery"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
status: draft
updated: 2026-12-15
---

# Quiz: wAL and recovery

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What must reach the disk first on `COMMIT`?

- A) all changed pages
- B) the commit record in the log
- C) indexes
- D) statistics

<details><summary>Answer</summary>

**B.** Pages can be written later.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the no-force policy do?

- A) forbids page flushes
- B) deletes the log
- C) requires page fsync
- D) does not require writing pages on `COMMIT`

<details><summary>Answer</summary>

**D.** Hence redo is needed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why is the old value in a log record?

- A) to roll back unfinished transactions
- B) to speed up reads
- C) for replication
- D) for compression

<details><summary>Answer</summary>

**A.** Steal leaves uncommitted changes on disk.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens to a transaction without `COMMIT` after a crash?

- A) it will be committed
- B) it will be replayed
- C) it leaves no traces
- D) it needs manual intervention

<details><summary>Answer</summary>

**C.** The row `never committed` vanished.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why a full-page image after a checkpoint?

- A) to speed up reads
- B) to guard against a torn page
- C) to compress the log
- D) to enable replication

<details><summary>Answer</summary>

**B.** 600 bytes against 112.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does group commit give?

- A) disables the log
- B) shrinks the disk
- C) speeds up reads
- D) shares one `fsync` among commits

<details><summary>Answer</summary>

**D.** 1,128 against 26,230 commits per second.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `synchronous_commit = off` risk?

- A) losing the last transactions
- B) corrupting the database
- C) losing indexes
- D) stopping replication

<details><summary>Answer</summary>

**A.** Consistency is preserved.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which ARIES phase repeats all history?

- A) analysis
- B) undo
- C) redo
- D) checkpoint

<details><summary>Answer</summary>

**C.** Including unfinished transactions.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why does PostgreSQL not need undo?

- A) it has no transactions
- B) row versions stay, unfinished ones are invisible
- C) it does not log indexes
- D) it rolls back on shutdown

<details><summary>Answer</summary>

**B.** `VACUUM` will remove extra versions.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 How is the end of the log determined on start?

- A) by file size
- B) by a timer
- C) by segment number
- D) by the first record with an invalid length or checksum

<details><summary>Answer</summary>

**D.** `invalid record length ... got 0`.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does `data_sync_retry = off` address?

- A) a repeated fsync may falsely report success
- B) checkpoint speed
- C) log compression
- D) segment size

<details><summary>Answer</summary>

**A.** This is "fsyncgate".
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does a page store to make redo idempotent?

- A) row count
- B) change time
- C) the LSN of the last record
- D) the table name

<details><summary>Answer</summary>

**C.** Records with a smaller or equal LSN are skipped.
→ [Expert](expert.en.md)

</details>
