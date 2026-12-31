---
title: "05 · Diesel: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · Diesel: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Sync or async

| | `diesel` | `diesel-async` |
|---|---|---|
| PostgreSQL driver | `libpq` (C) | `tokio-postgres` (Rust) |
| in an async service | through `spawn_blocking` or `deadpool-diesel` | directly |
| query pipelining | no | yes, with a shared `&conn` |
| `diesel_migrations` | directly | through the `AsyncMigrationHarness` wrapper |

## A connection pool

The `deadpool` feature of the `diesel-async` crate (`bb8` and `mobc` exist too):

```rust
use diesel::prelude::*;
use diesel_async::pooled_connection::{AsyncDieselConnectionManager, deadpool::Pool};
use diesel_async::{AsyncPgConnection, RunQueryDsl};

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, note -> Nullable<Text>, }
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let manager = AsyncDieselConnectionManager::<AsyncPgConnection>::new(url);
    let pool = Pool::builder(manager).max_size(5).build()?;

    let mut conn = pool.get().await?;
    println!("{}", products::table.count().get_result::<i64>(&mut conn).await?);
    Ok(())
}
```

```text
2
```

## Tools

| `diesel_cli` command | Action |
|---|---|
| `diesel setup` | create the database and the migrations folder |
| `diesel migration generate name` | a pair of files `up.sql` and `down.sql` |
| `diesel migration run` | apply and update `schema.rs` |
| `diesel print-schema` | print `table!` from the database |

> ⚠️ Verify: the `diesel_cli` commands are given from the documentation and were not run; in the examples the schema is written by hand.

## Type mapping

| PostgreSQL | Diesel | Rust |
|---|---|---|
| `bigint` | `Int8` | `i64` |
| `integer` | `Int4` | `i32` |
| `text` | `Text` | `String` |
| `timestamptz` | `Timestamptz` | `chrono::DateTime<Utc>` |
| `numeric` | `Numeric` | `bigdecimal::BigDecimal` |
| `uuid` | `Uuid` | `uuid::Uuid` |
| `jsonb` | `Jsonb` | `serde_json::Value` |

Types from other crates are enabled with the features `chrono`, `numeric`, `uuid`, `serde_json`.

## Gotchas

- `check_for_backend(diesel::pg::Pg)` makes messages clearer: the field with the wrong type is named, not the whole query.
- `AsChangeset` skips fields with the value `None`. Writing `NULL` takes `Option<Option<T>>` or `treat_none_as_null = true`.
- Tables wider than 32 columns need the feature `64-column-tables` or bigger, and the build slows down.
- `Queryable` without `Selectable` matches fields **by order**. Two neighbouring columns of one type can be swapped without an error.
- `delete(table)` without a filter deletes everything, and the compiler does not object.

## Interview questions

<details>
<summary>How does Diesel check queries without a database?</summary>


With types built from `table!`.


</details>

<details>
<summary>What if `table!` differs from the database?</summary>


An error appears at run time, so the schema is generated.


</details>

<details>
<summary>Why another struct for inserting?</summary>


A new row has no values created by the database.


</details>

<details>
<summary>How does Diesel avoid N+1?</summary>


Associations are loaded explicitly: `belonging_to` makes one query for the whole list.


</details>

<details>
<summary>How to build a query with optional filters?</summary>


`into_boxed()`.


</details>

<details>
<summary>What does `optional()` do?</summary>


Turns `NotFound` into `None`.


</details>

<details>
<summary>Can ordinary Diesel be used in axum?</summary>


Yes, but its calls block the thread: they are moved to `spawn_blocking`.


</details>

<details>
<summary>How to write `NULL` through `AsChangeset`?</summary>


`Option<Option<T>>` or `treat_none_as_null`.


</details>

<details>
<summary>When does `transaction` roll back?</summary>


When the closure returned `Err` or its future was dropped.


</details>

<details>
<summary>What is dangerous about `sql_query`?</summary>


The compiler checks neither the text nor the types.


</details>

## Code review checklist

- `schema.rs` is generated, not edited by hand.
- `as_select()` and `check_for_backend` are present.
- No queries in a loop.
- `sql_query` is covered by a test, values go through `bind`.
- `update` and `delete` have a filter.

## Related materials

- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [Transactions](../03-transactions/overview.en.md)
- [Migrations](../04-migrations/overview.en.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.en.md)
- [Core queries (SQLAlchemy)](../../../sqlalchemy/modules/02-core-queries/overview.en.md)

## Sources

- [diesel-async](https://docs.rs/diesel-async/0.10/diesel_async/)
- [diesel_cli](https://github.com/diesel-rs/diesel/tree/main/diesel_cli)
- [AsChangeset](https://docs.rs/diesel/2/diesel/query_builder/trait.AsChangeset.html)
