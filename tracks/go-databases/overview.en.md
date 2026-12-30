---
title: "Go: databases"
lang: en
track: go-databases
kind: track
doc: overview
slug: go-databases
tags: [golang, database-sql, pgx, sqlc, gorm, migrations]
versions: "Go 1.27, pgx 5.14, sqlc 1.32, GORM 1.31"
default_level: 4
status: draft
updated: 2026-12-30
---

# Go: databases

🌐 [Русский](overview.ru.md) · **English**

## In short

In [Go](../golang/overview.en.md) a relational database is accessed in three ways: write SQL and scan rows (`database/sql`, pgx), generate typed code from SQL (sqlc) or use an ORM (GORM). The track compares them on one task and covers the pool, transactions and migrations. [Module 13 of the Go track](../golang/modules/13-databases/overview.en.md) is the first look.

**Prerequisites:** Go: modules 01–07 and 10; [SQL](../sql/overview.en.md).

## How to read the track

Read the modules in order: `basics` first in each, then `advanced`, `expert`, the quiz and exercises if wanted. The running example is the database of the "Tea Shop" online store.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| SDK | Go 1.27 |
| Libraries | pgx 5.14, sqlc 1.32, GORM 1.31, goose |
| Database | PostgreSQL in Docker |
| Tests | `testing`, testcontainers-go |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## Roadmap

The default level of detail for modules is **4** (theory and self-check, no `code/`), see [levels of detail](../../README.en.md#levels-of-detail).

### Part 1. Fundamentals

- [01 · database/sql](modules/01-database-sql/overview.en.md) — drivers, queries, `Scan`, `NULL`, closing rows
- [02 · pgx](modules/02-pgx/overview.en.md) — the native PostgreSQL interface, types, `CollectRows`
- [03 · Pool and context](modules/03-pool-and-context/overview.en.md) — pool size, connection lifetime, timeouts
- [04 · Transactions](modules/04-transactions/overview.en.md) — boundaries, isolation, retry on conflict

### Part 2. Advanced topics

- [05 · sqlc](modules/05-sqlc/overview.en.md) — code from SQL queries and a schema
- [06 · GORM](modules/06-gorm/overview.en.md) — models, associations, hooks, hidden queries
- [07 · Migrations](modules/07-migrations/overview.en.md) — goose and golang-migrate, zero-downtime changes
- [08 · Testing](modules/08-testing/overview.en.md) — a real database in a container, test isolation

### Part 3. Expert topics

- [09 · Bulk operations and performance](modules/09-bulk-and-performance/overview.en.md) — `COPY`, batches, query plans, N+1
- [10 · The data access layer](modules/10-design/overview.en.md) — repository, interfaces, transactions across layers
- [11 · Redis and caching](modules/11-redis-and-caching/overview.en.md) — the go-redis client, cache-aside, stampede

## Related tracks

- [Go](../golang/overview.en.md)
- [Go: web services](../go-web/overview.en.md)
- [SQL](../sql/overview.en.md)
- [PostgreSQL](../postgresql/overview.en.md)
- [Redis](../redis/overview.en.md)

## Sources

- [database/sql](https://pkg.go.dev/database/sql)
- [pgx](https://pkg.go.dev/github.com/jackc/pgx/v5)
- [sqlc documentation](https://docs.sqlc.dev/en/latest/)
- [GORM guides](https://gorm.io/docs/)
