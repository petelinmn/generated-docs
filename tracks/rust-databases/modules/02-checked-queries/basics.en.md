---
title: "02 · Compile-time checked queries: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 02 · Compile-time checked queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-sqlx-basics/basics.en.md) · **Time:** ~1.5 h

## What this module is about

A plain query of [module 01](../01-sqlx-basics/basics.en.md) fails only at run time: a column was renamed, and a customer is the one to tell you. By the end of the module the reader can:

- write checked queries;
- read checking errors;
- work with `NULL`.

## Model: the compiler asks the database

A **macro** is code that runs during compilation and produces other code ([Rust module 17](../../../rust/modules/17-macros/overview.en.md)).

```mermaid
flowchart LR
  S["query!(...) in source"] --> M[macro at build time]
  M -->|describe| D[(database from DATABASE_URL)]
  D -->|column and parameter types| M
  M --> C[typed Rust code]
```

The database is needed only to describe a query: the queries themselves are not executed during the build.

## Setup

PostgreSQL and the project are as in [module 01](../01-sqlx-basics/basics.en.md). The macros need the `DATABASE_URL` environment variable **at build time**:

```bash
export DATABASE_URL=postgres://postgres:postgres@127.0.0.1:55432/postgres
```

The schema has to exist first. This program creates it:

```rust
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().connect(url).await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS products CASCADE;
         CREATE TABLE products (
             id          bigserial PRIMARY KEY,
             name        text NOT NULL UNIQUE,
             price       int  NOT NULL,
             description text
         );
         INSERT INTO products (name, price, description)
         VALUES ('Sencha', 450, 'green'), ('Assam', 300, NULL);",
    )
    .execute(&pool)
    .await?;
    println!("schema ready");
    Ok(())
}
```

```text
schema ready
```

## Checked queries

```rust
use sqlx::postgres::PgPoolOptions;

#[derive(Debug)]
struct Product {
    name: String,
    price: i32,
    description: Option<String>,
}

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let pool = PgPoolOptions::new().connect(&std::env::var("DATABASE_URL").unwrap()).await?;

    let row = sqlx::query!("SELECT id, name, description FROM products WHERE price > $1", 400)
        .fetch_one(&pool)
        .await?;
    println!("{} {} {:?}", row.id, row.name, row.description);

    let products = sqlx::query_as!(Product, "SELECT name, price, description FROM products ORDER BY id")
        .fetch_all(&pool)
        .await?;
    for product in products {
        println!("{product:?}");
    }

    let count = sqlx::query_scalar!(r#"SELECT count(*) AS "count!" FROM products"#)
        .fetch_one(&pool)
        .await?;
    println!("count: {count}");
    Ok(())
}
```

```text
1 Sencha Some("green")
Product { name: "Sencha", price: 450, description: Some("green") }
Product { name: "Assam", price: 300, description: None }
count: 2
```

Walkthrough:

- Arguments go straight into the macro, no `bind` needed.
- `query!` creates an anonymous struct with a field per column; `query_as!` fills a named one.
- `description` allows `NULL`, so its type is `Option<String>`.
- The database does not declare `count(*)` as `NOT NULL`; the `!` suffix in the alias says there is always a value.

`query_as!` does not use `FromRow`: struct fields are checked at build time by name and type.

## What gets caught

No such column:

```rust
#[tokio::main]
async fn main() {
    let _ = sqlx::query!("SELECT id, title FROM products");
}
```

```text
error: error returned from database: column "title" does not exist at line 3721
 --> src/main.rs:3:13
  |
3 |     let _ = sqlx::query!("SELECT id, title FROM products");
  |             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: this error originates in the macro `$crate::sqlx_macros::expand_query` which comes from the expansion of the macro `sqlx::query` (in Nightly builds, run with -Z macro-backtrace for more info)
```

A forgotten `NULL`:

```rust
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let pool = PgPoolOptions::new().connect(&std::env::var("DATABASE_URL").unwrap()).await?;
    let row = sqlx::query!("SELECT description FROM products WHERE id = $1", 1_i64)
        .fetch_one(&pool)
        .await?;
    let text: String = row.description;
    println!("{text}");
    Ok(())
}
```

```text
error[E0308]: mismatched types
 --> src/main.rs:9:24
  |
9 |     let text: String = row.description;
  |               ------   ^^^^^^^^^^^^^^^ expected `String`, found `Option<String>`
  |               |
  |               expected due to this
  |
  = note: expected struct `String`
               found enum `Option<String>`
help: consider using `Option::expect` to unwrap the `Option<std::string::String>` value, panicking if the value is an `Option::None`
  |
9 |     let text: String = row.description.expect("REASON");
  |                                       +++++++++++++++++
```

A wrong parameter type:

```rust
#[tokio::main]
async fn main() {
    let _ = sqlx::query!("SELECT id FROM products WHERE price > $1", "cheap");
}
```

```text
error[E0308]: mismatched types
 --> src/main.rs:3:70
  |
3 |     let _ = sqlx::query!("SELECT id FROM products WHERE price > $1", "cheap");
  |                                                                      ^^^^^^^
  |                                                                      |
  |                                                                      expected `i32`, found `&str`
  |                                                                      expected due to the type of this binding
```

## When to use

| Criterion | `query` | `query!` |
|---|---|---|
| database at build time | not needed | needed, or offline data |
| an SQL error | at run time | at build time |
| dynamic text | yes | no |
| build time | shorter | longer |

In Go a similar role belongs to [sqlc](../../../go-databases/modules/05-sqlc/overview.en.md), which generates files instead of using a macro.

## Try it yourself

<details>
<summary>Add an `id: i64` field to `Product` without changing the query. What happens?</summary>


A build error: the query returns no column for the field.


</details>

<details>
<summary>Remove `!` from `"count!"`. What is printed?</summary>


The type becomes `Option<i64>`, and `println!("{count}")` does not compile.


</details>

## Beginner mistakes

- ❌ Putting `!` where `NULL` is possible → ✅ you get a decoding error at run time.
- ❌ Building against a database with another schema → ✅ the build database must follow the migrations.
- ❌ Dynamic SQL in `query!` → ✅ the macro needs a literal.

## Summary

- The check happens at build time.
- Types come from the database.
- `NULL` is reflected in `Option`.
- A database or a saved description is needed.

**Next:** several queries as one whole: [module 03](../03-transactions/overview.en.md).

## Related materials

- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [Transactions](../03-transactions/overview.en.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.en.md)
- [Macros (Rust)](../../../rust/modules/17-macros/overview.en.md)

## Sources

- [query!](https://docs.rs/sqlx/0.9/sqlx/macro.query.html)
- [query_as!](https://docs.rs/sqlx/0.9/sqlx/macro.query_as.html)
- [Offline mode](https://github.com/launchbadge/sqlx/blob/main/sqlx-cli/README.md)
