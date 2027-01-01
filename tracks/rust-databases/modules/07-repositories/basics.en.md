---
title: "07 · Repositories and layers: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Repositories and layers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-sqlx-basics/basics.en.md), [module 03](../03-transactions/basics.en.md) · **Time:** ~1 h

## What this module is about

In the "Tea Stall" the text `UPDATE products …` was found in five handlers, and one of them forgot to check the stock. By the end of the module the reader can:

- keep every query in one place;
- use one function both inside a transaction and without it;
- decide where a transaction starts and ends.

## Model: a storekeeper and a senior salesperson

A storekeeper can do simple things: take three packs off a shelf, write an order into a journal. They do not know why. A senior salesperson runs the whole sale and decides when it has taken place. If the storekeeper "closes the sale" after every movement, it is impossible to cancel it as a whole.

```mermaid
flowchart TD
  H[handler: HTTP] --> S["scenario: place_order<br/>rules + transaction"]
  S --> P["products::take"]
  S --> O["orders::insert"]
  P --> D[(PostgreSQL)]
  O --> D
```

- A **repository** is a set of functions or a type where the queries about one entity are gathered.
- A **scenario** (use case, service) is a domain action: place an order, return goods.

## Setup

The project and the database of [module 01](../01-sqlx-basics/basics.en.md).

## Queries and a scenario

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

Walkthrough:

- The functions of `products` and `orders` take `&mut PgConnection`: one connection. `&mut tx` turns into it by itself: a transaction holds a connection inside.
- Outside a transaction the same connection is taken from the pool with `acquire`.
- `place_order` opens a transaction, calls the queries and commits. On `return Ok(None)` the value `tx` is dropped, and everything is rolled back.
- Queries report facts ("took it" or "no"), and the scenario decides what that means.

## What not to do: a pool inside a query

If a function takes `&PgPool`, it takes **another** connection and ends up outside the transaction:

```rust
use sqlx::PgPool;

async fn rename(pool: &PgPool) -> sqlx::Result<()> {
    let mut tx = pool.begin().await?;
    sqlx::query("UPDATE products SET name = 'Matcha' WHERE id = 1").execute(&mut *tx).await?;
    // takes ANOTHER connection: it is not a part of the transaction
    sqlx::query("UPDATE products SET stock = 100 WHERE id = 2").execute(pool).await?;
    tx.rollback().await
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    rename(&pool).await?;
    let rows: Vec<(String, i32)> =
        sqlx::query_as("SELECT name, stock FROM products ORDER BY id").fetch_all(&pool).await?;
    println!("{rows:?}");
    Ok(())
}
```

```text
[("Sencha", 2), ("Puer", 100)]
```

The name returned to the previous one, while the stock of the second product stayed 100: the rollback did not touch it. The compiler does not help here, so the rule is simple: query functions do not take a pool.

## When to use

| Criterion | SQL in a handler | Query functions | A trait |
|---|---|---|---|
| amount of code | the least | small | more |
| reuse | no | yes | yes |
| checking rules without a database | no | no | yes |
| one transaction for several queries | yes | yes | harder |

For most services the second column is enough. Analogues: the [SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md) and `DbContext` in [EF Core](../../../entity-framework-core/overview.en.md) join the changes by themselves.

## Try it yourself

<details>
<summary>Swap `take` and `insert`. Does the result change?</summary>


No: when goods are lacking, the order is rolled back too. But a number of the sequence is spent.


</details>

<details>
<summary>Remove `tx.commit()`. What does `stock` see?</summary>


The previous 5: without a commit everything is cancelled.


</details>

## Beginner mistakes

- ❌ `commit` inside a query function → ✅ in the scenario.
- ❌ Rules in SQL functions ("if VIP, then…") → ✅ in the scenario.
- ❌ A universal `Repository<T>` with `find_all` → ✅ functions for real questions.

## Summary

- Queries are gathered by entities.
- The connection is passed from outside.
- The scenario owns the transaction.

**Next:** how to check all this on a real database: [module 08](../08-testing/overview.en.md).

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [State and configuration (axum)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)
- [The SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [sqlx::Transaction](https://docs.rs/sqlx/0.9.1/sqlx/struct.Transaction.html)
- [sqlx::Executor](https://docs.rs/sqlx/0.9.1/sqlx/trait.Executor.html)
