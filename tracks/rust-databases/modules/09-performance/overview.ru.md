---
title: "09 · Производительность"
lang: ru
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

# 09 · Производительность

🌐 **Русский** · [English](overview.en.md)

> Медленный доступ к данным почти всегда означает лишние походы в базу или запрос без подходящего индекса, а не медленный Rust.

## Коротко

Модуль сравнивает запросы в цикле и пакетом, показывает чтение плана, `COPY`, выбор размера пула и постраничный вывод.

## Ключевые идеи

- Каждый запрос стоит обмена по сети и, вне транзакции, записи на диск.
- Пятьсот запросов заменяет один с `= ANY($1)`.
- План показывает, что база делает на самом деле.
- Большой пул не ускоряет перегруженную базу.
- Сначала измерение, затем правка.

## Минимальный пример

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

## Когда использовать и когда нет

| Симптом | Что проверить |
|---|---|
| время растёт с числом строк ответа | запросы в цикле |
| один запрос медленный | план и индекс |
| медленно только под нагрузкой | пул, блокировки |
| долгая загрузка данных | `UNNEST`, `COPY` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запрос в цикле, пакетная вставка, индекс и план |
| [2. Продвинутая теория](advanced.ru.md) | `COPY`, размер пула, страницы без `OFFSET` |
| [3. Экспертная теория](expert.ru.md) | подготовленные запросы, конвейер, чтение потоком, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 09-performance level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 09-performance level 6` |

## Связанные материалы

- [Основы SQLx](../01-sqlx-basics/overview.ru.md)
- [EXPLAIN и производительность](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Индексы PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md)
- [Стратегии загрузки (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [13 · Производительность и пул (SQLAlchemy)](../../../sqlalchemy/modules/13-performance-and-pooling/overview.ru.md)
- [09 · Массовые операции и производительность (Go databases)](../../../go-databases/modules/09-bulk-and-performance/overview.ru.md)
