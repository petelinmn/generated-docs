---
title: "05 · Diesel: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · Diesel: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-migrations/basics.en.md), [generics](../../../rust/modules/08-traits-and-generics/basics.en.md) · **Time:** ~1.5 h

## What this module is about

In [module 02](../02-checked-queries/basics.en.md) SQL was checked by the database during the build. Diesel goes another way: the "Tea Stall" schema is written in code, and the compiler itself checks the queries. By the end of the module the reader can:

- describe a table;
- read, add and change rows;
- understand which SQL comes out.

## Model: a construction set with grooves

Parts of a construction set connect only if the grooves fit. A **query builder** is the same: `products::price` knows it is an `Int4`, and only a number fits `.lt()`. The finished construction becomes SQL when executed.

```mermaid
flowchart LR
  T[table! schema] --> Q[query as a Rust type]
  Q -->|types match| S[SQL + binds]
  Q -->|types differ| E[compile error]
  S --> D[(PostgreSQL)]
  D --> R[structs]
```

## Setup

The server comes from [module 01](../01-sqlx-basics/basics.en.md). Dependencies:

```bash
cargo add diesel --no-default-features --features postgres_backend
cargo add diesel-async --features postgres
cargo add tokio --features full
cargo add anyhow
```

Ordinary Diesel talks to PostgreSQL through the C library `libpq` and blocks the thread. `diesel-async` uses a driver in Rust, and `libpq` need not be installed.

## Reading and writing

```rust
use diesel::prelude::*;
use diesel_async::{AsyncConnection, AsyncPgConnection, RunQueryDsl, SimpleAsyncConnection};

diesel::table! {
    products (id) {
        id -> Int8,
        name -> Text,
        price -> Int4,
        note -> Nullable<Text>,
    }
}

#[derive(Debug, Queryable, Selectable)]
#[diesel(table_name = products, check_for_backend(diesel::pg::Pg))]
#[allow(dead_code)]
struct Product {
    id: i64,
    name: String,
    price: i32,
}

#[derive(Insertable)]
#[diesel(table_name = products)]
struct NewProduct<'a> {
    name: &'a str,
    price: i32,
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let mut conn = AsyncPgConnection::establish(url).await?;
    conn.batch_execute(
        "DROP TABLE IF EXISTS _sqlx_migrations, orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL,
                                price int NOT NULL, note text);",
    )
    .await?;

    let teas = [
        NewProduct { name: "Sencha", price: 450 },
        NewProduct { name: "Assam", price: 390 },
    ];
    let ids: Vec<i64> = diesel::insert_into(products::table)
        .values(&teas)
        .returning(products::id)
        .get_results(&mut conn)
        .await?;
    println!("added {ids:?}");

    let changed = diesel::update(products::table.filter(products::price.lt(400)))
        .set(products::price.eq(products::price + 20))
        .execute(&mut conn)
        .await?;
    println!("changed {changed}");

    let cheap = products::table
        .filter(products::price.lt(430))
        .order(products::name)
        .select(Product::as_select())
        .load(&mut conn)
        .await?;
    println!("{cheap:?}");

    let missing = products::table
        .find(99)
        .select(products::name)
        .first::<String>(&mut conn)
        .await
        .optional()?;
    println!("{missing:?}");
    Ok(())
}
```

```text
added [1, 2]
changed 1
[Product { id: 2, name: "Assam", price: 410 }]
None
```

Walkthrough:

- **`table!`** describes the table to the compiler. It does not create the table: that is still the job of [migrations](../04-migrations/basics.en.md). `Nullable<Text>` corresponds to `Option<String>`.
- `Insertable` is what we insert, `Queryable` is what we read. These are different structs: a new product has no `id` yet.
- `returning(products::id)` returned the identifiers of both rows.
- `products::price + 20` is computed by the database: there will be no [lost update](../03-transactions/advanced.en.md).
- `Product::as_select()` selects the three columns of the struct and does not ask for `note`.
- `first` on an empty result gives a `NotFound` error, `optional()` turns it into `None`.

## Which SQL comes out

```rust
use diesel::prelude::*;

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, note -> Nullable<Text>, }
}

fn main() {
    let query = products::table
        .filter(products::price.lt(400).or(products::note.is_null()))
        .order(products::price.desc())
        .select((products::name, products::price))
        .limit(10);
    println!("{}", diesel::debug_query::<diesel::pg::Pg, _>(&query));
}
```

```text
SELECT "products"."name", "products"."price" FROM "products" WHERE (("products"."price" < $1) OR ("products"."note" IS NULL)) ORDER BY "products"."price" DESC LIMIT $2 -- binds: [400, 10]
```

A query can be printed without running it. Values always go as parameters, so SQL injection is impossible.

## A type error

```rust
use diesel::prelude::*;

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, }
}

fn main() {
    let query = products::table.filter(products::price.eq("cheap"));
    println!("{}", diesel::debug_query::<diesel::pg::Pg, _>(&query));
}
```

```text
error[E0277]: the trait bound `&str: AsExpression<Integer>` is not satisfied
   --> src/main.rs:8:56
    |
  8 |     let query = products::table.filter(products::price.eq("cheap"));
    |                                                        ^^ the trait `AsExpression<Integer>` is not implemented for `&str`
    |
help: `&str` implements trait `AsExpression<T>`
   --> ~/.cargo/registry/diesel-2.4.1\src\type_impls\primitives.rs:119:14
    |
```

Comparing a numeric column with a string does not build (the start of the message is shown). Diesel's messages are long: read the first line and the place in your own code.

## When to use

| Criterion | Diesel | sqlx | SeaORM |
|---|---|---|---|
| checking | by the compiler from `table!` | by the database at build time | partly at run time |
| form of a query | methods | SQL | methods and entities |
| dynamic filters | handy | a string builder | handy |
| rare DBMS features | `sql_query` | as is | `Statement` |
| compile time | grows noticeably | moderate | grows noticeably |

## Try it yourself

<details>
<summary>Add a field `origin: String` to `Product` without changing `table!`. What happens?</summary>


A compile error: there is no such column in the schema.


</details>

<details>
<summary>Declare `price -> Text` in `table!` although the database has a number. Does the compiler find it?</summary>


No: it trusts `table!`. The error appears at run time, which is why the schema is generated from the database.


</details>

## Beginner mistakes

- ❌ A `table!` written by hand and forgotten → ✅ `diesel print-schema` after every migration.
- ❌ Reading without `select` into a struct with another field order → ✅ `Selectable` and `as_select()`.
- ❌ `RunQueryDsl` from `diesel` instead of `diesel_async` → ✅ import it from `diesel_async`, otherwise `await` does not work.

## Summary

- The schema is described by types, the compiler checks a query.
- Reading and inserting need different structs.
- `debug_query` shows the SQL.
- Generation keeps the schema and the database in step.

**Next:** an ORM with entities and asynchrony out of the box: [module 06](../06-sea-orm/overview.en.md).

## Related materials

- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [Transactions](../03-transactions/overview.en.md)
- [Migrations](../04-migrations/overview.en.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.en.md)
- [Core queries (SQLAlchemy)](../../../sqlalchemy/modules/02-core-queries/overview.en.md)

## Sources

- [Diesel: getting started](https://diesel.rs/guides/getting-started)
- [diesel::prelude](https://docs.rs/diesel/2/diesel/prelude/index.html)
- [diesel-async](https://docs.rs/diesel-async/0.10/diesel_async/)
