---
title: "Exercises: 09 · Performance"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A bulk update

**Task:** update the stock of a thousand products with one query.

<details>
<summary>Hint</summary>


`UPDATE … FROM UNNEST(…)`.


</details>

<details>
<summary>Solution</summary>


```rust
sqlx::query(
    "UPDATE products p SET stock = v.stock
     FROM UNNEST($1::bigint[], $2::int[]) AS v (id, stock) WHERE p.id = v.id",
)
.bind(&ids)
.bind(&stocks)
.execute(&pool)
.await?;
```


</details>

## 2. The next page

**Task:** orders are sorted by `created_at DESC`, times repeat. Write the query of the next page and the index.

<details>
<summary>Solution</summary>


```sql
SELECT id, created_at FROM orders
WHERE customer = $1 AND (created_at, id) < ($2, $3)
ORDER BY created_at DESC, id DESC
LIMIT 20;

CREATE INDEX ON orders (customer, created_at DESC, id DESC);
```


</details>

## 3. Find the cause

**Task:** a handler answers in 15 ms on average, under load in 2 s. The database is 20% loaded, queries in it take 5 ms. Where to look?

<details>
<summary>Solution</summary>


In waiting for a connection: the pool is small, or connections are occupied by something other than queries. A frequent cause is an external HTTP call inside an open transaction. Measure the time of `acquire`, remove the network from the transaction and only then enlarge the pool.


</details>
