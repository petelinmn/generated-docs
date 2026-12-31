---
title: "12 · Designing asynchronous programs"
lang: en
track: rust-async
kind: module
doc: overview
slug: 12-design-patterns
part: 3
levels: [1, 2, 3, 4]
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Designing asynchronous programs

🌐 [Русский](overview.ru.md) · **English**

> A reliable asynchronous program answers three questions: who owns the state, how much work is allowed at once and who awaits each task.

## In short

The module assembles the track's techniques into the structure of a program: actors, limits, supervision and a synchronous core.

## Key ideas

- An actor hides a channel behind a handle with ordinary methods.
- Every queue and group of tasks has a limit.
- An overloaded system should refuse at once rather than collect waiters.
- Domain rules stay synchronous.
- Every task has an owner who learns of its end.

## Minimal example

```rust
// The core: no async, no Tokio, tested with plain #[test].
fn total(prices: &[u32], discount_percent: u32) -> u32 {
    let sum: u32 = prices.iter().sum();
    sum - sum * discount_percent / 100
}

// The shell: waits for data, calls the core, sends the result.
async fn checkout(ids: &[u32]) -> u32 {
    let prices = load_prices(ids).await;
    total(&prices, 10)
}

async fn load_prices(ids: &[u32]) -> Vec<u32> {
    tokio::task::yield_now().await;
    ids.iter().map(|id| id * 100).collect()
}

fn main() {
    // A synchronous program can own a runtime and call the async part.
    let runtime = tokio::runtime::Builder::new_current_thread().enable_all().build().unwrap();
    println!("{}", runtime.block_on(checkout(&[1, 2, 3])));
}
```

```text
540
```

## When to use it and when not

| Situation | Technique |
|---|---|
| many change the state, with waiting inside | an actor |
| a short change without waiting | a `Mutex` |
| a limited resource | a `Semaphore` |
| equal requests at the same time | coalescing through `OnceCell` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | an actor with a handle, limits, the boundary of synchronous code |
| [2. Advanced](advanced.en.md) | supervising tasks, a pipeline, coalescing requests |
| [3. Expert](expert.en.md) | choosing a model, structured concurrency, code review, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 12-design-patterns level 5` |
| 6. Tests | not created yet — `/learn rust-async 12-design-patterns level 6` |

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Design and idioms (Rust)](../../../rust/modules/20-design-and-idioms/overview.en.md)
- [Rust: web services](../../../rust-web/overview.en.md)
