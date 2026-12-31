---
title: "Exercises: 02 · Compile-time checked queries"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 02 · Compile-time checked queries

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A selection function

**Task:** return products more expensive than a threshold.

<details>
<summary>Solution</summary>


```rust
async fn expensive(pool: &PgPool, min: i32) -> sqlx::Result<Vec<Product>> {
    sqlx::query_as!(Product, "SELECT name, price, description FROM products WHERE price > $1", min)
        .fetch_all(pool)
        .await
}
```


</details>

## 2. A value instead of NULL

**Task:** get a `String`, substituting an empty string.

<details>
<summary>Hint</summary>


`coalesce` and a suffix.


</details>

<details>
<summary>Solution</summary>


```sql
SELECT coalesce(description, '') AS "description!" FROM products
```


</details>

## 3. Insert with a returned value

**Task:** add a product and get its identifier.

<details>
<summary>Solution</summary>


```rust
let id: i64 = sqlx::query_scalar!(
    "INSERT INTO products (name, price) VALUES ($1, $2) RETURNING id",
    name,
    price
)
.fetch_one(pool)
.await?;
```


</details>
