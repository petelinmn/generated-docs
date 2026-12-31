---
title: "11 · Reliability: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 11 · Reliability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [transactions](../03-transactions/basics.en.md), [timeouts](../../../rust-async/modules/05-timeouts-and-shutdown/basics.en.md) · **Time:** ~1 h

## What this module is about

At night the database of the "Tea Stall" was restarted for ten seconds. In the morning there were customers charged twice and a service that never came back to life. By the end of the module the reader can:

- limit waiting for the database;
- tell a temporary failure from a real error;
- make a write that is safe to repeat.

## Model: an application with a number

You sent an application by post, and there is no answer. Did it arrive? It can be sent again, but then it is considered twice. The way out is to put your own number on it. Having received a second one with the same number, the office says "already have it". The sender chooses the number, and **before** the first sending.

```mermaid
sequenceDiagram
  participant A as app
  participant D as database
  A->>D: INSERT key=order-7
  D--xA: the answer is lost
  A->>D: INSERT key=order-7 (retry)
  D-->>A: already exists: payment 1
```

An operation is **idempotent** if repeating it does not change the result.

## Setup

The project and the database of [module 01](../01-sqlx-basics/basics.en.md).

## Limits

```rust
use sqlx::postgres::{PgConnectOptions, PgPoolOptions};
use std::time::{Duration, Instant};

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let options: PgConnectOptions = "postgres://postgres:postgres@127.0.0.1:55432/postgres".parse()?;
    let options = options.application_name("tea-stall").options([
        ("statement_timeout", "300ms"),
        ("lock_timeout", "100ms"),
        ("idle_in_transaction_session_timeout", "5s"),
    ]);
    let pool = PgPoolOptions::new()
        .max_connections(2)
        .acquire_timeout(Duration::from_millis(200)) // waiting for a free connection
        .connect_with(options)
        .await?;

    let error = sqlx::query("SELECT pg_sleep(10)").execute(&pool).await.unwrap_err();
    println!("long query: {}", error.as_database_error().unwrap().message());

    let _first = pool.begin().await?;
    let _second = pool.begin().await?;
    let start = Instant::now();
    let error = pool.acquire().await.unwrap_err();
    println!("no connection: {error}, waited less than a second: {}", start.elapsed().as_secs() < 1);
    Ok(())
}
```

```text
long query: canceling statement due to statement timeout
no connection: pool timed out while waiting for an open connection, waited less than a second: true
```

Walkthrough:

- `statement_timeout` is the limit of one query; the server itself enforces it. `lock_timeout` is the wait for a foreign lock.
- `idle_in_transaction_session_timeout` closes a forgotten transaction that holds locks.
- `acquire_timeout` is how long to wait for a free connection. The default is 30 seconds: too much for a web request.
- `application_name` is visible to the administrator in the list of connections.

## A Tokio timeout does not stop the server

```rust
use sqlx::PgPool;
use std::time::Duration;

const RUNNING: &str = "SELECT count(*) FROM pg_stat_activity
                       WHERE state = 'active' AND query LIKE 'SELECT pg_sleep(1.5)%'";

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    let slow = sqlx::query("SELECT pg_sleep(1.5)").execute(&pool);
    println!("timeout: {}", tokio::time::timeout(Duration::from_millis(100), slow).await.is_err());

    let running: i64 = sqlx::query_scalar(RUNNING).fetch_one(&pool).await?;
    println!("still running on the server: {running}");
    Ok(())
}
```

```text
timeout: true
still running on the server: 1
```

The program stopped waiting, while PostgreSQL goes on working. Under load abandoned queries pile up. So the server limit is mandatory, and the Tokio timeout is set slightly larger, for the case of a lost connection.

## A write that may be repeated

```rust
use sqlx::PgPool;

/// Returns the number of the payment and whether it is new.
async fn pay(pool: &PgPool, key: &str, amount: i32) -> sqlx::Result<(i64, bool)> {
    let created: Option<i64> = sqlx::query_scalar(
        "INSERT INTO payments (key, amount) VALUES ($1, $2) ON CONFLICT (key) DO NOTHING RETURNING id",
    )
    .bind(key)
    .bind(amount)
    .fetch_optional(pool)
    .await?;
    if let Some(id) = created {
        return Ok((id, true));
    }
    let id = sqlx::query_scalar("SELECT id FROM payments WHERE key = $1").bind(key).fetch_one(pool).await?;
    Ok((id, false))
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS payments;
         CREATE TABLE payments (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                                key text NOT NULL UNIQUE, amount int NOT NULL);",
    )
    .execute(&pool)
    .await?;

    let (first, second) = tokio::join!(pay(&pool, "order-7", 450), pay(&pool, "order-7", 450));
    let (first, second) = (first?, second?);
    println!("same payment: {}, created once: {}", first.0 == second.0, first.1 != second.1);
    let rows: i64 = sqlx::query_scalar("SELECT count(*) FROM payments").fetch_one(&pool).await?;
    println!("rows: {rows}");
    Ok(())
}
```

```text
same payment: true, created once: true
rows: 1
```

Walkthrough:

- The key is unique. `ON CONFLICT DO NOTHING` does not consider a repeat an error and returns no rows.
- Two simultaneous calls got the same payment, created once. The second `INSERT` waited for the first.
- "First check with a `SELECT`, then insert" does not work: another one manages to insert between the steps.

## When to use

| Operation | Idempotent? | How to make it so |
|---|---|---|
| `SELECT` | yes | — |
| `UPDATE … SET status = 'paid'` | yes | — |
| `UPDATE … SET stock = stock - 1` | no | record a movement with a key |
| `INSERT` | no | a unique key |
| `DELETE WHERE id = …` | yes | — |

## Try it yourself

<details>
<summary>Remove `UNIQUE` from the column `key`. What changes?</summary>


`ON CONFLICT (key)` finds no matching constraint, and the query fails.


</details>

<details>
<summary>Repeat `pay` with the same key but another amount. What is returned?</summary>


The old payment with the old amount. Real code must compare the amount and report a client error.


</details>

## Beginner mistakes

- ❌ Retrying any error → ✅ only temporary ones.
- ❌ Relying on the Tokio timeout → ✅ `statement_timeout` as well.
- ❌ Creating a new key on a retry → ✅ one key per intention.

## Summary

- Every wait is limited.
- A retry is safe if the write is idempotent.
- The database guarantees uniqueness and not a check in code.

The track is complete. Neighbouring topics: [Rust: web services](../../../rust-web/overview.en.md), [PostgreSQL](../../../postgresql/overview.en.md).

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Reliability of a web service](../../../rust-web/modules/10-reliability/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [PostgreSQL: client connection defaults](https://www.postgresql.org/docs/17/runtime-config-client.html)
- [PostgreSQL: INSERT … ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html#SQL-ON-CONFLICT)
- [PgPoolOptions](https://docs.rs/sqlx/0.9.1/sqlx/pool/struct.PoolOptions.html)
