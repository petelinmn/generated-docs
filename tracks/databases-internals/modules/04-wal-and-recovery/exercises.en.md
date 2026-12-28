---
title: "Exercises: wAL and recovery"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
status: draft
updated: 2026-12-28
---

# Exercises: wAL and recovery

🌐 [Русский](exercises.ru.md) · **English**

Analysis, calculation and database tasks; answers are under spoilers.

## 1. The crash point

A crash happens after the `commit` record is added to the log tail but before the log is flushed to disk. What happens to the transaction after recovery and what did the client get?

<details><summary>Hint</summary>

What of the memory survives a crash?

</details>

<details><summary>Solution</summary>

The `commit` record stays in memory and is lost. After recovery the transaction is either listed as unfinished (if some of its records were already on disk) or not visible at all, and its changes are rolled back. The client got no confirmation — everything is consistent.

</details>

## 2. Log size

Estimate the log volume at 5000 commits per second of 150 bytes, if each commit is a separate record and a checkpoint every 5 minutes makes an 8 KB page image be written for every 100th touched page.

<details><summary>Hint</summary>

Multiply and add.

</details>

<details><summary>Solution</summary>

5000 × 150 ≈ 750 KB/s ≈ 225 MB per 5 minutes for the records alone; images add by the number of touched pages. The main conclusion: volume depends not only on data but also on checkpoint frequency.

</details>

## 3. Idempotence

Suppose recovery ignores `page_lsn`. Give an example of a log record for which repeated application gives a wrong result.

<details><summary>Hint</summary>

You need an operation that is not idempotent by itself.

</details>

<details><summary>Solution</summary>

If a record stores a delta (`+1`) rather than a new value, repeated redo adds twice. `page_lsn` makes replay safe even for such records.

</details>

## 4. A real log

With `pg_walinspect` find the records of your transaction of two `UPDATE`s and one `COMMIT` and compare sizes.

<details><summary>Hint</summary>

Remember `pg_current_wal_lsn()` before and after.

</details>

<details><summary>Solution</summary>

`SELECT record_type, record_length FROM pg_get_wal_records_info(:'a', :'b')`: an `UPDATE` record is tens to hundreds of bytes (or more with a page image), `COMMIT` is 34 bytes.

</details>
