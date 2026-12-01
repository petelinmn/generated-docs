---
title: "Schema migrations"
lang: en
track: mssql
kind: recipe
doc: overview
slug: schema-migrations
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Schema migrations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Schema changes as code: in order, once, and without stopping the application.

## Key ideas

- Versions in a table.
- A lock against simultaneous runs.
- Expand, migrate, contract.

## Minimal example

```sql
EXEC sp_getapplock @Resource = 'migrations', @LockMode = 'Exclusive';
```

## When to use and when not

- ✅ Any database living longer than one run.
- ❌ Manual production edits.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | a version table |
| [2. Production](advanced.en.md) | no downtime, DDL traps |
| [3. Scale](expert.en.md) | tools and locks |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql schema-migrations level 6` |

## Related materials

- Prerequisites: [DDL](../../modules/03-data-modeling-ddl/overview.en.md)
- Alongside: [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
