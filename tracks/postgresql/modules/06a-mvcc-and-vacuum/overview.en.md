---
title: "MVCC and VACUUM"
lang: en
track: postgresql
kind: module
doc: overview
slug: 06a-mvcc-and-vacuum
part: 2
levels: [1, 2, 3, 4]
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# MVCC and VACUUM

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`UPDATE` in PostgreSQL does not rewrite a row but creates a new version. Readers therefore do not block writers, but old versions pile up and `VACUUM` removes them. This module is about how that works and why a table "bloats".

## Key ideas

- Every row version remembers which transaction created it (`xmin`) and removed it (`xmax`).
- A transaction sees only the versions visible in its snapshot.
- Dead versions take space until `VACUUM` removes them.
- `VACUUM` frees space for reuse but usually does not shrink the file.
- A long transaction prevents removing versions it can still see.
- Freezing protects against wraparound of the 32-bit transaction counter.

## Minimal example

```sql
SELECT n_live_tup, n_dead_tup, last_autovacuum
FROM pg_stat_user_tables
WHERE relname = 'stock';
```

## When you need it

- ✅ Tables with frequent `UPDATE` and `DELETE`, queues, counters.
- ✅ Investigating disk growth and slower queries.
- ❌ A manual `VACUUM FULL` "just in case" — it locks the table.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | row versions, dead rows, VACUUM |
| [2. Advanced](advanced.en.md) | autovacuum, the horizon, HOT, the visibility map |
| [3. Expert](expert.en.md) | tuple internals, freezing, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn postgresql 06a-mvcc-and-vacuum level 5` |
| 6. Tests | not generated yet — `/learn postgresql 06a-mvcc-and-vacuum level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [06 · Transactions](../06-transactions/overview.en.md)
- Next: [09 · EXPLAIN](../09-performance-explain/overview.en.md), [14 · Operations](../14-operations/overview.en.md)
- Inside: [MVCC in database internals](../../../databases-internals/modules/07-mvcc/overview.en.md)
