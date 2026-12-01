---
title: "Race-free upsert"
lang: en
track: mssql
kind: recipe
doc: overview
slug: upsert
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Race-free upsert

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

"Update or insert" needs a range lock, otherwise there is a race.

## Key ideas

- A check separate from the insert is wrong.
- `UPDLOCK, SERIALIZABLE`.
- `MERGE` with `HOLDLOCK`.

## Minimal example

```sql
UPDATE counters WITH (UPDLOCK, SERIALIZABLE) SET hits += 1 WHERE name = 'a';
```

## When to use and when not

- ✅ Counters, synchronizing reference data.
- ❌ A hot key under heavy flow.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | a procedure |
| [2. Production](advanced.en.md) | `MERGE`, batches |
| [3. Scale](expert.en.md) | alternatives |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql upsert level 6` |

## Related materials

- Prerequisites: [transactions](../../modules/06-transactions/overview.en.md)
- Alongside: [job queue](../job-queue/overview.en.md)
