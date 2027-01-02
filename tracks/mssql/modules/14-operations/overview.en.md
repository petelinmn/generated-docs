---
title: "Operations"
lang: en
track: mssql
kind: module
doc: overview
slug: 14-operations
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Operations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Regular maintenance, observation through DMVs and calm incident analysis.

## Key ideas

- Backups and `CHECKDB`.
- DMVs show the current state.
- `tempdb` is shared by everyone.
- Do not restart before collecting data.

## Minimal example

```sql
SELECT session_id, blocking_session_id, wait_type FROM sys.dm_exec_requests;
```

## When to use and when not

- ✅ For any server you are responsible for.
- ❌ In managed cloud services the provider takes some tasks.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | regular tasks |
| [2. Advanced](advanced.en.md) | DMVs, tempdb, error log |
| [3. Expert](expert.en.md) | settings, gotchas, incidents |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 14 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [backups](../12-backups-and-recovery/overview.en.md)
- Alongside: [performance](../09-performance-plans/overview.en.md), [high availability](../11-high-availability/overview.en.md)
- Counterpart: [PostgreSQL: operations](../../../postgresql/modules/14-operations/overview.en.md)
