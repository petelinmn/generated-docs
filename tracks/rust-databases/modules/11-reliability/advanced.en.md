---
title: "11 · Reliability: advanced"
lang: en
track: rust-databases
kind: module
doc: advanced
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 11 · Reliability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Retrying a transaction

```rust
use sqlx::{PgConnection, PgPool};
use std::time::Duration;

fn temporary(error: &sqlx::Error) -> bool {
    match error {
        sqlx::Error::Io(_) | sqlx::Error::PoolTimedOut => true,
        sqlx::Error::Database(error) => matches!(
            error.code().as_deref(),
            Some("40001" | "40P01" | "57P01" | "57P03" | "53300") // conflict, deadlock, shutdown, start, too many
        ),
        _ => false,
    }
}

async fn in_transaction<T>(
    pool: &PgPool,
    work: impl AsyncFn(&mut PgConnection) -> sqlx::Result<T>,
) -> sqlx::Result<T> {
    let mut attempt = 0;
    loop {
        let result = async {
            let mut tx = pool.begin_with("BEGIN ISOLATION LEVEL SERIALIZABLE").await?;
            let value = work(&mut tx).await?;
            tx.commit().await?; // a conflict may show up only here
            Ok(value)
        }
        .await;
        attempt += 1;
        match result {
            Err(error) if attempt < 5 && temporary(&error) => {
                tokio::time::sleep(Duration::from_millis(10 << attempt)).await; // add jitter in real code
            }
            other => return other,
        }
    }
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql("DROP TABLE IF EXISTS counters; CREATE TABLE counters (n int NOT NULL); INSERT INTO counters VALUES (0);")
        .execute(&pool)
        .await?;

    let add = async |db: &mut PgConnection| {
        let n: i32 = sqlx::query_scalar("SELECT n FROM counters").fetch_one(&mut *db).await?;
        sqlx::query("UPDATE counters SET n = $1").bind(n + 1).execute(&mut *db).await?;
        Ok(())
    };
    let (a, b, c) = tokio::join!(
        in_transaction(&pool, add),
        in_transaction(&pool, add),
        in_transaction(&pool, add),
    );
    a.and(b).and(c)?;
    let n: i32 = sqlx::query_scalar("SELECT n FROM counters").fetch_one(&pool).await?;
    println!("counter {n}");
    Ok(())
}
```

```text
counter 3
```

Walkthrough:

- Three transactions read one value; at the `SERIALIZABLE` level two of them get `40001` and start over. The result is 3, no increment is lost.
- **Everything** is repeated, reading included: the previous data is stale.
- An [asynchronous closure](../../../rust-async/modules/08-async-traits-and-closures/basics.en.md) can be called several times because it is an `AsyncFn` and not an `AsyncFnOnce`.
- There must be no actions outside the database inside `work`: a letter would leave as many times as there were attempts.

| Code | What happened |
|---|---|
| `40001` | a serialization conflict |
| `40P01` | a deadlock |
| `57P01` | the server is shutting down |
| `57P03` | the server is still starting |
| `53300` | too many connections |

## A queue in a table

Letters, reports and calls of foreign APIs are moved out of the request. While there are few jobs, the same database is enough:

```rust
use sqlx::PgPool;
use tokio::task::JoinSet;

/// Takes one job, does it, and removes it in the same transaction.
async fn work_once(pool: &PgPool, worker: u32) -> sqlx::Result<bool> {
    let mut tx = pool.begin().await?;
    let job: Option<(i64, String)> = sqlx::query_as(
        "DELETE FROM jobs WHERE id = (
             SELECT id FROM jobs WHERE run_at <= now() ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED
         ) RETURNING id, mail_to",
    )
    .fetch_optional(&mut *tx)
    .await?;
    let Some((id, mail_to)) = job else { return Ok(false) };

    tokio::time::sleep(std::time::Duration::from_millis(20)).await; // sending the mail
    sqlx::query("INSERT INTO sent (job, worker) VALUES ($1, $2)").bind(id).bind(worker as i32).execute(&mut *tx).await?;
    let _ = mail_to;
    tx.commit().await?; // a crash before this line returns the job to the queue
    Ok(true)
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS jobs, sent;
         CREATE TABLE jobs (id bigserial PRIMARY KEY, mail_to text NOT NULL, run_at timestamptz NOT NULL DEFAULT now());
         CREATE TABLE sent (job bigint PRIMARY KEY, worker int NOT NULL);
         INSERT INTO jobs (mail_to) SELECT 'customer ' || n FROM generate_series(1, 12) n;",
    )
    .execute(&pool)
    .await?;

    let mut workers = JoinSet::new();
    for worker in 1..=3 {
        let pool = pool.clone();
        workers.spawn(async move { while work_once(&pool, worker).await.unwrap() {} });
    }
    workers.join_all().await;

    let (sent, workers, left): (i64, i64, i64) = sqlx::query_as(
        "SELECT (SELECT count(*) FROM sent), (SELECT count(DISTINCT worker) FROM sent), (SELECT count(*) FROM jobs)",
    )
    .fetch_one(&pool)
    .await?;
    println!("sent {sent}, by {workers} workers, left {left}");
    Ok(())
}
```

```text
sent 12, by 3 workers, left 0
```

Walkthrough:

- `FOR UPDATE SKIP LOCKED` takes the first row not occupied by another worker. The three do not disturb each other and do not take one job twice.
- The deletion and the result are committed together. If the process dies, the transaction is rolled back and the job returns.
- The letter may have left by then: delivery is "at least once". So the receiver must also recognize a repeat by the number.
- The transaction is open while the work goes on. For long jobs `locked_until` is set instead of a deletion and is prolonged.

A job is added in the same transaction as the order: this is the outbox. `LISTEN`/`NOTIFY` (`PgListener` in SQLx) helps to wake up without polling.

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Reliability of a web service](../../../rust-web/modules/10-reliability/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [PostgreSQL: error codes](https://www.postgresql.org/docs/17/errcodes-appendix.html)
- [PostgreSQL: SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PgListener](https://docs.rs/sqlx/0.9.1/sqlx/postgres/struct.PgListener.html)
