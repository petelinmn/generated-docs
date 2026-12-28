---
title: "Transactions and ACID: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
versions: "PostgreSQL 17.5, SQLite 3.50.4"
status: draft
updated: 2026-12-28
---

# Transactions and ACID: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What a "correct" interleaving is

When transactions run in parallel their operations interleave. An interleaving (schedule) is considered correct if the result is the same as running the transactions **one at a time** in some order. This property is called **serializability**. The most practical criterion is **conflict serializability**.

Two operations **conflict** if they belong to different transactions, work with the same item and at least one of them is a write. Build the **precedence graph**: an edge `Ti → Tj` if an operation of `Ti` conflicts with a later operation of `Tj`. A schedule is conflict serializable exactly when the graph has **no cycle**; a topological sort gives the order of the transactions.

Five schedules; `r1(x)` means "T1 reads x", `w2(y)` means "T2 writes y":

| Schedule | Operations | Edges | Verdict |
|---|---|---|---|
| serial | `r1(x) w1(x) r2(x) w2(x)` | T1→T2 | serializable: T1, T2 |
| a safe interleaving | `r1(x) r2(y) w1(x) w2(y)` | none | serializable |
| lost update | `r1(x) r2(x) w1(x) w2(x)` | T1→T2, T2→T1 | cycle |
| write skew | `r1(x) r1(y) r2(x) r2(y) w1(x) w2(y)` | T1→T2, T2→T1 | cycle |
| dirty read | `w1(x) r2(x) w2(y) r1(y)` | T1→T2, T2→T1 | cycle |

```mermaid
flowchart LR
    subgraph ok["serializable"]
        A1((T1)) -->|x| A2((T2))
    end
    subgraph bad["cycle"]
        B1((T1)) -->|x| B2((T2))
        B2 -->|x| B1
    end
```

- "Serial" and "a safe interleaving" (the transactions touch different items) are serializable.
- **Lost update**: both transactions read `x`, then both write — a cycle, with both edges `T1→T2` and `T2→T1`.
- **Write skew**: both read `x` and `y`, then each writes its own item — a cycle.
- "Dirty read" (`w1(x) r2(x) …`): a cycle because `T2` saw what `T1` had not finished.

What share of all interleavings is correct? For two transactions of three operations each, `r1(x) w1(x) w1(y)` and `r2(x) w2(x) r2(y)`:

| All interleavings | Conflict serializable |
|---|---|
| C(6,3) = 20 | 6 |

Of the 20 possible interleavings only 6 are conflict serializable. The database must prevent the rest with locks, row versions or by aborting one of the transactions.


## Anomalies

Isolation violations are called **anomalies**:

| Anomaly | What happens |
|---|---|
| Dirty read | an uncommitted change by another transaction is read |
| Non-repeatable read | reading a row again gives a different value |
| Phantom | a repeated query by condition returns a different set of rows |
| Lost update | one update overwrites another |
| Write skew | two transactions read shared data, write different items and together break an invariant |

## The data snapshot

In PostgreSQL reads do not block writes thanks to row versions ([module 07](../07-mvcc/basics.en.md)): a transaction sees a **snapshot** — the set of transaction ids whose changes are visible to it. At `REPEATABLE READ` the snapshot is taken once at the start of the transaction. Let us look at it and at row visibility across three sessions:

```text
S1> BEGIN;
S1> INSERT INTO acc VALUES (3, 5);
S1> SELECT pg_current_xact_id() AS s1_xid;
 s1_xid
--------
   2379
(1 row)
S3> INSERT INTO acc VALUES (4, 6);
S3> SELECT xmin AS s3_xid FROM acc WHERE id = 4;
 s3_xid
--------
   2380
(1 row)
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> SELECT pg_current_snapshot() AS snapshot;
    snapshot
----------------
 2379:2381:2379
(1 row)
S1> COMMIT;
S2> SELECT id FROM acc ORDER BY id;
 id
----
  1
  2
  4
(3 rows)
S2> COMMIT;
S2> SELECT id FROM acc ORDER BY id;
 id
----
  1
  2
  3
  4
(4 rows)
```

`pg_current_snapshot()` returned `2379:2381:2379`. The format is `xmin:xmax:xip`: everything before `2379` is finished; everything from `2381` has not started; `2379` is in progress (that is transaction S1, `xid = 2379`). S2 sees the row of S3 (`xid = 2380`) because S3 committed before the snapshot, but not the row of S1 — even after its `COMMIT`: the snapshot is fixed. After its own `COMMIT`, S2 takes a new snapshot and sees all four rows.

## Isolation levels in PostgreSQL

| Level | Snapshot | Anomalies still possible |
|---|---|---|
| `READ COMMITTED` (default) | new for each command | non-repeatable read, phantom, lost update, write skew |
| `REPEATABLE READ` | one per transaction | write skew (phantoms and non-repeatable reads are impossible in PostgreSQL) |
| `SERIALIZABLE` | one per transaction + dependency tracking | none; `could not serialize access` failures (SQLSTATE 40001) are possible — the transaction must be retried |

`READ UNCOMMITTED` in PostgreSQL = `READ COMMITTED`. `REPEATABLE READ` is implemented as **snapshot isolation**: stronger than the standard requires, but not equal to serializability, because it allows write skew ([module 08](../08-locking-and-isolation/advanced.en.md)). `SERIALIZABLE` in PostgreSQL uses SSI (serializable snapshot isolation): the snapshot is supplemented with tracking of dangerous read-write dependencies, and when a cycle is suspected one of the transactions is aborted.

> ⚠️ Verify: the statements about which anomalies are possible per level come from the PostgreSQL 17 documentation ("Transaction Isolation"); in this module `READ UNCOMMITTED` = `READ COMMITTED`, the default and snapshot behavior were verified by running.

## Retrying aborted transactions

A serialization failure is a normal situation, not a bug: the application must catch the code `40001` (and `40P01`, a deadlock) and **retry the whole transaction** from the start, because on a retry it may see a different state.

```mermaid
flowchart TD
    B["BEGIN"] --> W["all the work of the transaction, reads included"]
    W --> C{"COMMIT"}
    C -->|success| D["done"]
    C -->|40001 or 40P01| R{"attempts left?"}
    R -->|yes| P["a pause with random jitter"]
    P --> B
    R -->|no| F["return the error"]
```

A retry is safe only if all the work inside the transaction is repeatable: no external side effects (emails, payments) inside it.


## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [PostgreSQL 17: CREATE TABLE (DEFERRABLE constraints)](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: System Information Functions (pg_current_snapshot)](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-PG-SNAPSHOT)
- [SQLite: Transaction (BEGIN IMMEDIATE, locking)](https://www.sqlite.org/lang_transaction.html)
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Bernstein, Hadzilacos, Goodman. Concurrency Control and Recovery in Database Systems, 1987
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
