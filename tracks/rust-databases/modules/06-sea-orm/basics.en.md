---
title: "06 · SeaORM: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · SeaORM: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-diesel/basics.en.md) · **Time:** ~1 h

## What this module is about

Most of the "Tea Stall" code is monotonous operations: create a product, read, change, delete. An **ORM** (object-relational mapping) takes them over: table rows become Rust values, and the library writes the SQL. By the end of the module the reader can:

- describe a table with an entity;
- perform the four main operations;
- explain why `Model` and `ActiveModel` are both needed.

## Model: a card and a change form

A product card shows what is in the database: all fields are filled in. That is the **`Model`**. To change the price a form is filled in with only the new value: "price: 460". That is the **`ActiveModel`**. An empty box of the form means "leave as is", not "erase".

```mermaid
flowchart LR
  E[Entity: table] -->|find| M[Model: full row]
  M -->|into_active_model| A[ActiveModel: Set / Unchanged / NotSet]
  A -->|insert, update| D[(PostgreSQL)]
  D -->|returned row| M
```

## Setup

The server comes from [module 01](../01-sqlx-basics/basics.en.md). Dependencies:

```bash
cargo add sea-orm --features sqlx-postgres,runtime-tokio,macros
cargo add tokio --features full
cargo add anyhow
```

## Four operations

```rust
use sea_orm::{
    ActiveModelTrait, ColumnTrait, ConnectionTrait, Database, EntityTrait, IntoActiveModel,
    ModelTrait, QueryFilter, QueryOrder, Set,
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
    pub enum Relation {}

    impl ActiveModelBehavior for ActiveModel {}
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let db = Database::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    db.execute_unprepared(
        "DROP TABLE IF EXISTS orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL, price int NOT NULL);",
    )
    .await?;

    let new = product::ActiveModel { name: Set("Sencha".into()), price: Set(450), ..Default::default() };
    let sencha = new.insert(&db).await?;
    println!("{sencha:?}");

    let mut change = sencha.into_active_model();
    change.price = Set(460);
    let sencha = change.update(&db).await?;
    println!("{sencha:?}");

    let cheap = product::Entity::find()
        .filter(product::Column::Price.lt(500))
        .order_by_asc(product::Column::Name)
        .all(&db)
        .await?;
    println!("found {}", cheap.len());

    sencha.delete(&db).await?;
    println!("{:?}", product::Entity::find_by_id(1).one(&db).await?);
    Ok(())
}
```

```text
Model { id: 1, name: "Sencha", price: 450 }
Model { id: 1, name: "Sencha", price: 460 }
found 1
None
```

Walkthrough:

- `DeriveEntityModel` creates the rest from `Model`: `Entity`, `Column`, `ActiveModel`. Everything lies in the `product` module, so the names are the same for all tables.
- `..Default::default()` leaves `id` in the `NotSet` state: the database assigns it.
- `insert` returned a ready `Model` with an identifier.
- `update` changed only the price. The model was turned into an `ActiveModel` whose other fields are marked `Unchanged`.
- `one` returns an `Option`: the deleted product is absent, and that is not an error.

`Database::connect` creates an sqlx pool, so a `DatabaseConnection` is passed to handlers by reference and needs no wrapper.

## Which SQL runs

```rust
use sea_orm::{ActiveModelTrait, DbBackend, EntityTrait, QueryTrait, Set, Unchanged};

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

fn main() {
    let change = product::ActiveModel { id: Unchanged(1), price: Set(460), ..Default::default() };
    println!("changed: {}", change.is_changed());
    println!("{}", product::Entity::update(change).validate().unwrap().build(DbBackend::Postgres));
}
```

```text
changed: true
UPDATE "products" SET "price" = 460 WHERE "products"."id" = 1
```

One column got into the `UPDATE`, and `Unchanged(1)` became the condition.

## When to use

| Criterion | SeaORM | Diesel | sqlx |
|---|---|---|---|
| typical CRUD | the least code | medium | the most |
| a forgotten required field | a database error | a compile error | a database error |
| asynchrony | built in | the `diesel-async` crate | built in |
| a way out to SQL | `Statement`, a shared sqlx pool | `sql_query` | always |

Libraries of a similar spirit: [GORM](../../../go-databases/modules/06-gorm/overview.en.md) in Go and the [SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md) in Python. The difference from the latter: SeaORM has no session tracking objects, every change is sent by you.

## Try it yourself

<details>
<summary>Change a field of the `Model` itself and call `update` without `into_active_model`. What happens?</summary>


It does not build: `Model` has no `update` method. This guards against the idea that changing an object gets into the database by itself.


</details>

<details>
<summary>Call `sencha.into_active_model().update(&db)` without changing anything. Does an `UPDATE` run?</summary>


No: there are no changed fields, and SeaORM only reads the row.


</details>

## Beginner mistakes

- ❌ A forgotten required field in an `ActiveModel` → ✅ a test of the insert: the compiler stays silent.
- ❌ `Set(None)` where the field was to be left alone → ✅ `NotSet`.
- ❌ Querying related rows in a loop → ✅ `load_many`.

## Summary

- `Model` is what was read, `ActiveModel` is a change.
- Only `Set` fields get into the query.
- Changes are sent explicitly.
- Some errors are visible only at run time.

**Next:** how to keep the ORM from spreading over the whole service: [module 07 in the roadmap](../../overview.en.md).

## Related materials

- [Diesel](../05-diesel/overview.en.md)
- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [GORM (Go)](../../../go-databases/modules/06-gorm/overview.en.md)
- [The session (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.en.md)

## Sources

- [SeaORM: documentation](https://www.sea-ql.org/SeaORM/docs/index/)
- [ActiveModel](https://docs.rs/sea-orm/2/sea_orm/entity/trait.ActiveModelTrait.html)
