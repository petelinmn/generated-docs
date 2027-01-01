---
title: "09 · Performance: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-sqlx-basics/basics.en.md), [PostgreSQL indexes](../../../postgresql/modules/05-indexes/basics.en.md) · **Time:** ~1 h

## What this module is about

The page "My orders" of the "Tea Stall" opened instantly while there were ten orders. Now there are thousands, and the page thinks for a second. By the end of the module the reader can:

- recognize queries in a loop and replace them with one;
- insert thousands of rows fast;
- read a query plan and check the use of an index.

## Model: a trip to the shop

For five groceries one goes once with a list and not five times for one each. The road takes more time than choosing at the shelf. The **road** is the exchange with the database: send, wait, parse. The list is one query for everything. And if the shop has no signs, even one thing is searched for by walking round all shelves: that is a query without an index.

```mermaid
flowchart LR
  A[app] -->|"500 × (query + wait)"| D[(PostgreSQL)]
  B[app] -->|"1 × ANY(500 ids)"| D
```

## Setup

The project of [module 01](../01-sqlx-basics/basics.en.md). The tables: 200 thousand orders and as many items.

```rust
use sqlx::PgPool;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS order_items, orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL, stock int NOT NULL);
         CREATE TABLE orders (id bigserial PRIMARY KEY, customer int NOT NULL, created_at timestamptz NOT NULL);
         CREATE TABLE order_items (order_id bigint NOT NULL REFERENCES orders, product text NOT NULL, quantity int NOT NULL);
         INSERT INTO orders (customer, created_at)
             SELECT n % 5000, timestamptz '2026-01-01' + n * interval '1 minute' FROM generate_series(1, 200000) n;
         INSERT INTO order_items SELECT n, 'Sencha', 1 FROM generate_series(1, 200000) n;
         ANALYZE;",
    )
    .execute(&pool)
    .await?;
    println!("ready");
    Ok(())
}
```

```text
ready
```

The times in the outputs are from one computer, with the database next to the program. Over a network the gap is larger.

## A query in a loop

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

Walkthrough:

- The first way: one query for the list and one more for every order. This is called the **N+1 problem**. Every query is fast, but the waits add up.
- The second: `= ANY($1)` takes an array of numbers, and a `HashMap` sorts the rows by orders.
- [Diesel](../05-diesel/basics.en.md) and [SeaORM](../06-sea-orm/basics.en.md) do the same through `belonging_to` and loaders; they do not forbid a loop with a query inside.

## Inserting thousands of rows

```rust
use sqlx::PgPool;
use std::time::Instant;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    let names: Vec<String> = (0..5000).map(|n| format!("tea {n}")).collect();
    let stocks: Vec<i32> = (0..5000).collect();

    let start = Instant::now();
    for (name, stock) in names.iter().zip(&stocks) {
        sqlx::query("INSERT INTO products (name, stock) VALUES ($1, $2)")
            .bind(name)
            .bind(stock)
            .execute(&pool)
            .await?;
    }
    println!("one by one:         {} ms", start.elapsed().as_millis());

    let start = Instant::now();
    let mut tx = pool.begin().await?;
    for (name, stock) in names.iter().zip(&stocks) {
        sqlx::query("INSERT INTO products (name, stock) VALUES ($1, $2)")
            .bind(name)
            .bind(stock)
            .execute(&mut *tx)
            .await?;
    }
    tx.commit().await?;
    println!("in one transaction: {} ms", start.elapsed().as_millis());

    let start = Instant::now();
    sqlx::query("INSERT INTO products (name, stock) SELECT * FROM UNNEST($1::text[], $2::int[])")
        .bind(&names)
        .bind(&stocks)
        .execute(&pool)
        .await?;
    println!("one query, UNNEST:  {} ms", start.elapsed().as_millis());
    Ok(())
}
```

```text
one by one:         2447 ms
in one transaction: 537 ms
one query, UNNEST:  17 ms
```

Walkthrough:

- One by one: every insertion is a separate transaction, and each time the database waits for the log to be written to disk.
- In one transaction there is one disk write, but still five thousand exchanges.
- `UNNEST` turns two arrays into rows: one exchange and one write. The number of parameters stays two, so the limit of 65535 parameters does not interfere.

## What the database does

```rust
use sqlx::{Connection, PgConnection};

async fn explain(db: &mut PgConnection) -> sqlx::Result<()> {
    let sql = "EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
               SELECT id FROM orders WHERE customer = 42 ORDER BY created_at DESC LIMIT 3";
    let lines: Vec<String> = sqlx::query_scalar(sql).fetch_all(db).await?;
    println!("{}\n", lines.join("\n"));
    Ok(())
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let mut db = PgConnection::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::query("SET max_parallel_workers_per_gather = 0").execute(&mut db).await?; // a shorter plan
    explain(&mut db).await?;
    sqlx::query("CREATE INDEX orders_customer_time ON orders (customer, created_at DESC)").execute(&mut db).await?;
    explain(&mut db).await?;
    Ok(())
}
```

```text
Limit (actual rows=3 loops=1)
  ->  Sort (actual rows=3 loops=1)
        Sort Key: created_at DESC
        Sort Method: top-N heapsort  Memory: 25kB
        ->  Seq Scan on orders (actual rows=40 loops=1)
              Filter: (customer = 42)
              Rows Removed by Filter: 199960

Limit (actual rows=3 loops=1)
  ->  Index Scan using orders_customer_time on orders (actual rows=3 loops=1)
        Index Cond: (customer = 42)
```

Walkthrough:

- `EXPLAIN (ANALYZE)` runs the query and shows the steps; they are best read from the inside out.
- Before the index: a `Seq Scan` looked through all 200 thousand rows, discarded almost all and sorted the rest.
- After: an `Index Scan` took the three needed rows right in the needed order. There is no sort, because the index is already ordered by `(customer, created_at DESC)`.

The experiment uses one connection and not a pool: `SET` acts only on the connection where it ran.

More about plans: the [PostgreSQL module](../../../postgresql/modules/09-performance-explain/overview.en.md).

## When to use

| Technique | Gain | Price |
|---|---|---|
| one query instead of a loop | enormous | a little code |
| an index | enormous on large tables | slower writes, space |
| bulk insertion | tens of times | harder to tell which row is bad |
| a cache | large | [stale data](../../overview.en.md) |

## Try it yourself

<details>
<summary>Change the order of the index columns to `(created_at, customer)`. Does it help?</summary>


Hardly: the customer's rows are scattered over the whole index and do not lie side by side.


</details>

<details>
<summary>Add a duplicate to the array of names and a `UNIQUE` constraint. How many rows does `UNNEST` insert?</summary>


None: a query runs as a whole or not at all. `ON CONFLICT DO NOTHING` helps.


</details>

## Beginner mistakes

- ❌ A `fetch` in a loop → ✅ `ANY($1)` or a `JOIN`.
- ❌ Loading everything and filtering in Rust → ✅ `WHERE` and `LIMIT`.
- ❌ An index on every column → ✅ for particular queries.

## Summary

- Count the trips to the database.
- A batch is cheaper than a loop.
- A plan shows whether an index works.

**Next:** how not to go to the database for the same thing: [module 10](../10-redis-and-caching/overview.en.md).

## Related materials

- [SQLx basics](../01-sqlx-basics/overview.en.md)
- [EXPLAIN and performance](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md)
- [Loading strategies (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)

## Sources

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [SQLx FAQ: bulk insert](https://github.com/launchbadge/sqlx/blob/main/FAQ.md#how-can-i-bind-an-array-to-a-values-clause-how-can-i-do-bulk-inserts)
