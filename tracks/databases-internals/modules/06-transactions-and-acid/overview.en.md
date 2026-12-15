---
title: "Transactions and ACID"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 06-transactions-and-acid
part: 2
levels: [1, 2, 3, 4]
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Transactions and ACID

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A transaction runs as a single unit: atomicity (all or nothing), consistency (invariants), isolation (others' intermediate changes are invisible) and durability (committed data survives a crash). Serializability formalizes the correctness of parallel execution: a schedule is correct if its precedence graph has no cycle. Real databases offer isolation levels of different strictness; PostgreSQL uses data snapshots.

## Key ideas

- ACID: atomicity, consistency, isolation, durability.
- An error in PostgreSQL aborts the transaction; `SAVEPOINT` rolls back a part.
- Deferrable constraints are checked at `COMMIT`.
- Serializability: a precedence graph without a cycle (6 of 20 interleavings).
- Anomalies: dirty and non-repeatable read, phantom, lost update, write skew.
- A snapshot `xmin:xmax:xip` decides which rows are visible.
- A serialization failure (40001) requires retrying the whole transaction.

## Minimal example

```sql
BEGIN;
UPDATE acc SET bal = bal - 30 WHERE id = 1;
UPDATE acc SET bal = bal + 30 WHERE id = 2;
COMMIT;   -- both changes become durable together, or neither does
```

```text
BEGIN
UPDATE 1
UPDATE 1
COMMIT
```

## When to use and when not to

- ✅ To understand what guarantees `COMMIT` gives and to choose an isolation level for a task.
- ✅ When analyzing anomalies in concurrent operations: lost updates, write skew.
- ❌ As a configuration reference for a specific DBMS: the behavior of other systems comes from documentation and is marked.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | atomicity and rollback, savepoints, deferrable constraints, isolation levels, SQLite |
| [2. Advanced](advanced.en.md) | conflict serializability, the precedence graph, anomalies, snapshots, retrying transactions |
| [3. Expert](expert.en.md) | comparison of isolation levels across DBMSs, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: query execution](../05-query-execution/overview.en.md)
- [Next module: MVCC](../07-mvcc/overview.en.md)
- [Locking and isolation](../08-locking-and-isolation/overview.en.md)
- [WAL and recovery](../04-wal-and-recovery/overview.en.md)
- [SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [Distributed transactions](../13-distributed-transactions/overview.en.md)
- [Track glossary](../../glossary.en.md)
