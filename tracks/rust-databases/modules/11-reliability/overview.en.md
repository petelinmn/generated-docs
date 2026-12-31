---
title: "11 · Reliability"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 11-reliability
part: 3
levels: [1, 2, 3, 4]
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 11 · Reliability

🌐 [Русский](overview.ru.md) · **English**

> A database restarts, a network breaks, a query hangs. Reliable code limits the wait, retries only temporary failures and writes so that a retry does no harm.

## In short

The module covers time limits on the side of the program and the server, error codes for a retry, an idempotent write and a job queue in a table.

## Key ideas

- A limit is set both in the program and in PostgreSQL.
- A Tokio timeout does not stop the query on the server.
- The whole transaction is retried and not the last query.
- A unique key protects from a double write.
- `FOR UPDATE SKIP LOCKED` turns a table into a queue.

## Minimal example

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

## When to use it and when not

| Error | Retry? |
|---|---|
| a serialization conflict, a deadlock | yes, the whole transaction |
| a broken connection while reading | yes |
| a break at `COMMIT` | only with a key |
| a violated constraint, an error in SQL | no |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | time limits, which errors to retry, an idempotent write |
| [2. Advanced](advanced.en.md) | retrying a transaction, a queue in a table, a background worker |
| [3. Expert](expert.en.md) | a lost answer to `COMMIT`, a server failover, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 11-reliability level 5` |
| 6. Tests | not created yet — `/learn rust-databases 11-reliability level 6` |

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Reliability of a web service](../../../rust-web/modules/10-reliability/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
