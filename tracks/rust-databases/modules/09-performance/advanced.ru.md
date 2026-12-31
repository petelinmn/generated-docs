---
title: "09 · Производительность: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## COPY

Для загрузки файлов в PostgreSQL есть отдельный режим: поток строк без разбора SQL.

```rust
use sqlx::PgPool;
use std::time::Instant;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    let text: String = (0..100_000).map(|n| format!("tea {n}\t{n}\n")).collect();

    let start = Instant::now();
    let mut db = pool.acquire().await?;
    let mut copy = db.copy_in_raw("COPY products (name, stock) FROM STDIN").await?;
    copy.send(text.as_bytes()).await?;
    println!("{} rows, {} ms", copy.finish().await?, start.elapsed().as_millis());
    Ok(())
}
```

```text
100000 rows, 246 ms
```

Табуляция, перевод строки и `\` в значениях нужно экранировать, поэтому для чужих данных берут формат CSV и крейт `csv`. `COPY` не умеет `ON CONFLICT`: грузят во временную таблицу, затем `INSERT … SELECT … ON CONFLICT`.

## Размер пула

```rust
use sqlx::postgres::PgPoolOptions;
use std::time::Instant;
use tokio::task::JoinSet;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    for size in [1, 5, 20] {
        let pool = PgPoolOptions::new().max_connections(size).min_connections(size).connect(url).await?;
        let mut requests = JoinSet::new();
        let start = Instant::now();
        for _ in 0..40 {
            let pool = pool.clone();
            requests.spawn(async move { sqlx::query("SELECT pg_sleep(0.02)").execute(&pool).await });
        }
        while let Some(result) = requests.join_next().await {
            result.unwrap()?;
        }
        println!("{size} connections: {} ms", start.elapsed().as_millis());
        pool.close().await;
    }
    Ok(())
}
```

```text
1 connections: 1310 ms
5 connections: 249 ms
20 connections: 64 ms
```

Запрос здесь только спит, поэтому двадцать соединений полезны. Настоящие запросы занимают процессор и диск: когда соединений больше, чем база может исполнять одновременно, они лишь мешают друг другу. Начинают с малого — примерно два-три на ядро базы на **все** экземпляры сервиса — и увеличивают, если видно ожидание соединения, а база не загружена.

Проверьте произведение: 10 экземпляров × 20 соединений = 200, а `max_connections` по умолчанию 100.

## Страницы

```rust
use sqlx::{Connection, PgConnection};
use std::time::Instant;

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let mut db = PgConnection::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;

    let start = Instant::now();
    let page: Vec<i64> = sqlx::query_scalar("SELECT id FROM orders ORDER BY id LIMIT 3 OFFSET 190000")
        .fetch_all(&mut db)
        .await?;
    println!("OFFSET: {page:?}, {} us", start.elapsed().as_micros());

    let start = Instant::now();
    let page: Vec<i64> = sqlx::query_scalar("SELECT id FROM orders WHERE id > $1 ORDER BY id LIMIT 3")
        .bind(190_000_i64) // the last id of the previous page
        .fetch_all(&mut db)
        .await?;
    println!("keyset: {page:?}, {} us", start.elapsed().as_micros());
    Ok(())
}
```

```text
OFFSET: [190001, 190002, 190003], 32833 us
keyset: [190001, 190002, 190003], 884 us
```

`OFFSET` читает и выбрасывает 190 тысяч строк. Условие «после последнего номера» (**keyset**) сразу попадает в нужное место индекса и не показывает строку дважды, если между запросами добавили новую. Цена: нельзя перейти на страницу 57. При сортировке по неуникальному столбцу сравнивают пару: `(created_at, id) < ($1, $2)`.

## Связанные материалы

- [Основы SQLx](../01-sqlx-basics/overview.ru.md)
- [EXPLAIN и производительность](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Индексы PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md)
- [Стратегии загрузки (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [PostgreSQL: COPY](https://www.postgresql.org/docs/17/sql-copy.html)
- [PgConnection::copy_in_raw](https://docs.rs/sqlx/0.9.1/sqlx/struct.PgConnection.html#method.copy_in_raw)
- [Use the index, Luke: no offset](https://use-the-index-luke.com/no-offset)
