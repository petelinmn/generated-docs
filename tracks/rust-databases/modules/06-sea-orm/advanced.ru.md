---
title: "06 · SeaORM: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · SeaORM: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Связи, частичная выборка, транзакция

```rust
use sea_orm::{
    ActiveModelTrait, ConnectionTrait, Database, DbErr, EntityTrait, FromQueryResult, LoaderTrait,
    PaginatorTrait, QueryOrder, QuerySelect, Set, TransactionTrait,
};

mod product {
    use sea_orm::entity::prelude::*;

    #[derive(Clone, Debug, PartialEq, DeriveEntityModel)]
    #[sea_orm(table_name = "products")]
    pub struct Model {
        #[sea_orm(primary_key)]
        pub id: i64,
        pub name: String,
        pub price: i32,
    }

    #[derive(Copy, Clone, Debug, EnumIter, DeriveRelation)]
    pub enum Relation {
        #[sea_orm(has_many = "super::order::Entity")]
        Orders,
    }

    impl Related<super::order::Entity> for Entity {
        fn to() -> RelationDef {
            Relation::Orders.def()
        }
    }

    impl ActiveModelBehavior for ActiveModel {}
}

mod order {
    use sea_orm::entity::prelude::*;

    #[derive(Clone, Debug, PartialEq, DeriveEntityModel)]
    #[sea_orm(table_name = "orders")]
    pub struct Model {
        #[sea_orm(primary_key)]
        pub id: i64,
        pub product_id: i64,
        pub quantity: i32,
    }

    #[derive(Copy, Clone, Debug, EnumIter, DeriveRelation)]
    pub enum Relation {
        #[sea_orm(
            belongs_to = "super::product::Entity",
            from = "Column::ProductId",
            to = "super::product::Column::Id"
        )]
        Product,
    }

    impl Related<super::product::Entity> for Entity {
        fn to() -> RelationDef {
            Relation::Product.def()
        }
    }

    impl ActiveModelBehavior for ActiveModel {}
}

#[derive(Debug, FromQueryResult)]
#[allow(dead_code)]
struct Label {
    name: String,
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let db = Database::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    db.execute_unprepared(
        "DROP TABLE IF EXISTS orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL, price int NOT NULL);
         CREATE TABLE orders (id bigserial PRIMARY KEY,
                              product_id bigint NOT NULL REFERENCES products, quantity int NOT NULL);
         INSERT INTO products (name, price) VALUES ('Sencha', 450), ('Assam', 390);
         INSERT INTO orders (product_id, quantity) VALUES (1, 2), (1, 5);",
    )
    .await?;

    let teas = product::Entity::find().order_by_asc(product::Column::Id).all(&db).await?;
    let orders = teas.load_many(order::Entity, &db).await?; // one more query for all teas
    for (tea, orders) in teas.iter().zip(orders) {
        println!("{}: {:?}", tea.name, orders.iter().map(|o| o.quantity).collect::<Vec<_>>());
    }

    let labels = product::Entity::find()
        .select_only()
        .column(product::Column::Name)
        .order_by_asc(product::Column::Name)
        .into_model::<Label>()
        .all(&db)
        .await?;
    println!("{labels:?}");

    let result = db
        .transaction::<_, (), DbErr>(|tx| {
            Box::pin(async move {
                let order = order::ActiveModel {
                    product_id: Set(1),
                    quantity: Set(50),
                    ..Default::default()
                };
                order.insert(tx).await?;
                Err(DbErr::Custom("too many".into())) // rollback
            })
        })
        .await;
    println!("{}, orders {}", result.unwrap_err(), order::Entity::find().count(&db).await?);
    Ok(())
}
```

```text
Sencha: [2, 5]
Assam: []
[Label { name: "Assam" }, Label { name: "Sencha" }]
Custom Error: too many, orders 2
```

Разбор:

- `has_many` и `belongs_to` описывают связь с двух сторон, `Related` подключает её к методам.
- `load_many` делает один запрос `… WHERE product_id IN (…)` для всех товаров. Альтернатива — `find_with_related`: один `LEFT JOIN`, где данные товара повторяются в каждой строке.
- `select_only` с `into_model` читает лишь нужные колонки в свою структуру.
- `transaction` откатывает всё при `Err`. Замыкание возвращает закреплённое будущее, отсюда `Box::pin`.

| Загрузка | Запросов | Когда |
|---|---|---|
| `load_many`, `load_one` | 2 | список и его связи |
| `find_with_related` | 1 с `JOIN` | мало строк, фильтр по связи |
| `model.find_related(…)` | 1 на модель | одна модель; в цикле — N+1 |

## Ошибки, которых не видит компилятор

```rust
use sea_orm::{ActiveModelTrait, Database, Set};

mod product {
    use sea_orm::entity::prelude::*;

    #[derive(Clone, Debug, PartialEq, DeriveEntityModel)]
    #[sea_orm(table_name = "products")]
    pub struct Model {
        #[sea_orm(primary_key)]
        pub id: i64,
        pub name: String,
        pub price: i32,
    }

    #[derive(Copy, Clone, Debug, EnumIter, DeriveRelation)]
    pub enum Relation {}

    impl ActiveModelBehavior for ActiveModel {}
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let db = Database::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;

    let no_price = product::ActiveModel { name: Set("Oolong".into()), ..Default::default() };
    println!("insert: {}", no_price.insert(&db).await.unwrap_err());

    let no_id = product::ActiveModel { price: Set(1), ..Default::default() };
    println!("update: {}", no_id.update(&db).await.unwrap_err());
    Ok(())
}
```

```text
insert: Query Error: error returned from database: null value in column "price" of relation "products" violates not-null constraint at line 1988
update: Primay key not set for UpdateOne
```

Пропущенная цена превратилась в `NULL` и была отвергнута ограничением базы. Обновление без первичного ключа SeaORM отклоняет сама.

## Связанные материалы

- [Diesel](../05-diesel/overview.ru.md)
- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [GORM (Go)](../../../go-databases/modules/06-gorm/overview.ru.md)
- [Сессия (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.ru.md)

## Источники

- [Relations: one to many](https://www.sea-ql.org/SeaORM/docs/relation/one-to-many/)
- [LoaderTrait](https://docs.rs/sea-orm/2/sea_orm/query/trait.LoaderTrait.html)
- [Transactions](https://www.sea-ql.org/SeaORM/docs/advanced-query/transaction/)
