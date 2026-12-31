---
title: "03 · Transactions: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 03 · Transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-sqlx-basics/basics.en.md), [transactions in SQL](../../../sql/modules/12-transactions-and-isolation/basics.en.md) · **Time:** ~1.5 h

## What this module is about

An order in the "Tea Stall" is two writes: the order row and the stock write-off. If the program crashes between them or there is not enough tea, an order without goods is left. By the end of the module the reader can:

- combine queries into a transaction;
- rely on rollback on an error;
- tell a query inside a transaction from one next to it.

## Model: a draft that gets signed

A **transaction** is a group of queries that is applied as a whole or not at all. Until the draft is signed (`commit`), others do not see it; a torn draft leaves no trace.

```mermaid
flowchart LR
  B[begin] --> I[insert order] --> U[update stock]
  U -->|enough| C[commit]
  U -->|not enough| D[tx dropped: rollback]
```

## Setup

The PostgreSQL server and the project come from [module 01](../01-sqlx-basics/basics.en.md).

## An order as a whole

```rust
use sqlx::PgPool;
use sqlx::postgres::PgPoolOptions;

#[derive(Debug)]
enum OrderError {
    NotEnough,
    Db(sqlx::Error),
}

impl From<sqlx::Error> for OrderError {
    fn from(error: sqlx::Error) -> Self {
        OrderError::Db(error)
    }
}

async fn place_order(pool: &PgPool, product: i64, quantity: i32) -> Result<i64, OrderError> {
    let mut tx = pool.begin().await?;

    let order: i64 =
        sqlx::query_scalar("INSERT INTO orders (product_id, quantity) VALUES ($1, $2) RETURNING id")
            .bind(product)
            .bind(quantity)
            .fetch_one(&mut *tx)
            .await?;

    let taken = sqlx::query("UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2")
        .bind(product)
        .bind(quantity)
        .execute(&mut *tx)
        .await?;
    if taken.rows_affected() == 0 {
        return Err(OrderError::NotEnough); // tx is dropped here: rollback
    }

    tx.commit().await?;
    Ok(order)
}

#[tokio::main]
async fn main() -> Result<(), OrderError> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL, stock int NOT NULL);
         CREATE TABLE orders (id bigserial PRIMARY KEY,
                              product_id bigint NOT NULL REFERENCES products, quantity int NOT NULL);
         INSERT INTO products (name, stock) VALUES ('Sencha', 5);",
    )
    .execute(&pool)
    .await?;

    println!("{:?}", place_order(&pool, 1, 3).await);
    println!("{:?}", place_order(&pool, 1, 4).await);

    let stock: i32 = sqlx::query_scalar("SELECT stock FROM products").fetch_one(&pool).await?;
    let orders: i64 = sqlx::query_scalar("SELECT count(*) FROM orders").fetch_one(&pool).await?;
    println!("stock {stock}, orders {orders}");
    Ok(())
}
```

```text
Ok(1)
Err(NotEnough)
stock 2, orders 1
```

Walkthrough:

- The first order went through: the stock is 5 − 3 = 2.
- In the second order the `orders` row was already inserted, but `UPDATE` found no sufficient stock. The function left with an error, `tx` was dropped and the insert undone: one order remained.
- `&mut *tx` gives the query the connection tied to the transaction.
- The `stock >= $2` condition checks and writes off in one query, so the stock never goes negative.

Rollback on dropping follows from a Rust rule: a value leaving its scope has its [`Drop`](../../../rust/modules/11-smart-pointers/basics.en.md) called. You cannot forget the rollback with `?`. You can forget `commit`: then the changes vanish without an error.

## Inside and outside

```rust
use sqlx::postgres::PgPoolOptions;

const COUNT: &str = "SELECT count(*) FROM products WHERE name = 'Assam'";

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    let mut tx = pool.begin().await?;
    sqlx::query("INSERT INTO products (name, stock) VALUES ('Assam', 2)").execute(&mut *tx).await?;

    let inside: i64 = sqlx::query_scalar(COUNT).fetch_one(&mut *tx).await?;
    let outside: i64 = sqlx::query_scalar(COUNT).fetch_one(&pool).await?;
    println!("inside {inside}, outside {outside}");

    tx.rollback().await?;
    let after: i64 = sqlx::query_scalar(COUNT).fetch_one(&pool).await?;
    println!("after rollback {after}");
    Ok(())
}
```

```text
inside 1, outside 0
after rollback 0
```

The transaction sees its own insert, while a query through `&pool` goes over another connection and does not. Hence a frequent mistake: one of the function's queries is accidentally run through the pool, and neither rollback nor visibility applies to it.

## When to use

| Criterion | Transaction | One query with a condition |
|---|---|---|
| changes | several | one |
| connection held | until the transaction ends | for the query |
| risk of forgetting `commit` | yes | no |

A transaction holds a connection and locks. E-mails and calls to other services are kept out of it: it cannot roll them back. The same in Go: [transactions with pgx](../../../go-databases/modules/04-transactions/overview.en.md).

## Try it yourself

<details>
<summary>Remove `tx.commit()` from `place_order`. What does the program print?</summary>


The first order returns `Ok(1)`, but the stock is 5 and there are 0 orders: the transaction was rolled back when dropped.


</details>

<details>
<summary>Run the `INSERT` through `pool` instead of `&mut *tx`. How many orders remain?</summary>


Two: the second order's insert is committed separately, and the rollback does not touch it.


</details>

## Beginner mistakes

- ❌ `execute(pool)` inside a transaction → ✅ `execute(&mut *tx)`.
- ❌ A forgotten `commit` → ✅ the last operation of the function.
- ❌ An HTTP request between `begin` and `commit` → ✅ before or after.

## Summary

- A transaction is a value tied to a connection.
- Without `commit` there are no changes.
- An error through `?` rolls everything back.
- It is better to combine the check and the change in one query.

**Next:** how to change the database schema along with the code: [module 04 in the roadmap](../../overview.en.md).

## Related materials

- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [Transactions and isolation (SQL)](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [Transactions (Go)](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [Transaction](https://docs.rs/sqlx/0.9/sqlx/struct.Transaction.html)
- [PostgreSQL: transactions](https://www.postgresql.org/docs/17/tutorial-transactions.html)
