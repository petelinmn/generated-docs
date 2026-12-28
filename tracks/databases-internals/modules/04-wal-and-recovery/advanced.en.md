---
title: "WAL and recovery: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# WAL and recovery: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Checkpoints

Without a limit the log would have to be replayed from the creation of the database. A **checkpoint** flushes all dirty pages to disk and writes a mark into the log: "everything before this position is already on disk". Recovery starts from this position (`redo starts at` in the log above), and older log segments can be deleted.

```sql
SELECT checkpoint_lsn, redo_lsn, timeline_id FROM pg_control_checkpoint();
```

```text
 checkpoint_lsn |  redo_lsn  | timeline_id
----------------+------------+-------------
 0/87F79A50     | 0/87F799F8 |           1
(1 row)
```

`checkpoint_lsn` is the position of the checkpoint record, `redo_lsn` is the position replay starts from. A checkpoint starts every `checkpoint_timeout` (300 s by default) or when the log reaches `max_wal_size`. More often means shorter recovery, but more page writes and more full images (see below).

The current WAL write position and the segment file:

```sql
SELECT pg_current_wal_lsn() AS a \gset
SELECT pg_current_wal_insert_lsn() >= :'a'::pg_lsn AS insert_ge_write, pg_walfile_name(:'a') AS wal_file;
```

```text
 insert_ge_write |         wal_file
-----------------+--------------------------
 t               | 000000010000000000000088
(1 row)
```

The file name `000000010000000000000088` is the timeline (`00000001`) and the segment number.

## Full-page images

An 8 KB page is written by the OS in parts of 512 bytes or 4 KB: on a crash in the middle of a write the disk may hold a "torn" page, part old, part new (a torn page). Changes cannot be replayed on top of such a page. So on the **first change of a page after a checkpoint** PostgreSQL writes a **full-page image** (FPI; the `full_page_writes` parameter) into the log. It is visible in the table above: the first insert wrote an image (`fpi_length` 420 and 260), the second only the record itself.

The difference in log size for one update before and after an image:

```sql
CHECKPOINT;
SELECT pg_current_wal_lsn() AS a \gset
UPDATE acct SET bal = bal + 1 WHERE id = 5;
SELECT pg_current_wal_lsn() AS b \gset
UPDATE acct SET bal = bal + 1 WHERE id = 5;
SELECT pg_current_wal_lsn() AS c \gset
SELECT (:'b'::pg_lsn - :'a'::pg_lsn) AS first_update_bytes, (:'c'::pg_lsn - :'b'::pg_lsn) AS second_update_bytes;
```

```text
 first_update_bytes | second_update_bytes
--------------------+---------------------
                600 |                 112
(1 row)
```

The first update after a checkpoint took 600 bytes, the second 112: almost all of it is a page image. Two consequences: frequent checkpoints inflate the log (after each one images are written anew), and mass changes right after one are "expensive" on the first pass. The log volume for inserting ten thousand rows into a table with an index:

```sql
SELECT pg_current_wal_lsn() AS a \gset
INSERT INTO acct SELECT g, 0 FROM generate_series(1001, 11000) g;
SELECT pg_current_wal_lsn() AS b \gset
SELECT pg_size_pretty(:'b'::pg_lsn - :'a'::pg_lsn) AS wal_for_10000_rows;
```

```text
 wal_for_10000_rows
--------------------
 1274 kB
(1 row)
```

## Asynchronous commit

`synchronous_commit = off` does not wait for `fsync`: `COMMIT` returns at once, and the log is flushed by a background process after a short interval. If the server crashes, **the last confirmed transactions may vanish**, but the database stays consistent (PostgreSQL does not break the order). This is a trade-off between latency and losing the last milliseconds; it is made for non-critical data, and the parameter can be changed per session or transaction. Group commit in PostgreSQL is always on: parallel commits share one `fsync`.

## ARIES: three phases of recovery

The classic ARIES algorithm (used with variations in SQL Server, InnoDB, DB2) makes three passes over the log:

1. **Analysis** — from the last checkpoint determines which pages were "dirty" and which transactions did not finish;
2. **Redo** — **repeats history**: applies all records that are not on the pages (`page_lsn < lsn` of the record), including those of unfinished transactions;
3. **Undo** — rolls back the losing transactions, and each rollback is also written to the log (compensation log records, CLR), so that a crash in the middle of a rollback does not cause a repeated rollback.

The walkthrough in the basics repeats this structure in simplified form (analysis finds the unfinished transactions, then redo and undo). The principle "repeat everything, then roll back the losers" allows row-level locking to work: pages may contain changes of different transactions.

## PostgreSQL: redo without undo

PostgreSQL is built differently. It does not update rows in place — `UPDATE` creates a new version, and the old one stays ([module 01](../01-storage-and-pages/basics.en.md), [module 07](../07-mvcc/basics.en.md)). An unfinished transaction leaves row versions on pages that are invisible to others, because its identifier is not committed. No rollback is needed during recovery: it is enough to treat this transaction as aborted, and `VACUUM` will remove the extra versions later. So PostgreSQL recovery is **redo only**, and the row `never committed` vanished without a rollback.

> ⚠️ Verify: the description of ARIES in SQL Server, InnoDB and DB2 comes from documentation and textbooks; only PostgreSQL was run in this environment.

## What the log gives besides recovery

- **Archive and PITR**: an archive of WAL segments plus a base backup allows restoring the database to any point in time (`recovery_target_time`).
- **Replication**: a replica applies the same stream of records ([module 11](../11-replication/basics.en.md)); logical replication decodes it into row changes (`wal_level = logical`).
- **Debugging**: `pg_walinspect` and the `pg_waldump` utility show log records, as in the examples above.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/17/wal.html)
- [PostgreSQL 17: WAL Configuration](https://www.postgresql.org/docs/17/wal-configuration.html)
- [PostgreSQL 17: pg_walinspect](https://www.postgresql.org/docs/17/pgwalinspect.html)
- [PostgreSQL 17: Asynchronous Commit](https://www.postgresql.org/docs/17/wal-async-commit.html)
- [PostgreSQL 17: Write Ahead Log settings (full_page_writes, wal_level)](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- Mohan et al. ARIES: A Transaction Recovery Method Supporting Fine-Granularity Locking, TODS, 1992
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
