---
title: "Exercises: 03 · Transactions"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 03 · Transactions

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Cancelling an order

**Task:** delete an order and return the goods to the stock.

<details>
<summary>Solution</summary>


```rust
let mut tx = pool.begin().await?;
let (product, quantity): (i64, i32) =
    sqlx::query_as("DELETE FROM orders WHERE id = $1 RETURNING product_id, quantity")
        .bind(order)
        .fetch_one(&mut *tx)
        .await?;
sqlx::query("UPDATE products SET stock = stock + $2 WHERE id = $1")
    .bind(product)
    .bind(quantity)
    .execute(&mut *tx)
    .await?;
tx.commit().await?;
```

Cancelling again returns `RowNotFound`, and the goods are not added twice.


</details>

## 2. A shared function

**Task:** write a write-off function callable from different transactions.

<details>
<summary>Hint</summary>


Take a connection, not a pool.


</details>

<details>
<summary>Solution</summary>


```rust
async fn take(conn: &mut sqlx::PgConnection, id: i64, n: i32) -> sqlx::Result<bool> {
    let done = sqlx::query("UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2")
        .bind(id)
        .bind(n)
        .execute(conn)
        .await?;
    Ok(done.rows_affected() == 1)
}
```

The call is `take(&mut tx, 1, 2).await?`. The transaction boundaries stay with the caller.


</details>

## 3. An order of several products

**Task:** how to avoid a deadlock if two orders contain the same products?

<details>
<summary>Solution</summary>


Write the products off in one order, for example by ascending identifier. Retry the remaining deadlocks (`40P01`).


</details>
