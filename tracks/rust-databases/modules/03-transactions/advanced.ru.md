---
title: "03 · Транзакции: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 03 · Транзакции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

Таблицы — из [базовой теории](basics.ru.md).

## Потерянное обновление

Два покупателя читают остаток 10, каждый вычитает единицу в программе и записывает 9:

```rust
use sqlx::PgPool;
use sqlx::postgres::PgPoolOptions;

const READ: &str = "SELECT stock FROM products WHERE id = 1";
const WRITE: &str = "UPDATE products SET stock = $1 WHERE id = 1";

async fn two_buyers(pool: &PgPool, begin: &'static str) -> Result<i32, sqlx::Error> {
    sqlx::query("UPDATE products SET stock = 10 WHERE id = 1").execute(pool).await?;

    let mut first = pool.begin_with(begin).await?;
    let mut second = pool.begin_with(begin).await?;
    let a: i32 = sqlx::query_scalar(READ).fetch_one(&mut *first).await?;
    let b: i32 = sqlx::query_scalar(READ).fetch_one(&mut *second).await?;

    sqlx::query(WRITE).bind(a - 1).execute(&mut *first).await?;
    first.commit().await?;
    sqlx::query(WRITE).bind(b - 1).execute(&mut *second).await?;
    second.commit().await?;

    sqlx::query_scalar(READ).fetch_one(pool).await
}

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    for level in ["BEGIN ISOLATION LEVEL READ COMMITTED", "BEGIN ISOLATION LEVEL REPEATABLE READ"] {
        match two_buyers(&pool, level).await {
            Ok(stock) => println!("{level}: stock {stock}"),
            Err(sqlx::Error::Database(e)) => {
                println!("{level}: code {}", e.code().unwrap_or_default());
            }
            Err(other) => return Err(other),
        }
    }
    Ok(())
}
```

```text
BEGIN ISOLATION LEVEL READ COMMITTED: stock 9
BEGIN ISOLATION LEVEL REPEATABLE READ: code 40001
```

- `READ COMMITTED` (по умолчанию в PostgreSQL) пропустил обе записи: продано две пачки, остаток 9 вместо 8. Это **потерянное обновление** (lost update).
- `REPEATABLE READ` отклонил вторую запись с кодом `40001`.

Самое простое лекарство — `SET stock = stock - 1` в самом запросе. Если вычисление сложнее, остаются блокировка или повтор.

## Блокировка строки

`FOR UPDATE` заставляет второго ждать; `NOWAIT` вместо ожидания сразу возвращает ошибку:

```rust
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    let mut first = pool.begin().await?;
    sqlx::query("SELECT stock FROM products WHERE id = 1 FOR UPDATE").execute(&mut *first).await?;

    let mut second = pool.begin().await?;
    let busy = sqlx::query("SELECT stock FROM products WHERE id = 1 FOR UPDATE NOWAIT")
        .execute(&mut *second)
        .await;
    if let Err(sqlx::Error::Database(e)) = busy {
        println!("{} {}", e.code().unwrap_or_default(), e.message());
    }
    Ok(())
}
```

```text
55P03 could not obtain lock on row in relation "products"
```

## Повтор транзакции

```rust
use sqlx::PgPool;
use sqlx::postgres::PgPoolOptions;
use std::time::Duration;
use tokio::task::JoinSet;

async fn buy(pool: &PgPool) -> Result<(), sqlx::Error> {
    let mut tx = pool.begin_with("BEGIN ISOLATION LEVEL REPEATABLE READ").await?;
    let stock: i32 = sqlx::query_scalar("SELECT stock FROM products WHERE id = 1")
        .fetch_one(&mut *tx)
        .await?;
    sqlx::query("UPDATE products SET stock = $1 WHERE id = 1")
        .bind(stock - 1)
        .execute(&mut *tx)
        .await?;
    tx.commit().await
}

fn can_retry(error: &sqlx::Error) -> bool {
    // 40001: serialization failure, 40P01: deadlock
    error
        .as_database_error()
        .and_then(|e| e.code())
        .is_some_and(|code| code == "40001" || code == "40P01")
}

async fn buy_with_retry(pool: &PgPool) -> Result<(), sqlx::Error> {
    for attempt in 1..=50 {
        match buy(pool).await {
            Err(e) if can_retry(&e) => tokio::time::sleep(Duration::from_millis(attempt)).await,
            other => return other,
        }
    }
    buy(pool).await
}

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;
    sqlx::query("UPDATE products SET stock = 10 WHERE id = 1").execute(&pool).await?;

    let mut buyers = JoinSet::new();
    for _ in 0..8 {
        let pool = pool.clone();
        buyers.spawn(async move { buy_with_retry(&pool).await });
    }
    while let Some(result) = buyers.join_next().await {
        result.unwrap()?;
    }

    let stock: i32 =
        sqlx::query_scalar("SELECT stock FROM products WHERE id = 1").fetch_one(&pool).await?;
    println!("8 buyers, stock {stock}");
    Ok(())
}
```

```text
8 buyers, stock 2
```

Повторяется **вся** транзакция, начиная с чтения: прежние данные устарели. Число попыток ограничено, пауза растёт. Код внутри повтора не должен делать ничего внешнего, например отправлять письмо.

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции и изоляция (SQL)](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [Транзакции (Go)](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [Transaction isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [Row-level locks](https://www.postgresql.org/docs/17/explicit-locking.html#LOCKING-ROWS)
