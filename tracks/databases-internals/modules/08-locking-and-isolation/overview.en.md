---
title: "Locking and isolation"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 08-locking-and-isolation
part: 2
levels: [1, 2, 3, 4]
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Locking and isolation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Locks coordinate writers: shared (S) and exclusive (X) are compatible only for S with S, and strict two-phase locking gives serializability at the cost of waits. PostgreSQL keeps row locks in the row version itself and takes table locks; deadlocks are found in the wait-for graph. Write skew, which snapshot isolation lets through, is prevented by `SERIALIZABLE` (SSI), `FOR UPDATE` or constraints.

## Key ideas

- S/X locks: only S with S is compatible; strict 2PL holds them until the end of the transaction.
- `FOR UPDATE`, `SKIP LOCKED`, `NOWAIT` — job queues without waiting.
- PostgreSQL row locks are not visible in `pg_locks`: they are in the version's `xmax`.
- A waiting `ALTER TABLE` also blocks later reads: `lock_timeout` is needed.
- A deadlock is a cycle in the wait-for graph; a single lock order prevents it.
- Write skew: at `REPEATABLE READ` 0 doctors are on call; `SERIALIZABLE` aborts the second transaction.
- Optimistic locking (`version`) versus pessimistic (`FOR UPDATE`).

## Minimal example

```sql
BEGIN;
SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1
  FOR UPDATE SKIP LOCKED;    -- take a job nobody else holds
-- ... process the job ...
COMMIT;
```

```text
BEGIN
 id
----
  1
(1 row)

COMMIT
```

## When to use and when not to

- ✅ To build job queues, protect invariants and understand deadlocks.
- ✅ When planning schema migrations on a live database (table locks).
- ❌ As a reference for MySQL or SQL Server locks: their behavior comes from documentation and is marked.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | an S/X lock manager, strict 2PL, `FOR UPDATE`/`SKIP LOCKED`/`NOWAIT`, `pg_locks`, the `ALTER TABLE` queue, advisory locks |
| [2. Advanced](advanced.en.md) | deadlocks, the wait-for graph, write skew, SSI, ways to protect invariants, optimistic locking |
| [3. Expert](expert.en.md) | table and row lock modes, granularity, SSI internals, DBMS comparison, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: MVCC](../07-mvcc/overview.en.md)
- [Next module: joins and the optimizer](../09-joins-and-optimizer/overview.en.md)
- [Transactions and ACID](../06-transactions-and-acid/overview.en.md)
- [SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [Distributed transactions](../13-distributed-transactions/overview.en.md)
- [Operating systems: synchronization](../../../operating-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Oracle: transactions and undo](../../../oracle/modules/03-transactions-and-undo/overview.en.md)
