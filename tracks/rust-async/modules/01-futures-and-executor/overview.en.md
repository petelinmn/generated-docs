---
title: "01 · Futures and the executor"
lang: en
track: rust-async
kind: module
doc: overview
slug: 01-futures-and-executor
part: 1
levels: [1, 2, 3, 4]
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# 01 · Futures and the executor

🌐 [Русский](overview.ru.md) · **English**

> A future in Rust is a value with a `poll` method. It does nothing by itself: an executor drives it, and a `Waker` reports readiness.

## In short

The module builds a small executor on the standard library and explains what an `async fn` compiles into.

## Key ideas

- Calling an `async fn` only creates a value.
- `poll` returns `Ready` or `Pending` and does not block the thread.
- Having returned `Pending`, a future must make sure `wake` gets called.
- An `async fn` is a state machine keeping variables across `await`.
- The executor and timers are not part of the language.

## Minimal example

```rust
use std::future::Future;
use std::pin::pin;
use std::task::{Context, Poll, Waker};

async fn brew(tea: &str) -> String {
    println!("brewing {tea}");
    format!("cup of {tea}")
}

fn main() {
    let future = brew("sencha");
    println!("future created");

    let mut future = pin!(future);
    let mut cx = Context::from_waker(Waker::noop());
    match future.as_mut().poll(&mut cx) {
        Poll::Ready(cup) => println!("ready: {cup}"),
        Poll::Pending => println!("pending"),
    }
}
```

```text
future created
brewing sencha
ready: cup of sencha
```

## When to use it and when not

| Task | Tool |
|---|---|
| many operations waiting for I/O | async |
| heavy computation | threads or `rayon` |
| a simple utility with one request | synchronous code |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | laziness, `poll`, `Waker`, your own `block_on` |
| [2. Advanced](advanced.en.md) | states of an `async fn`, the size of a future, `join` |
| [3. Expert](expert.en.md) | the `poll` contract, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 01-futures-and-executor level 5` |
| 6. Tests | not created yet — `/learn rust-async 01-futures-and-executor level 6` |

## Related materials

- [Runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Async and Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)
- [08 · OS interfaces (Rust systems)](../../../rust-systems/modules/08-os-interfaces/overview.en.md)
- [08 · Async and Embassy (Rust embedded)](../../../rust-embedded/modules/08-embassy/overview.en.md)
