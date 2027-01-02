---
title: "Transactions and undo"
lang: en
track: oracle
kind: module
doc: overview
slug: 03-transactions-and-undo
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Transactions and undo

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Oracle keeps previous values in **undo** and builds a consistent picture from them: readers do not block writers, writers do not block readers. A query sees the data as of its start, rows stay locked until the transaction ends, and the isolation levels are `READ COMMITTED` (default) and `SERIALIZABLE`, which is in fact snapshot isolation and allows write skew.

## Key ideas

- Readers and writers do not block each other
- Writers of one row queue up
- The default snapshot is per statement
- `SERIALIZABLE` does not protect from write skew
- After ORA-00060 a rollback is needed
- An index on a foreign key removes the table lock

## Minimal example

```text
A> UPDATE acc SET balance = 50 WHERE id = 1;
   -- 1 row(s)
A> SELECT balance FROM acc WHERE id = 1;
   -- 50
B> SELECT balance FROM acc WHERE id = 1;
   -- 100
A> COMMIT;
   -- ok
B> SELECT balance FROM acc WHERE id = 1;
   -- 50
```

## When you need this

- **Needed:** by anyone who writes code that changes shared data.
- **Especially:** money, stock, bookings, queues.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | consistent reads, waiting writers, `FOR UPDATE` |
| [2. Advanced](advanced.en.md) | deadlock, `SERIALIZABLE`, `READ ONLY`, foreign keys |
| [3. Expert](expert.en.md) | undo, SCN, flashback, write skew, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: tables and types](../02-tables-and-data-types/overview.en.md)
- [SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [Database internals: MVCC](../../../databases-internals/modules/07-mvcc/overview.en.md)
- [Database internals: locking and isolation](../../../databases-internals/modules/08-locking-and-isolation/overview.en.md)
- [PostgreSQL: transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [PL/SQL: cursors](../../../plsql/modules/03-cursors/overview.en.md)
- [Track glossary](../../glossary.en.md)
