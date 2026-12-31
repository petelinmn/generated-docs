---
title: "Exercises: 11 · Diagnostics and performance"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · Diagnostics and performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Slow functions in the log

**Task:** log a warning if an asynchronous action took longer than a limit.

<details>
<summary>Solution</summary>


```rust
async fn watched<T>(name: &str, limit: Duration, work: impl Future<Output = T>) -> T {
    let start = Instant::now();
    let result = work.await;
    let spent = start.elapsed();
    if spent > limit {
        tracing::warn!(name, ?spent, "slow operation");
    }
    result
}
```


</details>

## 2. Find the cause

**Task:** a handler calls `std::fs::read_to_string` for a file on a network drive. Usually everything is fast, but once a week the service freezes. Explain and fix.

<details>
<summary>Solution</summary>


When the drive answers slowly, the call holds a runtime thread. As soon as there are as many such calls as threads, everything freezes. The fix is `tokio::fs::read_to_string` with a `timeout`, and a cache of the content if the file rarely changes.


</details>

## 3. The order of locks

**Task:** fix `transfer` so that there is no deadlock.

<details>
<summary>Hint</summary>


Agree on an order by address or number.


</details>

<details>
<summary>Solution</summary>


```rust
async fn transfer(accounts: &[Mutex<i32>], from: usize, to: usize) {
    if from == to {
        return;
    }
    let (first, second) = (from.min(to), from.max(to));
    let mut low = accounts[first].lock().await;
    let mut high = accounts[second].lock().await;
    let (source, target) = if from < to { (&mut low, &mut high) } else { (&mut high, &mut low) };
    **source -= 1;
    **target += 1;
}
```

The equality check is mandatory: a Tokio mutex is not reentrant, and a second `lock` of the same account would hang.


</details>
