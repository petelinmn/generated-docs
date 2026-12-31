---
title: "Rust: databases"
lang: en
track: rust-databases
kind: track
doc: overview
slug: rust-databases
tags: [rust, sqlx, diesel, sea-orm, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: databases

🌐 [Русский](overview.ru.md) · **English**

## In short

There are three common approaches to databases from [Rust](../rust/overview.en.md): write SQL and check it at compile time (sqlx), build queries with types (Diesel) or use an ORM (SeaORM). The track covers all three and what surrounds them: the pool, transactions, migrations, tests.

**Prerequisites:** Rust: modules 01–05, 08, 13; [SQL](../sql/overview.en.md) basics.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is stock and orders of the "Tea Stall" online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Libraries | sqlx 0.9, Diesel, SeaORM; PostgreSQL 17 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `cargo new learn`, add crates with `cargo add`, paste the code into `src/main.rs`, `cargo run` |

> The examples were run on Windows with Rust 1.101.0 (`x86_64-pc-windows-gnullvm`).

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · sqlx: queries and the pool](modules/01-sqlx-basics/overview.en.md) — `PgPool`, parameters, reading rows, errors
- [02 · Compile-time checked queries](modules/02-checked-queries/overview.en.md) — `query!`, `query_as!`, `NULL`, offline data
- [03 · Transactions](modules/03-transactions/overview.en.md) — `begin`, rollback on `Drop`, isolation, retries
- [04 · Migrations](modules/04-migrations/overview.en.md) — `sqlx::migrate!`, order, rollback, zero-downtime changes

### Part 2. Advanced topics

- [05 · Diesel](modules/05-diesel/overview.en.md) — schema, query builder, associations
- [06 · SeaORM](modules/06-sea-orm/overview.en.md) — entities, relations, loading
- [07 · Repositories and layers](modules/07-repositories/overview.en.md) — traits, transaction boundaries
- [08 · Testing](modules/08-testing/overview.en.md) — `#[sqlx::test]`, data isolation

### Part 3. Expert topics

- [09 · Performance](modules/09-performance/overview.en.md) — batches, N+1, the pool, plans
- [10 · Redis and caching](modules/10-redis-and-caching/overview.en.md) — a cache next to the database, invalidation
- [11 · Reliability](modules/11-reliability/overview.en.md) — timeouts, retries, idempotency

## Related tracks

- [Rust](../rust/overview.en.md)
- [Rust: async and Tokio](../rust-async/overview.en.md)
- [Rust: web services](../rust-web/overview.en.md)

## Sources

- [The Rust Programming Language: async](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [sqlx documentation](https://docs.rs/sqlx/0.9/sqlx/)
