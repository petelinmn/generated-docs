---
title: "Exercises: 10 · Reliability"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Reliability

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Readiness with a database

**Task:** let `/ready` check the database, but no longer than 500 ms.

<details>
<summary>Solution</summary>


```rust
async fn ready(State(pool): State<PgPool>) -> StatusCode {
    let check = sqlx::query("select 1").execute(&pool);
    match tokio::time::timeout(Duration::from_millis(500), check).await {
        Ok(Ok(_)) => StatusCode::OK,
        _ => StatusCode::SERVICE_UNAVAILABLE,
    }
}
```

Careful: if the database is shared by all instances, on its failure all of them become unready at once.


</details>

## 2. Cleaning the buckets

**Task:** remove the records of clients absent for 10 minutes.

<details>
<summary>Hint</summary>


A full bucket does not differ from a new one.


</details>

<details>
<summary>Solution</summary>


```rust
fn forget_idle(&self) {
    let limit = Duration::from_secs(600);
    self.buckets.lock().unwrap().retain(|_, bucket| bucket.filled.elapsed() < limit);
}
```

Call it from a background task once a minute. It is correct if a bucket fills up completely in 10 minutes.


</details>

## 3. A double order

**Task:** a customer pressed "Place the order" twice and got two orders. List the measures on the client and the server.

<details>
<summary>Solution</summary>


The client: disable the button and create a key when the form opens. The server: a mandatory `Idempotency-Key`, a unique index in the database, a saved answer. The client's measures improve convenience, only the server gives a guarantee.


</details>
