---
title: "08 · Alembic migrations"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 08-alembic
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Alembic migrations

🌐 [Русский](overview.ru.md) · **English**

> Alembic keeps the history of a database schema as a chain of Python files. Each file can move to a new version and come back.

## In short

The module takes the table `tea` from the first revision to a merge of branches: autogeneration, a column for a filled table, renaming without losing data, an index without stopping writes.

## Key ideas

- A revision knows the previous one: this makes a chain from `base` to `head`.
- The number of the current version is kept in the database itself, in the table `alembic_version`.
- Autogeneration compares models with the database and writes a draft, which a human reads.
- It sees a rename as a removal and an addition.
- An update without downtime takes several releases.

## Minimal example

```bash
alembic init migrations                          # once per project
alembic revision --autogenerate -m "create tea"  # a draft from the models
alembic upgrade head                             # apply
alembic downgrade -1                             # go one step back
```

The full example with the setup is in [the basics](basics.en.md).

## When to use it and when not

| Task | Solution |
|---|---|
| an application on SQLAlchemy | Alembic |
| a one-off script or a test | `create_all()` |
| Django | its own migrations |
| a database shared by several languages | a tool on SQL: Flyway, goose |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | revisions, autogeneration, upgrade and downgrade |
| [2. Advanced](advanced.en.md) | PostgreSQL, renaming, an index without a lock, data |
| [3. Expert](expert.en.md) | branches, migration tests, a release without downtime, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 08-alembic level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 08-alembic level 6` |

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Django models and migrations](../../../django/modules/03-models-and-migrations/overview.en.md)
- [EF Core migrations](../../../entity-framework-core/modules/06-migrations/overview.en.md)
- [Migrations in production](../../../entity-framework-core/modules/18-migrations-in-production/overview.en.md)
- [Migrations in Rust](../../../rust-databases/modules/04-migrations/overview.en.md)
- [07 · Migrations (Go databases)](../../../go-databases/modules/07-migrations/overview.en.md)
