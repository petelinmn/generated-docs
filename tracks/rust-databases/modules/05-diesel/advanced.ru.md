---
title: "05 · Diesel: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · Diesel: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

Таблица `products` — из [базовой теории](basics.ru.md).

## Связи и соединения

```rust
use diesel::prelude::*;
use diesel_async::{AsyncConnection, AsyncPgConnection, RunQueryDsl, SimpleAsyncConnection};

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, note -> Nullable<Text>, }
}
diesel::table! {
    orders (id) { id -> Int8, product_id -> Int8, quantity -> Int4, }
}
diesel::joinable!(orders -> products (product_id));
diesel::allow_tables_to_appear_in_same_query!(orders, products);

#[derive(Queryable, Selectable, Identifiable)]
#[diesel(table_name = products, check_for_backend(diesel::pg::Pg))]
struct Product {
    id: i64,
    name: String,
}

#[derive(Queryable, Selectable, Identifiable, Associations)]
#[diesel(table_name = orders, belongs_to(Product), check_for_backend(diesel::pg::Pg))]
#[allow(dead_code)]
struct Order {
    id: i64,
    product_id: i64,
    quantity: i32,
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let mut conn = AsyncPgConnection::establish(url).await?;
    conn.batch_execute(
        "DROP TABLE IF EXISTS orders;
         CREATE TABLE orders (id bigserial PRIMARY KEY,
                              product_id bigint NOT NULL REFERENCES products, quantity int NOT NULL);
         INSERT INTO orders (product_id, quantity) VALUES (1, 2), (1, 5);",
    )
    .await?;

    let teas = products::table
        .order(products::id)
        .select(Product::as_select())
        .load(&mut conn)
        .await?;
    let orders = Order::belonging_to(&teas).select(Order::as_select()).load(&mut conn).await?;
    let grouped = orders.grouped_by(&teas);
    for (tea, orders) in teas.iter().zip(grouped) {
        println!("{}: {:?}", tea.name, orders.iter().map(|o| o.quantity).collect::<Vec<_>>());
    }

    let totals: Vec<(String, Option<i64>)> = products::table
        .left_join(orders::table)
        .group_by(products::name)
        .order(products::name)
        .select((products::name, diesel::dsl::sum(orders::quantity.nullable())))
        .load(&mut conn)
        .await?;
    println!("{totals:?}");
    Ok(())
}
```

```text
Sencha: [2, 5]
Assam: []
[("Assam", None), ("Sencha", Some(7))]
```

Разбор:

- `belonging_to(&teas)` загружает заказы **одним** запросом для всех товаров, `grouped_by` раскладывает их по товарам в памяти. Всего два запроса при любом числе товаров, проблемы N+1 нет.
- `left_join` оставляет товары без заказов, поэтому сумма — `Option`: у ассама она `None`.
- `joinable!` и `allow_tables_to_appear_in_same_query!` генерирует тот же `diesel print-schema`.

## Транзакция

```rust
use diesel::prelude::*;
use diesel_async::{AsyncConnection, AsyncPgConnection, RunQueryDsl};

diesel::table! {
    orders (id) { id -> Int8, product_id -> Int8, quantity -> Int4, }
}

#[derive(Debug, thiserror::Error)]
enum OrderError {
    #[error("too many: {0}")]
    TooMany(i32),
    #[error(transparent)]
    Db(#[from] diesel::result::Error), // required by transaction
}

async fn place(conn: &mut AsyncPgConnection, quantity: i32) -> Result<i64, OrderError> {
    conn.transaction::<_, OrderError, _>(async |conn| {
        let id = diesel::insert_into(orders::table)
            .values((orders::product_id.eq(1), orders::quantity.eq(quantity)))
            .returning(orders::id)
            .get_result::<i64>(conn)
            .await?;
        if quantity > 10 {
            return Err(OrderError::TooMany(quantity)); // rollback
        }
        Ok(id)
    })
    .await
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let mut conn = AsyncPgConnection::establish(url).await?;
    println!("{:?}", place(&mut conn, 1).await.is_ok());
    println!("{}", place(&mut conn, 50).await.unwrap_err());
    println!("orders: {}", orders::table.count().get_result::<i64>(&mut conn).await?);
    Ok(())
}
```

```text
true
too many: 50
orders: 3
```

`Err` из замыкания откатывает транзакцию, `Ok` фиксирует. Тип ошибки обязан уметь `From<diesel::result::Error>`: сам `COMMIT` тоже может сломаться.

## Сырой SQL

Построитель не знает всех возможностей базы. `sql_query` принимает готовый текст, а типы колонок указывает структура:

```rust
use diesel::prelude::*;
use diesel::sql_types::{Int4, Int8, Text};
use diesel_async::{AsyncConnection, AsyncPgConnection, RunQueryDsl};

#[derive(Debug, QueryableByName)]
#[allow(dead_code)]
struct Ranked {
    #[diesel(sql_type = Text)]
    name: String,
    #[diesel(sql_type = Int8)]
    place: i64,
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let mut conn = AsyncPgConnection::establish(url).await?;
    let rows: Vec<Ranked> = diesel::sql_query(
        "SELECT name, rank() OVER (ORDER BY price DESC) AS place FROM products WHERE price > $1",
    )
    .bind::<Int4, _>(100)
    .load(&mut conn)
    .await?;
    println!("{rows:?}");
    Ok(())
}
```

```text
[Ranked { name: "Sencha", place: 1 }, Ranked { name: "Assam", place: 2 }]
```

Здесь компилятор текст не проверяет: такой запрос нужен тест.

## Динамические фильтры

Каждый запрос Diesel имеет свой тип, поэтому `if` с разными ветвями не собирается. `into_boxed()` стирает различие:

```rust
let mut query = products::table.into_boxed();
if let Some(max) = max_price {
    query = query.filter(products::price.le(max));
}
```

## Связанные материалы

- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Запросы Core (SQLAlchemy)](../../../sqlalchemy/modules/02-core-queries/overview.ru.md)

## Источники

- [Diesel: relations](https://diesel.rs/guides/relations)
- [sql_query](https://docs.rs/diesel/2/diesel/fn.sql_query.html)
- [QueryDsl::into_boxed](https://docs.rs/diesel/2/diesel/query_dsl/trait.QueryDsl.html#method.into_boxed)
