---
title: "02 · Проверка запросов при компиляции: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 02 · Проверка запросов при компиляции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-sqlx-basics/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Обычный запрос из [модуля 01](../01-sqlx-basics/basics.ru.md) ошибается только при выполнении: переименовали столбец — узнали от покупателя. К концу модуля читатель умеет:

- писать проверяемые запросы;
- читать ошибки проверки;
- работать с `NULL`.

## Модель: компилятор спрашивает у базы

**Макрос** (macro) — код, который выполняется при компиляции и порождает другой код ([модуль 17 Rust](../../../rust/modules/17-macros/overview.ru.md)).

```mermaid
flowchart LR
  S["query!(...) in source"] --> M[macro at build time]
  M -->|describe| D[(database from DATABASE_URL)]
  D -->|column and parameter types| M
  M --> C[typed Rust code]
```

База нужна только для описания запроса: сами запросы при сборке не выполняются.

## Подготовка

PostgreSQL и проект — как в [модуле 01](../01-sqlx-basics/basics.ru.md). Макросам нужна переменная окружения `DATABASE_URL` **во время сборки**:

```bash
export DATABASE_URL=postgres://postgres:postgres@127.0.0.1:55432/postgres
```

Сначала схема должна существовать. Программа создаёт её:

```rust
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().connect(url).await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS products CASCADE;
         CREATE TABLE products (
             id          bigserial PRIMARY KEY,
             name        text NOT NULL UNIQUE,
             price       int  NOT NULL,
             description text
         );
         INSERT INTO products (name, price, description)
         VALUES ('Sencha', 450, 'green'), ('Assam', 300, NULL);",
    )
    .execute(&pool)
    .await?;
    println!("schema ready");
    Ok(())
}
```

```text
schema ready
```

## Проверяемые запросы

```rust
use sqlx::postgres::PgPoolOptions;

#[derive(Debug)]
struct Product {
    name: String,
    price: i32,
    description: Option<String>,
}

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let pool = PgPoolOptions::new().connect(&std::env::var("DATABASE_URL").unwrap()).await?;

    let row = sqlx::query!("SELECT id, name, description FROM products WHERE price > $1", 400)
        .fetch_one(&pool)
        .await?;
    println!("{} {} {:?}", row.id, row.name, row.description);

    let products = sqlx::query_as!(Product, "SELECT name, price, description FROM products ORDER BY id")
        .fetch_all(&pool)
        .await?;
    for product in products {
        println!("{product:?}");
    }

    let count = sqlx::query_scalar!(r#"SELECT count(*) AS "count!" FROM products"#)
        .fetch_one(&pool)
        .await?;
    println!("count: {count}");
    Ok(())
}
```

```text
1 Sencha Some("green")
Product { name: "Sencha", price: 450, description: Some("green") }
Product { name: "Assam", price: 300, description: None }
count: 2
```

Разбор:

- Аргументы передаются прямо в макрос, `bind` не нужен.
- `query!` создаёт анонимную структуру с полями по столбцам; `query_as!` заполняет названную.
- `description` допускает `NULL`, поэтому тип `Option<String>`.
- `count(*)` база не объявляет `NOT NULL`; суффикс `!` в псевдониме говорит: значение есть всегда.

`query_as!` не использует `FromRow`: поля структуры проверяются при сборке по именам и типам.

## Что ловится

Нет такого столбца:

```rust
#[tokio::main]
async fn main() {
    let _ = sqlx::query!("SELECT id, title FROM products");
}
```

```text
error: error returned from database: column "title" does not exist at line 3721
 --> src/main.rs:3:13
  |
3 |     let _ = sqlx::query!("SELECT id, title FROM products");
  |             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: this error originates in the macro `$crate::sqlx_macros::expand_query` which comes from the expansion of the macro `sqlx::query` (in Nightly builds, run with -Z macro-backtrace for more info)
```

Забытый `NULL`:

```rust
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let pool = PgPoolOptions::new().connect(&std::env::var("DATABASE_URL").unwrap()).await?;
    let row = sqlx::query!("SELECT description FROM products WHERE id = $1", 1_i64)
        .fetch_one(&pool)
        .await?;
    let text: String = row.description;
    println!("{text}");
    Ok(())
}
```

```text
error[E0308]: mismatched types
 --> src/main.rs:9:24
  |
9 |     let text: String = row.description;
  |               ------   ^^^^^^^^^^^^^^^ expected `String`, found `Option<String>`
  |               |
  |               expected due to this
  |
  = note: expected struct `String`
               found enum `Option<String>`
help: consider using `Option::expect` to unwrap the `Option<std::string::String>` value, panicking if the value is an `Option::None`
  |
9 |     let text: String = row.description.expect("REASON");
  |                                       +++++++++++++++++
```

Неверный тип параметра:

```rust
#[tokio::main]
async fn main() {
    let _ = sqlx::query!("SELECT id FROM products WHERE price > $1", "cheap");
}
```

```text
error[E0308]: mismatched types
 --> src/main.rs:3:70
  |
3 |     let _ = sqlx::query!("SELECT id FROM products WHERE price > $1", "cheap");
  |                                                                      ^^^^^^^
  |                                                                      |
  |                                                                      expected `i32`, found `&str`
  |                                                                      expected due to the type of this binding
```

## Когда использовать

| Критерий | `query` | `query!` |
|---|---|---|
| база при сборке | не нужна | нужна, либо офлайн-данные |
| ошибка в SQL | при выполнении | при сборке |
| динамический текст | да | нет |
| время сборки | меньше | больше |

Похожую роль в Go играет [sqlc](../../../go-databases/modules/05-sqlc/overview.ru.md), который вместо макроса генерирует файлы.

## Попробуйте сами

<details>
<summary>Добавьте в `Product` поле `id: i64`, не меняя запрос. Что произойдёт?</summary>


Ошибка сборки: запрос не возвращает столбец для поля.


</details>

<details>
<summary>Уберите `!` из `"count!"`. Что напечатается?</summary>


Тип станет `Option<i64>`, и `println!("{count}")` не скомпилируется.


</details>

## Ошибки новичка

- ❌ Ставить `!` там, где `NULL` возможен → ✅ получите ошибку декодирования при выполнении.
- ❌ Собирать против базы с другой схемой → ✅ база сборки должна повторять миграции.
- ❌ Динамический SQL в `query!` → ✅ макросу нужен литерал.

## Итоги

- Проверка выполняется при сборке.
- Типы берутся из базы.
- `NULL` отражается в `Option`.
- Нужна база или сохранённое описание.

**Дальше:** несколько запросов как одно целое: [модуль 03](../03-transactions/overview.ru.md).

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Макросы (Rust)](../../../rust/modules/17-macros/overview.ru.md)

## Источники

- [query!](https://docs.rs/sqlx/0.9/sqlx/macro.query.html)
- [query_as!](https://docs.rs/sqlx/0.9/sqlx/macro.query_as.html)
- [Offline mode](https://github.com/launchbadge/sqlx/blob/main/sqlx-cli/README.md)
