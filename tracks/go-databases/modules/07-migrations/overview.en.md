---
title: "07 · Migrations"
lang: en
track: go-databases
kind: module
doc: overview
slug: 07-migrations
part: 2
levels: [1, 2, 3, 4]
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Migrations

🌐 [Русский](overview.ru.md) · **English**

> A migration is a file with a schema change that is applied to all databases equally and exactly once.

## In short

The module keeps the schema of the stall's database in SQL files: goose and golang-migrate, running from the program, changes without stopping sales.

## Key ideas

- Files go in order and are kept in Git next to the code.
- An applied migration is not edited: the next one is written.
- The old and the new versions of the program work with one schema for a while.
- `ALTER TABLE` may wait for another transaction, and everybody queues up behind it.
- Large data is moved in portions.

## Minimal example

```sql
-- +goose Up
CREATE TABLE teas (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name  text NOT NULL UNIQUE,
    price int  NOT NULL CHECK (price > 0)
);

-- +goose Down
DROP TABLE teas;
```

```bash
export GOOSE_DRIVER=postgres GOOSE_MIGRATION_DIR=migrations
export GOOSE_DBSTRING="postgres://postgres:postgres@127.0.0.1:55432/migrate_cli"
goose up
goose status
goose down
```

```text
OK   00001_create_teas.sql (5ms)
OK   00002_add_origin.sql (5ms)
goose: successfully migrated database to version: 2
    Applied At                  Migration
    =======================================
    Thu Dec 31 12:00:00 2026 -- 00001_create_teas.sql
    Thu Dec 31 12:00:00 2026 -- 00002_add_origin.sql
OK   00002_add_origin.sql (5ms)
```

## When to use it and when not

| Task | Choice |
|---|---|
| a Go service, SQL by hand | goose or golang-migrate |
| the schema is described as a whole, a program looks for the difference | Atlas |
| [GORM](../06-gorm/overview.en.md) creates tables | `AutoMigrate` for a trial, migrations for production |
| a temporary database of a test | the same set of migrations |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | goose, files, running from a program |
| [2. Advanced](advanced.en.md) | locks, expand and contract, moving data |
| [3. Expert](expert.en.md) | dangerous changes, migrations in Go, rights, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 07-migrations level 5` |
| 6. Tests | not created yet — `/learn go-databases 07-migrations level 6` |

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Alembic](../../../sqlalchemy/modules/08-alembic/overview.en.md)
- [Migrations in Rust](../../../rust-databases/modules/04-migrations/overview.en.md)
