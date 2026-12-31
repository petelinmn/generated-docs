---
title: "09 · Performance"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 09-performance
part: 3
levels: [1, 2, 3, 4]
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Performance

🌐 [Русский](overview.ru.md) · **English**

> Slow data access almost always means extra trips to the database or a query without a suitable index, and not a slow Rust.

## In short

The module compares queries in a loop and in a batch, shows reading a plan, `COPY`, choosing the pool size and paging.

## Key ideas

- Every query costs a network exchange and, outside a transaction, a disk write.
- One query with `= ANY($1)` replaces five hundred.
- A plan shows what the database actually does.
- A large pool does not speed up an overloaded database.
- First a measurement, then a change.

## Minimal example

```rust
use sqlx::PgPool;
use std::collections::HashMap;
use std::time::Instant;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    let orders: Vec<i64> = sqlx::query_scalar("SELECT id FROM orders ORDER BY id LIMIT 500").fetch_all(&pool).await?;
    sqlx::query("CREATE INDEX IF NOT EXISTS items_order ON order_items (order_id)").execute(&pool).await?;

    let start = Instant::now();
    let mut total = 0;
    for order in &orders {
        let items: Vec<(String, i32)> =
            sqlx::query_as("SELECT product, quantity FROM order_items WHERE order_id = $1")
                .bind(order)
                .fetch_all(&pool)
                .await?;
        total += items.len();
    }
    println!("501 queries: {total} items, {} ms", start.elapsed().as_millis());

    let start = Instant::now();
    let rows: Vec<(i64, String, i32)> =
        sqlx::query_as("SELECT order_id, product, quantity FROM order_items WHERE order_id = ANY($1)")
            .bind(&orders)
            .fetch_all(&pool)
            .await?;
    let mut by_order: HashMap<i64, Vec<(String, i32)>> = HashMap::new();
    for (order, product, quantity) in rows {
        by_order.entry(order).or_default().push((product, quantity));
    }
    println!("2 queries:   {} orders, {} ms", by_order.len(), start.elapsed().as_millis());
    Ok(())
}
```

```text
501 queries: 500 items, 193 ms
2 queries:   500 orders, 4 ms
```

## When to use it and when not

| Symptom | What to check |
|---|---|
| the time grows with the number of rows in the response | queries in a loop |
| one query is slow | the plan and the index |
| slow only under load | the pool, locks |
| a long data load | `UNNEST`, `COPY` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a query in a loop, bulk insertion, an index and a plan |
| [2. Advanced](advanced.en.md) | `COPY`, the pool size, pages without `OFFSET` |
| [3. Expert](expert.en.md) | prepared statements, pipelining, reading as a stream, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 09-performance level 5` |
| 6. Tests | not created yet — `/learn rust-databases 09-performance level 6` |

## Related materials

- [SQLx basics](../01-sqlx-basics/overview.en.md)
- [EXPLAIN and performance](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md)
- [Loading strategies (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [13 · Performance and pooling (SQLAlchemy)](../../../sqlalchemy/modules/13-performance-and-pooling/overview.en.md)
- [09 · Bulk operations and performance (Go databases)](../../../go-databases/modules/09-bulk-and-performance/overview.en.md)
