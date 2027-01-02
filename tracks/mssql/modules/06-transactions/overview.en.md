---
title: "Transactions and locking"
lang: en
track: mssql
kind: module
doc: overview
slug: 06-transactions
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Transactions and locking

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Transactions give atomicity; isolation levels and locks decide what concurrent sessions see and wait for.

## Key ideas

- An error alone does not always roll a transaction back.
- Locking `READ COMMITTED` by default; RCSI reads versions.
- There are effectively no nested transactions.
- Deadlocks happen: retry.
- Transactions should be short.

## Minimal example

```sql
SET XACT_ABORT ON;
BEGIN TRAN;
UPDATE acc SET bal = bal - 10 WHERE id = 1;
UPDATE acc SET bal = bal + 10 WHERE id = 2;
COMMIT;
```

## When to use and when not

- ✅ Related changes that must happen together.
- ❌ Long operations with external calls inside a transaction.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | atomicity, `XACT_ABORT`, locks |
| [2. Advanced](advanced.en.md) | isolation, RCSI, hints, deadlock |
| [3. Expert](expert.en.md) | lock modes, escalation, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 06 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [modeling](../03-data-modeling-ddl/overview.en.md), [indexes](../05-indexes/overview.en.md)
- Next: [programmability](../07-programmability/overview.en.md)
- Counterpart: [PostgreSQL: transactions](../../../postgresql/modules/06-transactions/overview.en.md)
