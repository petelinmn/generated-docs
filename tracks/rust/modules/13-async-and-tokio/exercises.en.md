---
title: "Exercises: 13 · Async and Tokio"
lang: en
track: rust
kind: module
doc: exercises
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-07
---

# Exercises: 13 · Async and Tokio

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. All at once

**Task:** spawn a task for each of 1–5 returning its square; add the results.

**Expected result:** `55`.

<details><summary>Hint</summary>

`JoinSet` and `join_next`.

</details>

<details><summary>Solution</summary>

`src/main.rs`:

```rust
use tokio::task::JoinSet;

#[tokio::main]
async fn main() {
    let mut set = JoinSet::new();
    for n in 1..=5u32 {
        set.spawn(async move { n * n });
    }
    let mut total = 0;
    while let Some(result) = set.join_next().await {
        total += result.unwrap();
    }
    println!("{total}");
}
```

```console
$ cargo run -q
55
```

</details>

## 2. Timeout with a fallback

**Task:** write a function returning `"cached"` when the request takes longer than 20 ms.

**Expected result:** `fresh cached`.

<details><summary>Hint</summary>

`timeout(...).await.unwrap_or(...)`.

</details>

<details><summary>Solution</summary>

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::{sleep, timeout};

async fn request(ms: u64) -> &'static str {
    sleep(Duration::from_millis(ms)).await;
    "fresh"
}

async fn load(ms: u64) -> &'static str {
    timeout(Duration::from_millis(20), request(ms))
        .await
        .unwrap_or("cached")
}

#[tokio::main]
async fn main() {
    println!("{} {}", load(1).await, load(500).await);
}
```

```console
$ cargo run -q
fresh cached
```

</details>

## 3. Queue consumer

**Task:** a consumer reads from a bounded channel and returns the sum once it closes.

**Expected result:** `5050`.

<details><summary>Hint</summary>

`while let Some(x) = rx.recv().await`.

</details>

<details><summary>Solution</summary>

`src/main.rs`:

```rust
use tokio::sync::mpsc;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel::<u64>(4);
    let consumer = tokio::spawn(async move {
        let mut sum = 0;
        while let Some(n) = rx.recv().await {
            sum += n;
        }
        sum
    });
    for n in 1..=100 {
        tx.send(n).await.unwrap();
    }
    drop(tx);
    println!("{}", consumer.await.unwrap());
}
```

```console
$ cargo run -q
5050
```

</details>
