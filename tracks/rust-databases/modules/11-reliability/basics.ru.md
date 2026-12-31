---
title: "11 · Надёжность: базовая теория"
lang: ru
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

# 11 · Надёжность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [транзакции](../03-transactions/basics.ru.md), [таймауты](../../../rust-async/modules/05-timeouts-and-shutdown/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Ночью базу «Лавки чая» перезапустили на десять секунд. Утром нашлись покупатели с двойным списанием и сервис, который так и не ожил. К концу модуля читатель умеет:

- ограничивать ожидание базы;
- отличать временный сбой от настоящей ошибки;
- делать запись, которую безопасно повторить.

## Модель: заявление с номером

Вы отправили заявление почтой, ответа нет. Дошло ли оно? Можно отправить ещё раз, но тогда рассмотрят дважды. Выход — поставить на заявлении свой номер. Получив второе с тем же номером, канцелярия скажет «уже есть». Номер выбирает отправитель и **до** первой отправки.

```mermaid
sequenceDiagram
  participant A as app
  participant D as database
  A->>D: INSERT key=order-7
  D--xA: the answer is lost
  A->>D: INSERT key=order-7 (retry)
  D-->>A: already exists: payment 1
```

**Идемпотентной** (idempotent) называют операцию, повтор которой не меняет результата.

## Подготовка

Проект и база из [модуля 01](../01-sqlx-basics/basics.ru.md).

## Пределы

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

Разбор:

- `statement_timeout` — предел одного запроса; его соблюдает сам сервер. `lock_timeout` — ожидание чужой блокировки.
- `idle_in_transaction_session_timeout` закрывает забытую транзакцию, которая держит блокировки.
- `acquire_timeout` — сколько ждать свободного соединения. По умолчанию 30 секунд: для веб-запроса слишком много.
- `application_name` виден администратору в списке соединений.

## Таймаут Tokio не останавливает сервер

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

Программа перестала ждать, а PostgreSQL продолжает работать. Под нагрузкой брошенные запросы накапливаются. Поэтому серверный предел обязателен, а таймаут Tokio ставят чуть больше — на случай потери связи.

## Запись, которую можно повторить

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

Разбор:

- Ключ уникален. `ON CONFLICT DO NOTHING` не считает повтор ошибкой и не возвращает строк.
- Два одновременных вызова получили один и тот же платёж, создан он один раз. Второй `INSERT` дождался первого.
- «Сначала проверить `SELECT`, потом вставить» не работает: между шагами успеет вставить другой.

## Когда использовать

| Операция | Идемпотентна? | Как сделать |
|---|---|---|
| `SELECT` | да | — |
| `UPDATE … SET status = 'paid'` | да | — |
| `UPDATE … SET stock = stock - 1` | нет | записать движение с ключом |
| `INSERT` | нет | уникальный ключ |
| `DELETE WHERE id = …` | да | — |

## Попробуйте сами

<details>
<summary>Удалите `UNIQUE` у столбца `key`. Что изменится?</summary>


`ON CONFLICT (key)` не найдёт подходящего ограничения, и запрос завершится ошибкой.


</details>

<details>
<summary>Повторите `pay` с тем же ключом, но другой суммой. Что вернётся?</summary>


Старый платёж со старой суммой. Настоящий код должен сравнить сумму и сообщить об ошибке клиента.


</details>

## Ошибки новичка

- ❌ Повторять любую ошибку → ✅ только временные.
- ❌ Полагаться на таймаут Tokio → ✅ ещё и `statement_timeout`.
- ❌ Создавать новый ключ при повторе → ✅ один ключ на намерение.

## Итоги

- Каждое ожидание ограничено.
- Повтор безопасен, если запись идемпотентна.
- Уникальность гарантирует база, а не проверка в коде.

Трек завершён. Соседние темы: [Rust: веб-сервисы](../../../rust-web/overview.ru.md), [PostgreSQL](../../../postgresql/overview.ru.md).

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Надёжность веб-сервиса](../../../rust-web/modules/10-reliability/overview.ru.md)
- [Транзакции PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [PostgreSQL: client connection defaults](https://www.postgresql.org/docs/17/runtime-config-client.html)
- [PostgreSQL: INSERT … ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html#SQL-ON-CONFLICT)
- [PgPoolOptions](https://docs.rs/sqlx/0.9.1/sqlx/pool/struct.PoolOptions.html)
