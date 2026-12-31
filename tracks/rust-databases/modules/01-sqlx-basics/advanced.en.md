---
title: "01 · sqlx: queries and the pool: advanced"
lang: en
track: rust-databases
kind: module
doc: advanced
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 01 · sqlx: queries and the pool: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Errors

The table is the one from the [basics](basics.en.md).

```rust
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().connect(url).await?;

    let duplicate = sqlx::query("INSERT INTO products (name, price) VALUES ($1, $2)")
        .bind("Sencha")
        .bind(1)
        .execute(&pool)
        .await;
    match duplicate {
        Err(sqlx::Error::Database(e)) => println!(
            "unique: {}, code {}, {}",
            e.is_unique_violation(),
            e.code().unwrap_or_default(),
            e.constraint().unwrap_or("-")
        ),
        other => println!("{other:?}"),
    }

    let none = sqlx::query("SELECT 1 FROM products WHERE id = -1").fetch_one(&pool).await;
    println!("row not found: {}", matches!(none, Err(sqlx::Error::RowNotFound)));

    let wrong: Result<i64, _> = sqlx::query_scalar("SELECT price FROM products LIMIT 1")
        .fetch_one(&pool)
        .await;
    println!("{}", wrong.unwrap_err());
    Ok(())
}
```

```text
unique: true, code 23505, products_name_key
row not found: true
error occurred while decoding column 0: mismatched types; Rust type `i64` (as SQL type `INT8`) is not compatible with SQL type `INT4`
```

- A uniqueness violation is recognized without parsing the message text: code `23505` and the constraint name.
- `RowNotFound` is a separate error variant.
- Type `i64` for an `int` column is a read error: sqlx does not widen numbers silently.

## The pool under load

```rust
use sqlx::postgres::PgPoolOptions;
use std::time::Duration;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new()
        .max_connections(1)
        .acquire_timeout(Duration::from_millis(200))
        .connect(url)
        .await?;

    let held = pool.acquire().await?;
    let second = sqlx::query("SELECT 1").execute(&pool).await;
    println!("timed out: {}", matches!(second, Err(sqlx::Error::PoolTimedOut)));

    drop(held);
    let third = sqlx::query("SELECT 1").execute(&pool).await;
    println!("after release: {}", third.is_ok());
    pool.close().await;
    Ok(())
}
```

```text
timed out: true
after release: true
```

With no free connections a query waits no longer than `acquire_timeout`. The pool size is chosen with the server's `max_connections` and the number of application instances in mind.

## Streaming rows and dynamic SQL

```bash
cargo add futures
```

```rust
use futures::TryStreamExt;
use sqlx::postgres::PgPoolOptions;
use sqlx::{QueryBuilder, Row};

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().connect(url).await?;

    let mut rows = sqlx::query("SELECT g FROM generate_series(1, 100000) AS g").fetch(&pool);
    let mut sum = 0_i64;
    while let Some(row) = rows.try_next().await? {
        sum += i64::from(row.get::<i32, _>(0));
    }
    println!("sum: {sum}");

    let mut builder = QueryBuilder::new("SELECT name FROM products WHERE price < ");
    builder.push_bind(1000);
    builder.push(" AND name IN (");
    let mut names = builder.separated(", ");
    for name in ["Sencha", "Puer"] {
        names.push_bind(name);
    }
    builder.push(") ORDER BY name");
    println!("{}", builder.sql().as_str());

    let found: Vec<String> = builder.build_query_scalar().fetch_all(&pool).await?;
    println!("{found:?}");
    Ok(())
}
```

```text
sum: 5000050000
SELECT name FROM products WHERE price < $1 AND name IN ($2, $3) ORDER BY name
["Puer", "Sencha"]
```

- `fetch` yields rows as they arrive and does not collect them all in memory.
- `QueryBuilder` assembles a query with a variable number of parameters. `push` adds text as is: user values go only through `push_bind`.

## Related materials

- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [pgx (Go)](../../../go-databases/modules/02-pgx/overview.en.md)
- [Engine and connections (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [PoolOptions](https://docs.rs/sqlx/0.9/sqlx/pool/struct.PoolOptions.html)
- [QueryBuilder](https://docs.rs/sqlx/0.9/sqlx/struct.QueryBuilder.html)
- [PostgreSQL error codes](https://www.postgresql.org/docs/17/errcodes-appendix.html)
