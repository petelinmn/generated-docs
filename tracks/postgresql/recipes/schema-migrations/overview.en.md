---
title: "Schema migrations"
lang: en
track: postgresql
kind: recipe
doc: overview
slug: schema-migrations
part: 2
levels: [1, 2, 3, 4]
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Schema migrations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Migrations are versioned schema changes. On a live system two things matter: short locks and compatibility with the old application version.

## Key ideas

- Commit the change and its record together.
- `lock_timeout` is mandatory.
- Expand, migrate, contract in separate releases.
- `NOT VALID` + `VALIDATE`, `CREATE INDEX CONCURRENTLY`.
- Move data in batches.

## Minimal example

```sql
BEGIN;
SET LOCAL lock_timeout = '2s';
ALTER TABLE users ADD COLUMN nickname text;
COMMIT;
```

## When to use and when not

- ✅ Every schema change of a shared database.
- ❌ Manual DDL in production.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | a version table and a transaction |
| [2. Production](advanced.en.md) | changes without downtime |
| [3. Scale](expert.en.md) | failures, locks, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql schema-migrations level 5` |
| 6. Tests | not created yet — `/learn postgresql schema-migrations level 6` |

## Related materials

- Prerequisites: [DDL](../../modules/03-data-modeling-ddl/overview.en.md), [transactions](../../modules/06-transactions/overview.en.md)
- The same idea in other tracks: [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
