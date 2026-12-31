---
title: "01 · sqlx: queries and the pool: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 01 · sqlx: queries and the pool: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async](../../../rust/modules/13-async-and-tokio/basics.en.md), [errors](../../../rust/modules/05-error-handling/basics.en.md), [SQL](../../../sql/overview.en.md) basics · **Time:** ~1.5 h

## What this module is about

"Tea Stall" products have to be stored in PostgreSQL: added, searched by price, changed. By the end of the module the reader can:

- connect through a pool;
- run queries with parameters;
- read rows into structs.

## Model: a shared set of connections

Opening a database connection is expensive. A **connection pool** keeps several open and hands them out for the time of a query.

```mermaid
flowchart LR
  A[request 1] --> P[PgPool, max 5]
  B[request 2] --> P
  P --> C1[connection] --> D[(PostgreSQL)]
  P --> C2[connection] --> D
```

## Setup

PostgreSQL in Docker on port 55432:

```bash
docker run --name learn-rustdb -e POSTGRES_PASSWORD=postgres -p 127.0.0.1:55432:5432 -d postgres:17-alpine
cargo new learn && cd learn
cargo add sqlx --features runtime-tokio,postgres,macros
cargo add tokio --features full
```

> ⚠️ Проверить: the `docker run` command was not executed; the examples ran on a temporary PostgreSQL 17 server.

## Writing and reading

```rust
use sqlx::postgres::PgPoolOptions;
use sqlx::{FromRow, Row};

#[derive(Debug, FromRow)]
struct Product {
    id: i64,
    name: String,
    price: i32,
}

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    sqlx::query("DROP TABLE IF EXISTS products CASCADE").execute(&pool).await?;
    sqlx::query(
        "CREATE TABLE products (
             id bigserial PRIMARY KEY, name text NOT NULL UNIQUE, price int NOT NULL)",
    )
    .execute(&pool)
    .await?;

    for (name, price) in [("Sencha", 450), ("Assam", 300), ("Puer", 900)] {
        let row = sqlx::query("INSERT INTO products (name, price) VALUES ($1, $2) RETURNING id")
            .bind(name)
            .bind(price)
            .fetch_one(&pool)
            .await?;
        println!("inserted {name} as {}", row.get::<i64, _>("id"));
    }

    let cheap: Vec<Product> =
        sqlx::query_as("SELECT id, name, price FROM products WHERE price <= $1 ORDER BY name")
            .bind(500)
            .fetch_all(&pool)
            .await?;
    for p in &cheap {
        println!("{} {} {}", p.id, p.name, p.price);
    }

    let missing: Option<Product> = sqlx::query_as("SELECT id, name, price FROM products WHERE id = $1")
        .bind(99_i64)
        .fetch_optional(&pool)
        .await?;
    println!("missing: {missing:?}");

    let done = sqlx::query("UPDATE products SET price = price + 10 WHERE price < $1")
        .bind(500)
        .execute(&pool)
        .await?;
    println!("updated: {}", done.rows_affected());

    let count: i64 = sqlx::query_scalar("SELECT count(*) FROM products").fetch_one(&pool).await?;
    println!("count: {count}");
    Ok(())
}
```

```text
inserted Sencha as 1
inserted Assam as 2
inserted Puer as 3
2 Assam 300
1 Sencha 450
missing: None
updated: 2
count: 3
```

Walkthrough:

- `$1`, `$2` are PostgreSQL parameters; `bind` passes values apart from the text, so [SQL injection](../../../application-security/overview.en.md) through them is impossible.
- `query_as` with `#[derive(FromRow)]` fills a struct by column names.
- `bigserial` reads as `i64`, `int` as `i32`, `text` as `String`.
- `fetch_optional` returns `None` when there is no row.
- `execute` reports the number of affected rows.

| Method | How many rows it expects |
|---|---|
| `execute` | does not read rows |
| `fetch_one` | the first; no rows is an error |
| `fetch_optional` | zero or one |
| `fetch_all` | all at once |
| `fetch` | all one by one |

## When to use

| Criterion | sqlx | The `tokio-postgres` driver |
|---|---|---|
| pool | built in | a separate crate |
| reading into structs | `FromRow` | by hand |
| compile-time query checking | yes | no |
| several databases | PostgreSQL, MySQL, SQLite | PostgreSQL only |

The same in Go: [pgx](../../../go-databases/modules/02-pgx/overview.en.md).

## Try it yourself

<details>
<summary>Remove `bind(500)` from the cheap products query. What happens?</summary>


A database error at run time: no value is passed for `$1`. The compiler does not check a plain `query_as`; that is what the macros of [module 02](../02-checked-queries/overview.en.md) are for.


</details>

<details>
<summary>Add a `stock: i32` field to `Product`. What happens?</summary>


A "column not found" error at run time.


</details>

## Beginner mistakes

- ❌ A new pool per request → ✅ one per application.
- ❌ `format!` with values into SQL → ✅ `bind`.
- ❌ `fetch_one` when there may be no row → ✅ `fetch_optional`.

## Summary

- One pool per application.
- Values go only as parameters.
- The method reflects the expected number of rows.
- Type and name mismatches of plain queries show at run time.

**Next:** how to move these errors to compile time: [module 02](../02-checked-queries/overview.en.md).

## Related materials

- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [pgx (Go)](../../../go-databases/modules/02-pgx/overview.en.md)
- [Engine and connections (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [sqlx](https://docs.rs/sqlx/0.9/sqlx/)
- [query_as](https://docs.rs/sqlx/0.9/sqlx/fn.query_as.html)
- [Pool](https://docs.rs/sqlx/0.9/sqlx/struct.Pool.html)
