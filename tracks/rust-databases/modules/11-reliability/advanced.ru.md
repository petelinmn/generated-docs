---
title: "11 · Надёжность: продвинутая теория"
lang: ru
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

# 11 · Надёжность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Повтор транзакции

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

Разбор:

- Три транзакции прочитали одно значение; на уровне `SERIALIZABLE` две из них получают `40001` и начинают заново. Итог — 3, ни одно увеличение не потеряно.
- Повторяется **всё**, включая чтение: прежние данные устарели.
- [Асинхронное замыкание](../../../rust-async/modules/08-async-traits-and-closures/basics.ru.md) можно вызывать несколько раз, потому что это `AsyncFn`, а не `AsyncFnOnce`.
- Внутри `work` не должно быть действий вне базы: письмо уйдёт столько раз, сколько было попыток.

| Код | Что случилось |
|---|---|
| `40001` | конфликт сериализации |
| `40P01` | взаимная блокировка |
| `57P01` | сервер останавливается |
| `57P03` | сервер ещё запускается |
| `53300` | слишком много соединений |

## Очередь в таблице

Письма, отчёты и вызовы чужих API выносят из запроса. Пока задач немного, хватает той же базы:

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

Разбор:

- `FOR UPDATE SKIP LOCKED` берёт первую строку, не занятую другим обработчиком. Трое не мешают друг другу и не берут одно дважды.
- Удаление и результат фиксируются вместе. Если процесс упадёт, транзакция откатится, и задача вернётся.
- Письмо при этом могло уйти: доставка «хотя бы один раз». Поэтому получатель тоже должен узнавать повтор по номеру.
- Транзакция открыта, пока идёт работа. Для долгих задач вместо удаления ставят `locked_until` и продлевают его.

Задачу добавляют в той же транзакции, что и заказ: это и есть outbox. Просыпаться без опроса помогает `LISTEN`/`NOTIFY` (`PgListener` в SQLx).

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Надёжность веб-сервиса](../../../rust-web/modules/10-reliability/overview.ru.md)
- [Транзакции PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [PostgreSQL: error codes](https://www.postgresql.org/docs/17/errcodes-appendix.html)
- [PostgreSQL: SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PgListener](https://docs.rs/sqlx/0.9.1/sqlx/postgres/struct.PgListener.html)
