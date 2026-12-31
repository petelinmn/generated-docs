---
title: "Exercises: 02 · Runtime and tasks"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Exercises: 02 · Runtime and tasks

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Sum of stocks

**Task:** ask three warehouses concurrently and add the answers.

<details>
<summary>Solution</summary>


```rust
let (a, b, c) = tokio::join!(stock(1), stock(2), stock(3));
let total = a + b + c;
```


</details>

## 2. Results in starting order

**Task:** with a `JoinSet` get results in identifier order.

<details>
<summary>Hint</summary>


Return a pair from the task.


</details>

<details>
<summary>Solution</summary>


```rust
let mut set = JoinSet::new();
for id in ids {
    set.spawn(async move { (id, check(id).await) });
}
let mut results = set.join_all().await;
results.sort_by_key(|(id, _)| *id);
```


</details>

## 3. A heavy computation

**Task:** compute a report without stopping the server.

<details>
<summary>Solution</summary>


```rust
let report = tokio::task::spawn_blocking(move || build_report(orders)).await?;
```

Bound the number of simultaneous computations with a semaphore.


</details>
