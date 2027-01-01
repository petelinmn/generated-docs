---
title: "09 · Производительность: базовая теория"
lang: ru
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

# 09 · Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-sqlx-basics/basics.ru.md), [индексы PostgreSQL](../../../postgresql/modules/05-indexes/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Страница «Мои заказы» в «Лавке чая» открывалась мгновенно, пока заказов было десять. Теперь их тысячи, и страница думает секунду. К концу модуля читатель умеет:

- узнавать запросы в цикле и заменять их одним;
- вставлять тысячи строк быстро;
- читать план запроса и проверять пользу индекса.

## Модель: поездка в магазин

За пятью продуктами едут один раз со списком, а не пять раз по одному. Дорога занимает больше времени, чем выбор на полке. **Дорога** — это обмен с базой: отправить, дождаться, разобрать. Список — один запрос на всё. А если в магазине нет указателей, даже одну вещь ищут, обходя все полки: это запрос без индекса.

```mermaid
flowchart LR
  A[app] -->|"500 × (query + wait)"| D[(PostgreSQL)]
  B[app] -->|"1 × ANY(500 ids)"| D
```

## Подготовка

Проект из [модуля 01](../01-sqlx-basics/basics.ru.md). Таблицы: 200 тысяч заказов и столько же позиций.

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

Время в выводах — с одного компьютера, где база стоит рядом с программой. По сети разрыв больше.

## Запрос в цикле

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

Разбор:

- Первый вариант: один запрос за списком и ещё по одному на каждый заказ. Это называют **проблемой N+1**. Каждый запрос быстр, но ожидания складываются.
- Второй: `= ANY($1)` принимает массив номеров, а раскладку по заказам делает `HashMap`.
- [Diesel](../05-diesel/basics.ru.md) и [SeaORM](../06-sea-orm/basics.ru.md) делают то же через `belonging_to` и загрузчики; цикл с запросом внутри они не запрещают.

## Вставка тысяч строк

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

Разбор:

- По одной: каждая вставка — отдельная транзакция, и база каждый раз ждёт записи журнала на диск.
- В одной транзакции запись на диск одна, но обменов по-прежнему пять тысяч.
- `UNNEST` превращает два массива в строки: один обмен и одна запись. Число параметров остаётся равным двум, поэтому предел в 65535 параметров не мешает.

## Что делает база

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

Разбор:

- `EXPLAIN (ANALYZE)` выполняет запрос и показывает шаги, читать их удобно изнутри наружу.
- До индекса: `Seq Scan` просмотрел все 200 тысяч строк, отбросил почти все, а оставшиеся отсортировал.
- После: `Index Scan` взял три нужные строки сразу в нужном порядке. Сортировки нет, потому что индекс уже упорядочен по `(customer, created_at DESC)`.

Опыт идёт на одном соединении, а не через пул: `SET` действует только на то соединение, где выполнен.

Подробнее о планах — [модуль PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.ru.md).

## Когда использовать

| Приём | Выигрыш | Цена |
|---|---|---|
| один запрос вместо цикла | огромный | немного кода |
| индекс | огромный на больших таблицах | медленнее запись, место |
| пакетная вставка | десятки раз | сложнее узнать, какая строка плохая |
| кэш | большой | [устаревшие данные](../../overview.ru.md) |

## Попробуйте сами

<details>
<summary>Поменяйте порядок столбцов индекса на `(created_at, customer)`. Поможет ли он?</summary>


Почти нет: строки покупателя разбросаны по всему индексу, а не лежат рядом.


</details>

<details>
<summary>Добавьте в массив имён повтор и ограничение `UNIQUE`. Сколько строк вставит `UNNEST`?</summary>


Ни одной: запрос выполняется целиком или никак. Поможет `ON CONFLICT DO NOTHING`.


</details>

## Ошибки новичка

- ❌ `fetch` в цикле → ✅ `ANY($1)` или `JOIN`.
- ❌ Загрузить всё и отфильтровать в Rust → ✅ `WHERE` и `LIMIT`.
- ❌ Индекс на каждый столбец → ✅ под конкретные запросы.

## Итоги

- Считайте походы в базу.
- Пакет дешевле цикла.
- План показывает, работает ли индекс.

**Дальше:** как не ходить в базу за одним и тем же — [модуль 10](../10-redis-and-caching/overview.ru.md).

## Связанные материалы

- [Основы SQLx](../01-sqlx-basics/overview.ru.md)
- [EXPLAIN и производительность](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Индексы PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md)
- [Стратегии загрузки (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [SQLx FAQ: bulk insert](https://github.com/launchbadge/sqlx/blob/main/FAQ.md#how-can-i-bind-an-array-to-a-values-clause-how-can-i-do-bulk-inserts)
