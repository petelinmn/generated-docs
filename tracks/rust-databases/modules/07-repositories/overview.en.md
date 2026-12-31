---
title: "07 · Repositories and layers"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 07-repositories
part: 2
levels: [1, 2, 3, 4]
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Repositories and layers

🌐 [Русский](overview.ru.md) · **English**

> A repository gathers database queries in one place, and a scenario decides what counts as one transaction. In Rust functions taking a connection are enough for that.

## In short

The module shows dividing into queries and scenarios, passing a transaction, traits with a fake for tests and translating database errors.

## Key ideas

- Queries live apart from rules.
- A query function takes `&mut PgConnection` and does not know of the transaction.
- The scenario sets the transaction border.
- A trait is needed when there really are two implementations.
- A fake must behave like the real database.

## Minimal example

```rust
use sqlx::postgres::PgPoolOptions;
use sqlx::{PgConnection, PgPool};

/// Queries about products. No rules, only SQL.
mod products {
    use super::PgConnection;

    pub async fn take(db: &mut PgConnection, id: i64, quantity: i32) -> sqlx::Result<bool> {
        let sql = "UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2";
        Ok(sqlx::query(sql).bind(id).bind(quantity).execute(db).await?.rows_affected() == 1)
    }

    pub async fn stock(db: &mut PgConnection, id: i64) -> sqlx::Result<Option<i32>> {
        sqlx::query_scalar("SELECT stock FROM products WHERE id = $1").bind(id).fetch_optional(db).await
    }
}

mod orders {
    use super::PgConnection;

    pub async fn insert(db: &mut PgConnection, product: i64, quantity: i32) -> sqlx::Result<i64> {
        let sql = "INSERT INTO orders (product_id, quantity) VALUES ($1, $2) RETURNING id";
        sqlx::query_scalar(sql).bind(product).bind(quantity).fetch_one(db).await
    }
}

/// The scenario owns the transaction and the rules.
async fn place_order(pool: &PgPool, product: i64, quantity: i32) -> sqlx::Result<Option<i64>> {
    let mut tx = pool.begin().await?;
    if !products::take(&mut tx, product, quantity).await? {
        return Ok(None); // nothing is saved
    }
    let order = orders::insert(&mut tx, product, quantity).await?;
    tx.commit().await?;
    Ok(Some(order))
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL UNIQUE, stock int NOT NULL);
         CREATE TABLE orders (id bigserial PRIMARY KEY,
                              product_id bigint NOT NULL REFERENCES products, quantity int NOT NULL);
         INSERT INTO products (name, stock) VALUES ('Sencha', 5);",
    )
    .execute(&pool)
    .await?;

    println!("{:?}", place_order(&pool, 1, 3).await?);
    println!("{:?}", place_order(&pool, 1, 3).await?);
    let mut db = pool.acquire().await?; // the same function outside a transaction
    println!("stock {:?}", products::stock(&mut db, 1).await?);
    Ok(())
}
```

```text
Some(1)
None
stock Some(2)
```

## When to use it and when not

| Situation | Choice |
|---|---|
| a small service | modules with functions |
| rules are checked without a database | a trait and a fake |
| one query per handler | the query right in the handler |
| changing the database "some day" | not a reason for a trait |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | SQL in one place, functions with an executor, the transaction border |
| [2. Advanced](advanced.en.md) | a repository trait, a fake in tests, translating errors |
| [3. Expert](expert.en.md) | a unit of work, the price of abstraction, code review, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 07-repositories level 5` |
| 6. Tests | not created yet — `/learn rust-databases 07-repositories level 6` |

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [State and configuration (axum)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)
- [The SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)
- [10 · The data access layer (Go databases)](../../../go-databases/modules/10-design/overview.en.md)
