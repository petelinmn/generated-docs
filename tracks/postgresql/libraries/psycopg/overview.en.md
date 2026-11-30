---
title: "psycopg"
lang: en
track: postgresql
kind: library
doc: overview
slug: psycopg
part: 1
levels: [1, 2, 3, 4]
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psycopg

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

psycopg 3 is the PostgreSQL driver for Python, with parameterized queries, transactions, `COPY`, a pool and asyncio.

## Key ideas

- Values go as `%s` parameters, names through `sql.Identifier`.
- A connection's `with` commits or rolls back and closes.
- After an error the transaction must be rolled back; a nested block is a savepoint.
- Large volumes: `COPY` and a server-side cursor.
- A web application needs a pool.

## Minimal example

```python
import os, psycopg

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    print(conn.execute("SELECT %s::int + %s::int", (2, 3)).fetchone())
```

## When to use and when not

- ✅ Working with SQL directly from Python.
- ❌ If you need an object model, add SQLAlchemy.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | install, queries, parameters, rows |
| [2. Advanced](advanced.en.md) | transactions, `COPY`, cursors, pool |
| [3. Expert](expert.en.md) | reference, async, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql psycopg level 5` |
| 6. Tests | not created yet — `/learn postgresql psycopg level 6` |

## Related materials

- Prerequisites: [SQL queries](../../modules/02-sql-queries/overview.en.md), [transactions](../../modules/06-transactions/overview.en.md)
- Next: [SQLAlchemy](../sqlalchemy/overview.en.md)
- The same idea in other tracks: [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
