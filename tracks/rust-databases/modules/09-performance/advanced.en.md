---
title: "09 · Performance: advanced"
lang: en
track: rust-databases
kind: module
doc: advanced
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## COPY

PostgreSQL has a separate mode for loading files: a stream of rows without parsing SQL.

```rust
use sqlx::PgPool;
use std::time::Instant;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    let text: String = (0..100_000).map(|n| format!("tea {n}\t{n}\n")).collect();

    let start = Instant::now();
    let mut db = pool.acquire().await?;
    let mut copy = db.copy_in_raw("COPY products (name, stock) FROM STDIN").await?;
    copy.send(text.as_bytes()).await?;
    println!("{} rows, {} ms", copy.finish().await?, start.elapsed().as_millis());
    Ok(())
}
```

```text
100000 rows, 246 ms
```

Tabs, line breaks and `\` in values must be escaped, so for foreign data one takes the CSV format and the `csv` crate. `COPY` has no `ON CONFLICT`: load into a temporary table, then `INSERT … SELECT … ON CONFLICT`.

## The pool size

```rust
use sqlx::postgres::PgPoolOptions;
use std::time::Instant;
use tokio::task::JoinSet;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    for size in [1, 5, 20] {
        let pool = PgPoolOptions::new().max_connections(size).min_connections(size).connect(url).await?;
        let mut requests = JoinSet::new();
        let start = Instant::now();
        for _ in 0..40 {
            let pool = pool.clone();
            requests.spawn(async move { sqlx::query("SELECT pg_sleep(0.02)").execute(&pool).await });
        }
        while let Some(result) = requests.join_next().await {
            result.unwrap()?;
        }
        println!("{size} connections: {} ms", start.elapsed().as_millis());
        pool.close().await;
    }
    Ok(())
}
```

```text
1 connections: 1310 ms
5 connections: 249 ms
20 connections: 64 ms
```

The query here only sleeps, so twenty connections are useful. Real queries occupy the processor and the disk: when there are more connections than the database can execute at once, they merely disturb each other. One starts small, about two or three per database core for **all** instances of the service, and raises the number if waiting for a connection is visible while the database is not loaded.

Check the product: 10 instances × 20 connections = 200, while `max_connections` is 100 by default.

## Pages

```rust
use sqlx::{Connection, PgConnection};
use std::time::Instant;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let mut db = PgConnection::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;

    let start = Instant::now();
    let page: Vec<i64> = sqlx::query_scalar("SELECT id FROM orders ORDER BY id LIMIT 3 OFFSET 190000")
        .fetch_all(&mut db)
        .await?;
    println!("OFFSET: {page:?}, {} us", start.elapsed().as_micros());

    let start = Instant::now();
    let page: Vec<i64> = sqlx::query_scalar("SELECT id FROM orders WHERE id > $1 ORDER BY id LIMIT 3")
        .bind(190_000_i64) // the last id of the previous page
        .fetch_all(&mut db)
        .await?;
    println!("keyset: {page:?}, {} us", start.elapsed().as_micros());
    Ok(())
}
```

```text
OFFSET: [190001, 190002, 190003], 32833 us
keyset: [190001, 190002, 190003], 884 us
```

`OFFSET` reads and throws away 190 thousand rows. The condition "after the last number" (**keyset**) gets straight to the right place of the index and does not show a row twice if a new one was added between the queries. The price: one cannot jump to page 57. When sorting by a non-unique column a pair is compared: `(created_at, id) < ($1, $2)`.

## Related materials

- [SQLx basics](../01-sqlx-basics/overview.en.md)
- [EXPLAIN and performance](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md)
- [Loading strategies (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)

## Sources

- [PostgreSQL: COPY](https://www.postgresql.org/docs/17/sql-copy.html)
- [PgConnection::copy_in_raw](https://docs.rs/sqlx/0.9.1/sqlx/struct.PgConnection.html#method.copy_in_raw)
- [Use the index, Luke: no offset](https://use-the-index-luke.com/no-offset)
