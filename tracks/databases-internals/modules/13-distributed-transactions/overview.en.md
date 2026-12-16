---
title: "Distributed transactions"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 13-distributed-transactions
part: 3
levels: [1, 2, 3, 4]
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Distributed transactions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Atomic commit across several servers is solved by two-phase commit: voting, then a decision; after "yes" a participant blocks until it learns the decision (PostgreSQL: `PREPARE TRANSACTION`, which survives a crash restart and holds locks). Alternatives: a saga with compensations, an outbox with idempotency, Spanner (TrueTime and commit wait), Calvin (a deterministic order).

## Key ideas

- 2PC: the prepare phase (voting) and the decision phase; unanimity gives a commit.
- A participant after "yes" may not change its mind: if the coordinator fails it blocks.
- `PREPARE TRANSACTION` holds locks and survives a crash restart (verified).
- A saga: compensations in reverse order; no isolation.
- Outbox: the event in the same local transaction; "at least once" delivery + an idempotent consumer.
- Spanner: a commit wait of ≈ 2ε gives external consistency.
- Calvin: agree on the order, not the result; transactions are deterministic.

## Minimal example

```sql
BEGIN;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
PREPARE TRANSACTION 'tx1';      -- the promise is on disk, locks are held
COMMIT PREPARED 'tx1';          -- the coordinator's decision
```

```text
BEGIN
UPDATE 1
PREPARE TRANSACTION
COMMIT PREPARED
```

## When to use and when not to

- ✅ To understand the price of distributed transactions and to choose between 2PC, sagas and events.
- ✅ When designing sharding: which operations will need coordination.
- ❌ As an operations guide for Spanner, Calvin or XA: they are described from literature and marked.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | two-phase commit in Python, `PREPARE TRANSACTION`, locks and restart, `pg_prepared_xacts` |
| [2. Advanced](advanced.en.md) | saga, outbox, idempotency, TrueTime and commit wait, Calvin, comparison of approaches |
| [3. Expert](expert.en.md) | 2PC failure analysis, 2PC and consensus, Percolator, XA, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: partitioning and sharding](../12-partitioning-and-sharding/overview.en.md)
- [Next module: other index structures](../14-other-index-structures/overview.en.md)
- [Transactions and ACID](../06-transactions-and-acid/overview.en.md)
- [WAL and recovery](../04-wal-and-recovery/overview.en.md)
- [Replication](../11-replication/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Spanner and NewSQL](../../../distributed-systems/modules/14-spanner-and-newsql/overview.en.md)
