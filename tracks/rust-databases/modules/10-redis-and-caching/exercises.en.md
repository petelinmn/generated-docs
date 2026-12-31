---
title: "Exercises: 10 · Redis and caching"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 10-redis-and-caching
part: 3
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Redis and caching

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. No such product

**Task:** cache the absence of a product for 30 seconds.

<details>
<summary>Hint</summary>


Store the JSON of an `Option<Product>`: absence is written as `null`.


</details>

<details>
<summary>Solution</summary>


```rust
if let Some(text) = redis.get::<_, Option<String>>(&key).await? {
    return Ok(serde_json::from_str::<Option<Product>>(&text)?);
}
let product: Option<Product> = load(id).await?;
let seconds = if product.is_some() { 300 } else { 30 };
let _: () = redis.set_ex(&key, serde_json::to_string(&product)?, seconds).await?;
Ok(product)
```

When a product with this number is created, the key must be invalidated too.


</details>

## 2. Different lifetimes

**Task:** add a random 0–59 seconds to the lifetime without new crates except `getrandom`.

<details>
<summary>Solution</summary>


```rust
let mut byte = [0u8; 1];
getrandom::fill(&mut byte)?;
let seconds = 300 + u64::from(byte[0] % 60);
```

The distribution is slightly uneven, which does not matter for this purpose.


</details>

## 3. What to cache

**Task:** choose for each: the list of products on the main page, a customer's cart, the stock at payment, currency rates from an external service.

<details>
<summary>Solution</summary>


- The list of products: Redis, a few minutes, invalidation on a change.
- The cart: it is data and not a copy. Redis suits as a store with a long lifetime if a loss is acceptable.
- The stock at payment: only the database.
- The rate: a cache is mandatory, otherwise we hit the limit of the foreign service; on its failure give the last value with its time.


</details>
