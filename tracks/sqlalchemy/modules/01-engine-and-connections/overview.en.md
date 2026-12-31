---
title: "01 · Engine and connections"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 01-engine-and-connections
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine and connections

🌐 [Русский](overview.ru.md) · **English**

> The Engine is the entry point to a database: it knows the address and dialect and keeps a connection pool. A connection is borrowed for the duration of the work, changes are fixed by a transaction.

## In short

The module is about the lowest layer of SQLAlchemy: connecting, running SQL through `text()` with parameters and managing transactions. Both Core and the ORM are built on it.

## Key ideas

- `create_engine` does not connect at once; connections are opened on demand.
- `engine.begin()` commits on success and rolls back on error.
- `engine.connect()` without `commit()` is a rollback.
- Values are passed as `:name` parameters, not by gluing strings.
- A closed connection returns to the pool.

## Minimal example

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")

with engine.begin() as conn:  # commits on success, rolls back on error
    conn.execute(text("CREATE TABLE product (id INTEGER PRIMARY KEY, name TEXT, price INTEGER)"))
    conn.execute(text("INSERT INTO product (name, price) VALUES (:name, :price)"),
                 [{"name": "Sencha", "price": 500}, {"name": "Assam", "price": 400}])

with engine.connect() as conn:
    result = conn.execute(text("SELECT id, name, price FROM product WHERE price < :limit"),
                          {"limit": 450})
    for row in result:
        print(row.id, row.name, row.price)
```

```text
2 Assam 400
```

## When to use it and when not

| Task | Tool |
|---|---|
| Your own SQL with parameters | `text()` |
| Queries from Python expressions | [Core](../../overview.en.md) |
| Working with objects | [ORM](../../overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `create_engine`, `connect`, `begin`, `text()` with parameters |
| [2. Advanced](advanced.en.md) | results, `executemany`, savepoints, errors, SQL logging |
| [3. Expert](expert.en.md) | pool, dialects, autobegin, reference, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 01-engine-and-connections level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 01-engine-and-connections level 6` |

## Related materials

- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [13 · Performance and pooling (SQLAlchemy)](../13-performance-and-pooling/overview.en.md)
