---
title: "Exercises: 08 · Testing code with a database"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Testing code with a database

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Check a constraint

**Task:** prove that the database does not accept a negative stock.

<details>
<summary>Solution</summary>


```rust
#[sqlx::test(fixtures("products"))]
async fn stock_cannot_be_negative(pool: PgPool) {
    let error = sqlx::query("UPDATE products SET stock = -1").execute(&pool).await.unwrap_err();
    assert!(error.as_database_error().unwrap().is_check_violation());
}
```


</details>

## 2. A test with a guaranteed race

**Task:** the check with twenty customers is probabilistic. Make the order definite.

<details>
<summary>Hint</summary>


Two transactions in one test whose steps you interleave yourself.


</details>

<details>
<summary>Solution</summary>


```rust
let mut first = pool.begin().await?;
let mut second = pool.begin().await?;
let a = read_stock(&mut first).await?;
let b = read_stock(&mut second).await?; // both saw the same value
write_stock(&mut first, a - 1).await?;
first.commit().await?;
write_stock(&mut second, b - 1).await?;
second.commit().await?;
assert_eq!(read_stock(&mut *pool.acquire().await?).await?, a - 1); // one sale is lost
```


</details>

## 3. A slow suite

**Task:** 800 tests take 9 minutes, 600 of them check discounts through the database. What to suggest?

<details>
<summary>Solution</summary>


Move the computation of discounts to pure functions and check it without a database: that is seconds. Keep a few tests that the scenario passes the right data to the computation. For the other 200, a template database and `tmpfs`.


</details>
