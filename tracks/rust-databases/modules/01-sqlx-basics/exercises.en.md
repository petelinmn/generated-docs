---
title: "Exercises: 01 · sqlx: queries and the pool"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 01 · sqlx: queries and the pool

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Search by name

**Task:** find products by a part of the name, case-insensitively.

<details>
<summary>Solution</summary>


```rust
let found: Vec<Product> = sqlx::query_as("SELECT id, name, price FROM products WHERE name ILIKE $1")
    .bind(format!("%{part}%"))
    .fetch_all(&pool)
    .await?;
```

Formatting into the value is safe; `%` and `_` inside `part` are escaped if needed.


</details>

## 2. Selection by a list

**Task:** select products by identifiers.

<details>
<summary>Hint</summary>


`ANY`.


</details>

<details>
<summary>Solution</summary>


```rust
let ids: Vec<i64> = vec![1, 3];
sqlx::query_as("SELECT id, name, price FROM products WHERE id = ANY($1)")
    .bind(&ids)
    .fetch_all(&pool)
    .await?;
```


</details>

## 3. Your own error

**Task:** turn a duplicate name into `ShopError::Exists`.

<details>
<summary>Solution</summary>


```rust
match result {
    Err(sqlx::Error::Database(e)) if e.is_unique_violation() => Err(ShopError::Exists),
    Err(other) => Err(ShopError::Db(other)),
    Ok(_) => Ok(()),
}
```


</details>
