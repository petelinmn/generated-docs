---
title: "SQLAlchemy"
lang: en
track: sqlalchemy
kind: track
doc: overview
slug: sqlalchemy
tags: [sqlalchemy, python, orm, alembic, database]
versions: "SQLAlchemy 2.1, Alembic 1.20"
default_level: 4
status: draft
updated: 2026-12-30
---

# SQLAlchemy

🌐 [Русский](overview.ru.md) · **English**

## In short

SQLAlchemy is a [Python](../python/overview.en.md) library for relational databases at two levels: Core builds SQL from expressions, the ORM maps tables to classes and tracks changes in a session. Alembic manages schema migrations. Its role matches [Entity Framework Core](../entity-framework-core/overview.en.md).

**Prerequisites:** Python: modules 01–09; [SQL](../sql/overview.en.md): queries, joins, transactions.

## How to read the track

Read the modules in order: `basics` first in each, then `advanced`, `expert`, the quiz and exercises if wanted. The running example is the database of the "Tea Shop" online store: products, customers, orders.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Python | 3.12+, uv |
| Libraries | SQLAlchemy 2.1, Alembic |
| Database | SQLite; PostgreSQL in Docker |
| Tests | pytest |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## Roadmap

The default level of detail for modules is **4** (theory and self-check, no `code/`), see [levels of detail](../../README.en.md#levels-of-detail).

### Part 1. Fundamentals

- [01 · Engine and connections](modules/01-engine-and-connections/overview.en.md) — `create_engine`, connections, transactions, `text()`
- [02 · Core queries](modules/02-core-queries/overview.en.md) — tables, `select`, `insert`, `update`, parameters
- [03 · ORM mapping](modules/03-orm-mapping/overview.en.md) — `DeclarativeBase`, `Mapped`, `mapped_column`
- [04 · The session](modules/04-session/overview.en.md) — unit of work, identity map, flush and commit
- [05 · Relationships](modules/05-relationships/overview.en.md) — one-to-many, many-to-many, cascades

### Part 2. Advanced topics

- [06 · Loading strategies](modules/06-loading-strategies/overview.en.md) — N+1, `selectinload`, `joinedload`
- [07 · Advanced queries](modules/07-advanced-queries/overview.en.md) — subqueries, CTEs, window functions, upsert
- [08 · Alembic migrations](modules/08-alembic/overview.en.md) — revisions, autogeneration, downgrade, branches
- [09 · Async access](modules/09-asyncio/overview.en.md) — `AsyncSession`, drivers, lazy loading limits
- [10 · Testing](modules/10-testing/overview.en.md) — a transaction per test, a real database in a container

### Part 3. Expert topics

- [11 · Inheritance and custom types](modules/11-inheritance-and-custom-types/overview.en.md) — inheritance strategies, `TypeDecorator`, hybrids
- [12 · Concurrency](modules/12-concurrency/overview.en.md) — isolation levels, locks, row versions
- [13 · Performance and pooling](modules/13-performance-and-pooling/overview.en.md) — bulk operations, the compilation cache, pool settings

## Related tracks

- [Python](../python/overview.en.md)
- [FastAPI](../fastapi/overview.en.md)
- [SQL](../sql/overview.en.md)
- [PostgreSQL](../postgresql/overview.en.md)
- [Entity Framework Core](../entity-framework-core/overview.en.md)

## Sources

- [SQLAlchemy 2.1 documentation](https://docs.sqlalchemy.org/en/21/)
- [Alembic documentation](https://alembic.sqlalchemy.org/en/latest/)
