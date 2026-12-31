---
title: "11 · Надёжность"
lang: ru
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

# 11 · Надёжность

🌐 **Русский** · [English](overview.en.md)

> База перезапускается, сеть рвётся, запрос зависает. Надёжный код ограничивает ожидание, повторяет только временные сбои и пишет так, чтобы повтор не навредил.

## Коротко

Модуль разбирает пределы времени на стороне программы и сервера, коды ошибок для повтора, идемпотентную запись и очередь задач в таблице.

## Ключевые идеи

- Предел ставят и в программе, и в PostgreSQL.
- Таймаут Tokio не останавливает запрос на сервере.
- Повторяют транзакцию целиком, а не последний запрос.
- Уникальный ключ защищает от двойной записи.
- `FOR UPDATE SKIP LOCKED` превращает таблицу в очередь.

## Минимальный пример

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

## Когда использовать и когда нет

| Ошибка | Повторять? |
|---|---|
| конфликт сериализации, взаимная блокировка | да, всю транзакцию |
| обрыв соединения при чтении | да |
| обрыв при `COMMIT` | только с ключом |
| нарушение ограничения, ошибка в SQL | нет |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пределы времени, какие ошибки повторять, идемпотентная запись |
| [2. Продвинутая теория](advanced.ru.md) | повтор транзакции, очередь в таблице, фоновый обработчик |
| [3. Экспертная теория](expert.ru.md) | потеря ответа на `COMMIT`, переключение сервера, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 11-reliability level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 11-reliability level 6` |

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Надёжность веб-сервиса](../../../rust-web/modules/10-reliability/overview.ru.md)
- [Транзакции PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
