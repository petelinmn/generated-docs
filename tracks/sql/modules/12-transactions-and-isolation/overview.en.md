---
title: "Transactions and isolation"
lang: en
track: sql
kind: module
doc: overview
slug: 12-transactions-and-isolation
part: 2
levels: [1, 2, 3, 4]
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Transactions and isolation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A transaction groups statements into a whole (ACID), and the isolation level determines which effects of concurrent transactions you will see. PostgreSQL defaults to `READ COMMITTED`: each statement sees fresh data, so lost updates are possible; `REPEATABLE READ` gives a snapshot, `SERIALIZABLE` catches anomalies like write skew but requires retries. Locks (`FOR UPDATE`) and atomic updates solve races, while an inconsistent lock order leads to deadlock.

## Key ideas

- ACID: atomicity, consistency, isolation, durability.
- After an error a PostgreSQL transaction is aborted until `ROLLBACK`; `SAVEPOINT` rolls back a part.
- `READ COMMITTED` (default) — each statement sees fresh data; `REPEATABLE READ` — a snapshot.
- A lost update is cured by an atomic `SET x = x + n` or `SELECT ... FOR UPDATE`.
- Only `SERIALIZABLE` catches write skew; transactions with a serialization error are retried.
- Deadlock is circular waiting: lock in one order and keep transactions short.
- `NOWAIT`, `SKIP LOCKED`, `lock_timeout` control waiting.

## Minimal example

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT balance FROM acc WHERE id = 1;     -- 100
S2> UPDATE acc SET balance = 200 WHERE id = 1;
S1> SELECT balance FROM acc WHERE id = 1;     -- still 100
```

## When to use and when not to

- ✅ Any related changes (money transfer, order + lines): one transaction.
- ✅ `SERIALIZABLE` + retry when an invariant spans several rows.
- ❌ Long transactions waiting for a user or an external call.
- ❌ "Read, compute in code, write" without a lock or an atomic `UPDATE`.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | ACID, `BEGIN`/`COMMIT`/`ROLLBACK`, `SAVEPOINT`, isolation levels |
| [2. Advanced](advanced.en.md) | lost update, `FOR UPDATE`, `NOWAIT`, `SKIP LOCKED` |
| [3. Expert](expert.en.md) | write skew, `SERIALIZABLE`, deadlock, `lock_timeout` |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: query plans](../11-query-plans/overview.en.md)
- [Next module: schema design](../13-schema-design/overview.en.md)
- [Data modification](../05-data-modification/overview.en.md)
- [Transactions in Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Oracle: transactions and undo](../../../oracle/modules/03-transactions-and-undo/overview.en.md)
- [04 · Transactions (Go databases)](../../../go-databases/modules/04-transactions/overview.en.md)
- [03 · Transactions (Rust databases)](../../../rust-databases/modules/03-transactions/overview.en.md)
