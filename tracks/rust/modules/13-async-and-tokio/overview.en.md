---
title: "13 · Async and Tokio"
lang: en
track: rust
kind: module
doc: overview
slug: 13-async-and-tokio
part: 2
levels: [1, 2, 3, 4]
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-07
---

# 13 · Async and Tokio

🌐 [Русский](overview.ru.md) · **English**

> An `async fn` returns a future value that does nothing until it is polled. A runtime does the polling, and in Rust it is not part of the language: most often it is Tokio.

## In short

Tasks, `join!`, `select!`, cancellation, blocking code and manual polling were checked by running Rust 1.100.1 and tokio 1.54.1.

## Key ideas

- A future is lazy: without `.await` or `spawn` nothing starts.
- `join!` runs concurrently inside one task, `spawn` creates a separate one.
- Cancellation means dropping a future at an `.await` point.
- A blocking call in async code stalls the other tasks of that thread.
- Values alive across `.await` become part of the future.

## Minimal example

```toml
[dependencies]
tokio = { version = "1", features = ["full"] }
```

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep};

async fn step(name: &str, ms: u64) -> &str {
    println!("{name} starts");
    sleep(Duration::from_millis(ms)).await;
    println!("{name} ends");
    name
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    let start = Instant::now();
    step("a", 100).await;
    step("b", 100).await;
    println!(
        "one after another: {}",
        start.elapsed() >= Duration::from_millis(200)
    );

    let start = Instant::now();
    let pair = tokio::join!(step("slow", 100), step("fast", 50));
    println!("{pair:?}");
    println!("together: {}", start.elapsed() < Duration::from_millis(150));
}
```

```console
$ cargo run -q
a starts
a ends
b starts
b ends
one after another: true
slow starts
fast starts
fast ends
slow ends
("slow", "fast")
together: true
```

## When to use and when not

| Task | Means |
|---|---|
| Lots of concurrent waiting (network) | async |
| Computing on all cores | threads, `rayon` |
| An occasional blocking call from async | `spawn_blocking` |
| A simple tool with no concurrent I/O | plain synchronous code |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | async/.await, tasks, join |
| [2. Advanced theory](advanced.en.md) | cancellation, select, blocking code, how Future works |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 13-async-and-tokio level 5` |
| 6. Tests | not created yet — `/learn rust 13-async-and-tokio level 6` |

## Related materials

- [12 · Concurrency](../../modules/12-concurrency/overview.en.md)
- [10 · Closures and iterators](../../modules/10-closures-and-iterators/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [Python asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Go synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Rust web services](../15-web-services/overview.en.md)
- C# counterpart: [.NET async catalog](../../../csharp/modules/10a-async-catalog/overview.en.md)
- [01 · Futures and the executor (Rust async)](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
