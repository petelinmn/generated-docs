---
title: "Exercises: 07 · Repositories and layers"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Repositories and layers

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Returning goods

**Task:** add `products::give_back` and a return scenario that deletes the order.

<details>
<summary>Solution</summary>


```rust
async fn return_order(pool: &PgPool, id: i64) -> sqlx::Result<bool> {
    let mut tx = pool.begin().await?;
    let deleted: Option<(i64, i32)> =
        sqlx::query_as("DELETE FROM orders WHERE id = $1 RETURNING product_id, quantity")
            .bind(id)
            .fetch_optional(&mut *tx)
            .await?;
    let Some((product, quantity)) = deleted else { return Ok(false) };
    products::give_back(&mut tx, product, quantity).await?;
    tx.commit().await?;
    Ok(true)
}
```

`DELETE … RETURNING` does not let the goods be returned twice.


</details>

## 2. Check a rule without a database

**Task:** the rule "10% off from three packs" is now inside a scenario with a database. How to check it with an ordinary test?

<details>
<summary>Hint</summary>


A discount needs neither a database nor `async`.


</details>

<details>
<summary>Solution</summary>


Extract `fn total(price: u32, quantity: u32) -> u32` and call it from the scenario. A trait and a fake are superfluous here: a pure function is checked directly.


</details>

## 3. Two tables, one trait

**Task:** design the store methods for "transfer bonuses from one customer to another".

<details>
<summary>Solution</summary>


One method `transfer(from, to, amount) -> Result<(), TransferError>` with the variants `NotEnough` and `NoSuchCustomer`. Two methods `withdraw` and `deposit` would need a shared transaction outside and would let one forget the second.


</details>
