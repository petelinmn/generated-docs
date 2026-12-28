---
title: "WAL and recovery: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# WAL and recovery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [storage and pages](../01-storage-and-pages/basics.en.md), [B-trees](../02-btree/basics.en.md) · **Time:** ~2 h

A database changes pages in memory and flushes them to disk later. If power is lost in the middle of a change, the data is in an undefined state: some pages are written, some are not, and `COMMIT` may already have returned "success". The **write-ahead log** (WAL) solves this. The module walks through recovery step by step and shows real WAL records and crash recovery on PostgreSQL 17.5.

## The log rule

Before a page is changed on disk, a record of the change is appended to the log, and the log is flushed to disk **first**. A transaction counts as committed when its `COMMIT` record is on disk in the log — the data pages themselves can be written any time later. The log is written only at the end, that is sequentially and cheaply; pages, by contrast, are scattered across files.

Two buffer pool policies define what recovery must be able to do:

- **steal** — a dirty page may reach disk before its transaction's `COMMIT` (the pool has to be freed); so after a crash the disk holds changes of unfinished transactions, and they must be **rolled back** (undo);
- **no-force** — `COMMIT` does not force pages to be written; so after a crash the disk lacks changes of committed transactions, and they must be **repeated** (redo).

## Writing and recovery step by step

Four things take part, two of which survive a crash.

| Where | What is there | Survives a crash |
|---|---|---|
| disk: pages | value and `page_lsn` | yes |
| disk: log | flushed records | yes |
| memory: buffer | changed pages | no |
| memory: log tail | records not yet flushed | no |

Two policies apply: **steal** (a changed page may reach disk before `COMMIT`) and **no-force** (`COMMIT` does not write pages, it only flushes the log).

```mermaid
sequenceDiagram
    participant T as Transaction
    participant M as Memory
    participant L as Log on disk
    participant D as Pages on disk
    T->>M: change the page + a record in the log tail
    T->>L: COMMIT: flush the log
    L-->>T: success
    M-->>L: before evicting a page flush the log up to its pageLSN
    M->>D: the page is written later
```

Every log record has a number `lsn` (log sequence number), and a page stores `page_lsn` — the number of the last record that changed it. This is needed to redo at recovery only what has not been applied yet. A change record holds both the old and the new value.

Recovery takes two passes:

1. **redo** — from the start of the log: apply the change if the page's `page_lsn` is less than the record number;
2. **undo** — from the end: restore the old values for transactions that have a `begin` but no `commit`.


## A committed transaction survives a crash

T1 changes pages `A` and `B` and commits, T2 changes `C` and does not commit. No page has reached disk.

| `lsn` | Record | Where at the crash |
|---|---|---|
| 1 | begin T1 | log on disk |
| 2 | T1: A, 0 → 100 | log on disk |
| 3 | T1: B, 0 → 200 | log on disk |
| 4 | commit T1 | log on disk |
| 5 | begin T2 | memory only |
| 6 | T2: C, 0 → 999 | memory only |

| Stage | Disk: pages |
|---|---|
| before the crash | empty |
| after redo (2 changes) | A = 100 (`lsn` 2), B = 200 (`lsn` 3) |
| after undo (nothing) | the same |

After the crash the memory is empty and there are no pages on disk. Recovery reads the log: T1 committed, so both its changes are **redone**. The records of T2 never reached the log on disk and were lost with the memory — there is nothing to roll back. The data of the committed transaction is restored in full.


## An unfinished transaction is rolled back

Now the page of T2 did reach disk (steal), but T2 itself did not commit.

| Step | Disk: pages | Log on disk |
|---|---|---|
| T1: A = 100, `commit` | — | `lsn` 1–3 |
| T2: C = 999, page `C` is evicted | C = 999 (`lsn` 5) | `lsn` 1–5: the log is flushed **before** the page |
| crash and redo: A is missing on disk | C = 999, A = 100 | |
| undo of the loser T2 | C = 0, A = 100 | |

The disk held `C = 999` from an uncommitted transaction. Recovery redid the changes of T1 and **rolled back** T2: `C` returned to `0`. That is why a log record stores not only the new value but the old one too. Before the page is written the log is flushed — otherwise there would be nothing to roll back with (the rule "log before data").


## Repeatable any number of times

If the server crashes during recovery, recovery runs again and gives the same result.

```mermaid
flowchart LR
    R1["recovery 1: redo A"] --> X["crash"]
    X --> R2["recovery 2"]
    R2 --> C{"page_lsn ≥ record lsn?"}
    C -->|yes| S["skip"]
    C -->|no| A["apply"]
```

| Recovery run | Changes applied | Disk |
|---|---|---|
| first | 1 | A = 100 |
| second | 0 | A = 100 |

The second recovery saw that the page's `page_lsn` already equals the record number and did nothing. This property is called the **idempotence** of recovery.


## The uncommitted vanishes

The log on disk holds only what has been flushed. Records left in memory are lost in a crash.

| Step | Log on disk | Disk: pages |
|---|---|---|
| T1 changes `A`, `COMMIT` not called | empty | empty |
| crash and recovery | empty | empty |

A transaction that did not get to `COMMIT` left no trace. That is as it should be: the client got no confirmation.


## The price: fsync

Writing to a file does not yet mean durability: the operating system keeps the data in a cache. `fsync` makes it flush the data to the device and wait for confirmation.

```mermaid
sequenceDiagram
    participant A as Application
    participant C as OS cache
    participant D as Disk
    A->>C: write
    C-->>A: done (the data is still in memory)
    A->>C: fsync
    C->>D: write to the device
    D-->>C: confirmation
    C-->>A: done (the data is durable)
```

An example measurement: 300 records of 100 bytes into one file on one machine.

| Way | Time | Commits per second |
|---|---|---|
| `fsync` on every commit | 266 ms | ~1100 |
| `fsync` per group of 30 commits | 11 ms | ~26,000 |
| no `fsync` | 1.3 ms | ~240,000 |

`fsync` on every commit limits the speed to the number of disk syncs, `fsync` per group of 30 commits is more than 20 times faster, without `fsync` it is faster still but the data is not protected. Combining the commits of others into one `fsync` is called **group commit**: real databases work this way while writing transactions wait for a shared sync. The numbers depend on the disk and the machine; the ratio matters.


## WAL in PostgreSQL

The settings that define the log:

```sql
SELECT name, setting FROM pg_settings WHERE name IN ('wal_level','fsync','synchronous_commit','full_page_writes','wal_segment_size','checkpoint_timeout','max_wal_size','wal_buffers') ORDER BY name;
```

```text
        name        | setting
--------------------+----------
 checkpoint_timeout | 300
 fsync              | on
 full_page_writes   | on
 max_wal_size       | 1024
 synchronous_commit | on
 wal_buffers        | 512
 wal_level          | replica
 wal_segment_size   | 16777216
(8 rows)
```

`wal_level = replica` — the log holds enough for replication; `wal_segment_size` — 16 MB (16,777,216); `fsync = on` and `full_page_writes = on` are safe defaults that must not be turned off on a production database.

See what is really written. After `CHECKPOINT` insert two rows one at a time and look at the log records between positions (LSNs) through `pg_walinspect`:

```sql
CHECKPOINT;
SELECT pg_current_wal_lsn() AS lsn0 \gset
INSERT INTO acct VALUES (11, 100);
SELECT pg_current_wal_lsn() AS lsn1 \gset
INSERT INTO acct VALUES (12, 100);
SELECT pg_current_wal_lsn() AS lsn2 \gset
SELECT start_lsn >= :'lsn1' AS second_stmt, resource_manager, record_type, record_length, fpi_length
FROM pg_get_wal_records_info(:'lsn0', :'lsn2') ORDER BY start_lsn;
```

```text
 second_stmt | resource_manager | record_type | record_length | fpi_length
-------------+------------------+-------------+---------------+------------
 f           | Heap             | INSERT      |           474 |        420
 f           | Btree            | INSERT_LEAF |           313 |        260
 f           | Transaction      | COMMIT      |            34 |          0
 t           | Heap             | INSERT      |            63 |          0
 t           | Btree            | INSERT_LEAF |            64 |          0
 t           | Transaction      | COMMIT      |            34 |          0
(6 rows)
```

Each insert is three records: `Heap INSERT` (a row in the table), `Btree INSERT_LEAF` (a key in the index, [module 02](../02-btree/basics.en.md)) and `Transaction COMMIT`. The `COMMIT` record is 34 bytes: its flush to disk is what makes the transaction durable. But the first insert has records of 474 and 313 bytes and the second 63 and 64: the first must also write a page image (the `fpi_length` column), the reason is explained at the advanced level.

## Crash recovery

Check on a real server. A table is created, two rows are committed and a checkpoint is flushed, one more row is committed, and in a parallel connection a transaction opens with an insert of a fourth row that is not committed. Then the server is stopped in `immediate` mode (as on power loss: without flushing pages) and started again. In the server log:

```text
LOG:  database system was not properly shut down; automatic recovery in progress
LOG:  redo starts at 0/880D7DF8
LOG:  redo done at 0/880D7FB0 system usage: CPU: user: 0.00 s, system: 0.00 s, elapsed: 0.00 s
LOG:  database system is ready to accept connections
```

The server realized the shutdown was not clean, found the `redo starts at` position — the start of replay from the last checkpoint — and replayed the log to the end (`redo done`). What is left in the table:

```sql
SELECT id, note FROM crashdemo ORDER BY id;
```

```text
 id |            note
----+----------------------------
  1 | committed
  2 | committed
  3 | committed after checkpoint
(3 rows)
```

All three committed rows are in place, and the row `never committed` is gone. Row 3, committed after the checkpoint, existed only in the log — and was restored by replay.

## Takeaways

- The log is written before data; a `COMMIT` is durable when its record is flushed to disk (`fsync`).
- The steal and no-force policies require both repeating (redo) and rolling back (undo) on recovery.
- Recovery is idempotent: `page_lsn` prevents applying a record twice.
- `fsync` is expensive: group commit splits its cost among transactions.
- In PostgreSQL every page change (of a table and of an index) is a WAL record.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/17/wal.html)
- [PostgreSQL 17: WAL Configuration](https://www.postgresql.org/docs/17/wal-configuration.html)
- [PostgreSQL 17: pg_walinspect](https://www.postgresql.org/docs/17/pgwalinspect.html)
- [PostgreSQL 17: Asynchronous Commit](https://www.postgresql.org/docs/17/wal-async-commit.html)
- [PostgreSQL 17: Write Ahead Log settings (full_page_writes, wal_level)](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- Mohan et al. ARIES: A Transaction Recovery Method Supporting Fine-Granularity Locking, TODS, 1992
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
