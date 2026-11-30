---
title: "SQLAlchemy"
lang: en
track: postgresql
kind: library
doc: overview
slug: sqlalchemy
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# SQLAlchemy

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

SQLAlchemy is a SQL toolkit and ORM for Python. The ORM gives objects and a unit of work, Core gives explicit queries.

## Key ideas

- Models are declared with `DeclarativeBase` and `Mapped`.
- A session is a unit of work for one request.
- Watch for N+1: choose the loading strategy.
- Objects expire after `commit`; after an error you need `rollback`.
- Change the schema with migrations.

## Minimal example

```python
import os
from sqlalchemy import create_engine, text

engine = create_engine(os.environ["DATABASE_URL"])
with engine.connect() as c:
    print(c.execute(text("select :x + 1"), {"x": 1}).scalar())
```

## When to use and when not

- ✅ An application with a domain model and many relationships.
- ❌ A couple of analytical queries: the driver is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | models, session, queries |
| [2. Advanced](advanced.en.md) | N+1, object states, errors, upsert |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql sqlalchemy level 5` |
| 6. Tests | not created yet — `/learn postgresql sqlalchemy level 6` |

## Related materials

- Prerequisites: [psycopg](../psycopg/overview.en.md), [joins](../../modules/04-joins-and-subqueries/overview.en.md)
- Next: [schema migrations](../../recipes/schema-migrations/overview.en.md)
- The same idea in other tracks: [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
