---
title: "01 · sqlx: queries and the pool"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 01-sqlx-basics
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 01 · sqlx: queries and the pool

🌐 [Русский](overview.ru.md) · **English**

> sqlx is an asynchronous library: SQL is written by hand, values are passed as parameters, rows are read into Rust types.

## In short

The module covers the connection pool, the ways of getting a result and database errors.

## Key ideas

- A `PgPool` is created once and cloned freely.
- Values are passed with `bind`, not put into the text.
- The method is chosen by the expected number of rows.
- `FromRow` fills a struct by column names.
- Database errors can be told apart by code and constraint.

## Minimal example

```rust
let products: Vec<Product> = sqlx::query_as("SELECT id, name, price FROM products WHERE price <= $1")
    .bind(500)
    .fetch_all(&pool)
    .await?;
```

## When to use it and when not

| Task | Tool |
|---|---|
| SQL under your control | sqlx |
| queries built with types | Diesel |
| entities and relations without SQL | SeaORM |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the pool, parameters, reading rows |
| [2. Advanced](advanced.en.md) | database errors, pool settings, streaming rows |
| [3. Expert](expert.en.md) | prepared statements, types, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 01-sqlx-basics level 5` |
| 6. Tests | not created yet — `/learn rust-databases 01-sqlx-basics level 6` |

## Related materials

- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [pgx (Go)](../../../go-databases/modules/02-pgx/overview.en.md)
- [Engine and connections (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
