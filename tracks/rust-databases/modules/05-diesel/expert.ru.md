---
title: "05 · Diesel: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · Diesel: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Синхронный или асинхронный

| | `diesel` | `diesel-async` |
|---|---|---|
| драйвер PostgreSQL | `libpq` (C) | `tokio-postgres` (Rust) |
| в async-сервисе | через `spawn_blocking` или `deadpool-diesel` | напрямую |
| конвейер запросов | нет | есть, при общем `&conn` |
| миграции `diesel_migrations` | напрямую | через обёртку `AsyncMigrationHarness` |

## Пул соединений

Функция `deadpool` крейта `diesel-async` (есть также `bb8` и `mobc`):

```rust
use diesel::prelude::*;
use diesel_async::pooled_connection::{AsyncDieselConnectionManager, deadpool::Pool};
use diesel_async::{AsyncPgConnection, RunQueryDsl};

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, note -> Nullable<Text>, }
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let manager = AsyncDieselConnectionManager::<AsyncPgConnection>::new(url);
    let pool = Pool::builder(manager).max_size(5).build()?;

    let mut conn = pool.get().await?;
    println!("{}", products::table.count().get_result::<i64>(&mut conn).await?);
    Ok(())
}
```

```text
2
```

## Инструменты

| Команда `diesel_cli` | Действие |
|---|---|
| `diesel setup` | создать базу и папку миграций |
| `diesel migration generate имя` | пара файлов `up.sql` и `down.sql` |
| `diesel migration run` | применить и обновить `schema.rs` |
| `diesel print-schema` | вывести `table!` по базе |

> ⚠️ Проверить: команды `diesel_cli` приведены по документации и не запускались; в примерах схема написана вручную.

## Соответствие типов

| PostgreSQL | Diesel | Rust |
|---|---|---|
| `bigint` | `Int8` | `i64` |
| `integer` | `Int4` | `i32` |
| `text` | `Text` | `String` |
| `timestamptz` | `Timestamptz` | `chrono::DateTime<Utc>` |
| `numeric` | `Numeric` | `bigdecimal::BigDecimal` |
| `uuid` | `Uuid` | `uuid::Uuid` |
| `jsonb` | `Jsonb` | `serde_json::Value` |

Типы из сторонних крейтов включаются функциями `chrono`, `numeric`, `uuid`, `serde_json`.

## Подвохи

- `check_for_backend(diesel::pg::Pg)` делает сообщения понятнее: указывается поле с неподходящим типом, а не весь запрос.
- `AsChangeset` пропускает поля со значением `None`. Записать `NULL` позволяет `Option<Option<T>>` или `treat_none_as_null = true`.
- Таблицы шире 32 колонок требуют функции `64-column-tables` или больше, и сборка замедляется.
- `Queryable` без `Selectable` сопоставляет поля **по порядку**. Две соседние колонки одного типа можно перепутать без ошибки.
- `delete(table)` без фильтра удаляет всё, и компилятор не возразит.

## Вопросы с собеседований

<details>
<summary>Как Diesel проверяет запросы без базы?</summary>


Типами, построенными из `table!`.


</details>

<details>
<summary>Что если `table!` разошёлся с базой?</summary>


Ошибка появится во время работы, поэтому схему генерируют.


</details>

<details>
<summary>Почему для вставки другая структура?</summary>


У новой строки нет значений, создаваемых базой.


</details>

<details>
<summary>Как Diesel избегает N+1?</summary>


Связи грузятся явно: `belonging_to` делает один запрос на весь список.


</details>

<details>
<summary>Как собрать запрос с необязательными фильтрами?</summary>


`into_boxed()`.


</details>

<details>
<summary>Что делает `optional()`?</summary>


Превращает `NotFound` в `None`.


</details>

<details>
<summary>Можно ли использовать обычный Diesel в axum?</summary>


Да, но вызовы блокируют поток: их выносят в `spawn_blocking`.


</details>

<details>
<summary>Как записать `NULL` через `AsChangeset`?</summary>


`Option<Option<T>>` или `treat_none_as_null`.


</details>

<details>
<summary>Когда откатывается `transaction`?</summary>


Когда замыкание вернуло `Err` или его будущее брошено.


</details>

<details>
<summary>Чем опасен `sql_query`?</summary>


Компилятор не проверяет текст и типы.


</details>

## Чек-лист code review

- `schema.rs` сгенерирован, а не поправлен вручную.
- Есть `as_select()` и `check_for_backend`.
- Нет запросов в цикле.
- `sql_query` покрыт тестом, значения переданы через `bind`.
- У `update` и `delete` есть фильтр.

## Связанные материалы

- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Запросы Core (SQLAlchemy)](../../../sqlalchemy/modules/02-core-queries/overview.ru.md)

## Источники

- [diesel-async](https://docs.rs/diesel-async/0.10/diesel_async/)
- [diesel_cli](https://github.com/diesel-rs/diesel/tree/main/diesel_cli)
- [AsChangeset](https://docs.rs/diesel/2/diesel/query_builder/trait.AsChangeset.html)
