---
title: "01 · sqlx: запросы и пул: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 01 · sqlx: запросы и пул: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async](../../../rust/modules/13-async-and-tokio/basics.ru.md), [ошибки](../../../rust/modules/05-error-handling/basics.ru.md), основы [SQL](../../../sql/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Товары «Лавки чая» нужно хранить в PostgreSQL: добавлять, искать по цене, менять. К концу модуля читатель умеет:

- подключаться через пул;
- выполнять запросы с параметрами;
- читать строки в структуры.

## Модель: общий набор соединений

Открыть соединение с базой дорого. **Пул соединений** (connection pool) держит несколько открытых и выдаёт их на время запроса.

```mermaid
flowchart LR
  A[request 1] --> P[PgPool, max 5]
  B[request 2] --> P
  P --> C1[connection] --> D[(PostgreSQL)]
  P --> C2[connection] --> D
```

## Подготовка

PostgreSQL в Docker на порту 55432:

```bash
docker run --name learn-rustdb -e POSTGRES_PASSWORD=postgres -p 127.0.0.1:55432:5432 -d postgres:17-alpine
cargo new learn && cd learn
cargo add sqlx --features runtime-tokio,postgres,macros
cargo add tokio --features full
```

> ⚠️ Проверить: команда `docker run` не выполнялась; примеры запускались на временном сервере PostgreSQL 17.

## Запись и чтение

```rust
use sqlx::postgres::PgPoolOptions;
use sqlx::{FromRow, Row};

#[derive(Debug, FromRow)]
struct Product {
    id: i64,
    name: String,
    price: i32,
}

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    sqlx::query("DROP TABLE IF EXISTS products CASCADE").execute(&pool).await?;
    sqlx::query(
        "CREATE TABLE products (
             id bigserial PRIMARY KEY, name text NOT NULL UNIQUE, price int NOT NULL)",
    )
    .execute(&pool)
    .await?;

    for (name, price) in [("Sencha", 450), ("Assam", 300), ("Puer", 900)] {
        let row = sqlx::query("INSERT INTO products (name, price) VALUES ($1, $2) RETURNING id")
            .bind(name)
            .bind(price)
            .fetch_one(&pool)
            .await?;
        println!("inserted {name} as {}", row.get::<i64, _>("id"));
    }

    let cheap: Vec<Product> =
        sqlx::query_as("SELECT id, name, price FROM products WHERE price <= $1 ORDER BY name")
            .bind(500)
            .fetch_all(&pool)
            .await?;
    for p in &cheap {
        println!("{} {} {}", p.id, p.name, p.price);
    }

    let missing: Option<Product> = sqlx::query_as("SELECT id, name, price FROM products WHERE id = $1")
        .bind(99_i64)
        .fetch_optional(&pool)
        .await?;
    println!("missing: {missing:?}");

    let done = sqlx::query("UPDATE products SET price = price + 10 WHERE price < $1")
        .bind(500)
        .execute(&pool)
        .await?;
    println!("updated: {}", done.rows_affected());

    let count: i64 = sqlx::query_scalar("SELECT count(*) FROM products").fetch_one(&pool).await?;
    println!("count: {count}");
    Ok(())
}
```

```text
inserted Sencha as 1
inserted Assam as 2
inserted Puer as 3
2 Assam 300
1 Sencha 450
missing: None
updated: 2
count: 3
```

Разбор:

- `$1`, `$2` — параметры PostgreSQL; `bind` передаёт значения отдельно от текста, поэтому [SQL-инъекция](../../../application-security/overview.ru.md) через них невозможна.
- `query_as` вместе с `#[derive(FromRow)]` заполняет структуру по именам столбцов.
- `bigserial` читается как `i64`, `int` — как `i32`, `text` — как `String`.
- `fetch_optional` возвращает `None`, когда строки нет.
- `execute` сообщает число затронутых строк.

| Метод | Сколько строк ждёт |
|---|---|
| `execute` | не читает строки |
| `fetch_one` | ровно первую; нет строк — ошибка |
| `fetch_optional` | ноль или одну |
| `fetch_all` | все сразу |
| `fetch` | все по одной |

## Когда использовать

| Критерий | sqlx | Драйвер `tokio-postgres` |
|---|---|---|
| пул | встроен | отдельным крейтом |
| чтение в структуры | `FromRow` | вручную |
| проверка запросов при компиляции | есть | нет |
| несколько СУБД | PostgreSQL, MySQL, SQLite | только PostgreSQL |

То же в Go: [pgx](../../../go-databases/modules/02-pgx/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `bind(500)` из выборки дешёвых товаров. Что произойдёт?</summary>


Ошибка базы при выполнении: для `$1` не передано значение. Компилятор обычного `query_as` это не проверяет — для этого есть макросы из [модуля 02](../02-checked-queries/overview.ru.md).


</details>

<details>
<summary>Добавьте в `Product` поле `stock: i32`. Что произойдёт?</summary>


Ошибка «столбец не найден» во время выполнения.


</details>

## Ошибки новичка

- ❌ Новый пул на каждый запрос → ✅ один на приложение.
- ❌ `format!` со значениями в SQL → ✅ `bind`.
- ❌ `fetch_one`, когда строки может не быть → ✅ `fetch_optional`.

## Итоги

- Один пул на приложение.
- Значения — только параметрами.
- Метод отражает ожидаемое число строк.
- Несоответствия типов и имён обычных запросов видны при выполнении.

**Дальше:** как перенести эти ошибки на этап компиляции: [модуль 02](../02-checked-queries/overview.ru.md).

## Связанные материалы

- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [pgx (Go)](../../../go-databases/modules/02-pgx/overview.ru.md)
- [Engine и соединения (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [sqlx](https://docs.rs/sqlx/0.9/sqlx/)
- [query_as](https://docs.rs/sqlx/0.9/sqlx/fn.query_as.html)
- [Pool](https://docs.rs/sqlx/0.9/sqlx/struct.Pool.html)
