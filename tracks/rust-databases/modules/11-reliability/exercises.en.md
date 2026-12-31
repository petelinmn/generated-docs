---
title: "Exercises: 11 · Reliability"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · Reliability

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Another amount

**Task:** let `pay` return an error if the key has already been used with another amount.

<details>
<summary>Solution</summary>


```rust
let (id, saved): (i64, i32) =
    sqlx::query_as("SELECT id, amount FROM payments WHERE key = $1").bind(key).fetch_one(pool).await?;
if saved != amount {
    return Err(PayError::KeyReused);
}
Ok((id, false))
```


</details>

## 2. Retries in a queue

**Task:** a job may end with an error. Add the number of attempts and a growing pause, and after five failures put it aside for examination.

<details>
<summary>Hint</summary>


The columns `attempts` and `run_at` already suggest the solution.


</details>

<details>
<summary>Solution</summary>


```sql
UPDATE jobs
SET attempts = attempts + 1,
    run_at = now() + (interval '10 seconds' * 2 ^ attempts),
    failed = attempts + 1 >= 5
WHERE id = $1;
```

The selection takes rows with `NOT failed AND run_at <= now()`. Failed jobs are visible to the administrator.


</details>

## 3. Compute the limits

**Task:** a web request must answer within 1 s and makes two database queries. Suggest `acquire_timeout`, `statement_timeout` and a Tokio timeout.

<details>
<summary>Solution</summary>


For example: `acquire_timeout` 200 ms, `statement_timeout` 300 ms, a total request timeout of 950 ms: 200 + 300 + 300 = 800 ms and a margin. One connection is taken for both queries.


</details>
