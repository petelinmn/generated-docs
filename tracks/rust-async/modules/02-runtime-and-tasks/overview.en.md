---
title: "02 · Runtime and tasks"
lang: en
track: rust-async
kind: module
doc: overview
slug: 02-runtime-and-tasks
part: 1
levels: [1, 2, 3, 4]
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 02 · Runtime and tasks

🌐 [Русский](overview.ru.md) · **English**

> The Tokio runtime is an executor, timers and I/O. A task is a future handed to it to run on its own.

## In short

The module covers how `join!` differs from `spawn`, how to collect results and what to do with blocking code.

## Key ideas

- Awaiting one after another runs the work sequentially.
- `join!` drives futures concurrently inside one task.
- `spawn` creates an independent task.
- Blocking code stops a runtime thread.
- Dropping a `JoinHandle` does not cancel the task, dropping a `JoinSet` does.

## Minimal example

```rust
use std::time::{Duration, Instant};
use tokio::time::sleep;

async fn check(tea: &'static str) -> &'static str {
    sleep(Duration::from_millis(100)).await;
    tea
}

#[tokio::main]
async fn main() {
    let start = Instant::now();
    let a = check("sencha").await;
    let b = check("assam").await;
    println!("one by one: {a} {b}, at least 200 ms: {}", start.elapsed().as_millis() >= 200);

    let start = Instant::now();
    let (a, b) = tokio::join!(check("sencha"), check("assam"));
    println!("join!: {a} {b}, under 190 ms: {}", start.elapsed().as_millis() < 190);
}
```

```text
one by one: sencha assam, at least 200 ms: true
join!: sencha assam, under 190 ms: true
```

## When to use it and when not

| Task | Tool |
|---|---|
| several waits with results needed here | `join!` |
| independent work | `spawn` |
| a variable number of tasks | `JoinSet` |
| a blocking call | `spawn_blocking` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `spawn`, `JoinHandle`, `JoinSet`, blocking code |
| [2. Advanced](advanced.en.md) | runtime flavors, `Send + 'static`, bounding concurrency |
| [3. Expert](expert.en.md) | task budget, `LocalSet`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 02-runtime-and-tasks level 5` |
| 6. Tests | not created yet — `/learn rust-async 02-runtime-and-tasks level 6` |

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Concurrency (Rust)](../../../rust/modules/12-concurrency/overview.en.md)
