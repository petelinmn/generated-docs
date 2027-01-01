---
title: "WAL and recovery"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 04-wal-and-recovery
part: 1
levels: [1, 2, 3, 4]
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# WAL and recovery

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The write-ahead log (WAL) guarantees that committed transactions survive a crash: a change is written to the log first, and only then do pages reach the disk. On start after a crash the database replays the log (redo) and rolls back the unfinished (undo, not needed in PostgreSQL). Checkpoints limit the volume of replay, and `fsync` determines the price of a commit.

## Key ideas

- The log is written before data; `COMMIT` is durable after `fsync` of the commit record.
- Steal and no-force require both redo and undo on recovery.
- `page_lsn` makes recovery idempotent.
- A checkpoint limits from which position the log is replayed.
- The first change of a page after a checkpoint writes a full-page image.
- Group commit splits the price of `fsync` among transactions.
- PostgreSQL recovers by redo only: no undo is needed thanks to row versions.

## Minimal example

| Step | What became durable |
|---|---|
| 1. the record of the change `A = 100` went to the log tail | nothing |
| 2. the `commit` record, then `fsync` of the log | the transaction |
| 3. the page with `A` is written later | the page (no longer required for safety) |


## When to use and when not to

- ✅ To understand what exactly `COMMIT` guarantees and to tune `synchronous_commit`, checkpoints and WAL volume.
- ✅ When investigating "the disk is full of WAL" and commit latency.
- ❌ As advice to disable `fsync` or `full_page_writes` for speed: it leads to data loss.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the log rule, steal/no-force, redo and undo step by step, idempotence |
| [2. Advanced](advanced.en.md) | `fsync`, group commit, PostgreSQL WAL records, crash recovery |
| [3. Expert](expert.en.md) | checkpoints, full-page images, asynchronous commit, ARIES, PITR |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: LSM trees](../03-lsm/overview.en.md)
- [Next module: query execution](../05-query-execution/overview.en.md)
- [Transactions and ACID](../06-transactions-and-acid/overview.en.md)
- [Replication](../11-replication/overview.en.md)
- [SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [Kafka: the log as a data structure](../../../kafka/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Oracle: redo and recovery](../../../oracle/modules/09-redo-and-recovery/overview.en.md)
- [08 · OS interfaces (Rust systems)](../../../rust-systems/modules/08-os-interfaces/overview.en.md)
