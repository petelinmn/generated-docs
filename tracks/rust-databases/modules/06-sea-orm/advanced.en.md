---
title: "06 · SeaORM: advanced"
lang: en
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

# 06 · SeaORM: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Relations, a partial select, a transaction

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

Walkthrough:

- `has_many` and `belongs_to` describe the relation from both sides, `Related` connects it to the methods.
- `load_many` makes one query `… WHERE product_id IN (…)` for all products. The alternative is `find_with_related`: one `LEFT JOIN` where the product data is repeated in every row.
- `select_only` with `into_model` reads only the needed columns into your own struct.
- `transaction` rolls everything back on `Err`. The closure returns a pinned future, hence `Box::pin`.

| Loading | Queries | When |
|---|---|---|
| `load_many`, `load_one` | 2 | a list and its relations |
| `find_with_related` | 1 with a `JOIN` | few rows, a filter by the relation |
| `model.find_related(…)` | 1 per model | a single model; in a loop it is N+1 |

## Errors the compiler does not see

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

The omitted price became `NULL` and was rejected by a database constraint. An update without a primary key is refused by SeaORM itself.

## Related materials

- [Diesel](../05-diesel/overview.en.md)
- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [GORM (Go)](../../../go-databases/modules/06-gorm/overview.en.md)
- [The session (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.en.md)

## Sources

- [Relations: one to many](https://www.sea-ql.org/SeaORM/docs/relation/one-to-many/)
- [LoaderTrait](https://docs.rs/sea-orm/2/sea_orm/query/trait.LoaderTrait.html)
- [Transactions](https://www.sea-ql.org/SeaORM/docs/advanced-query/transaction/)
