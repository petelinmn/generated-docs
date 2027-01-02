---
title: "04 · select! and cancellation"
lang: en
track: rust-async
kind: module
doc: overview
slug: 04-select-and-cancellation
part: 1
levels: [1, 2, 3, 4]
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! and cancellation

🌐 [Русский](overview.ru.md) · **English**

> `select!` waits for several futures and takes the first ready one. The rest are dropped, which is what cancellation is in Rust.

## In short

The module covers choosing the first event, a handler loop, the fate of branches not chosen and losing data on cancellation.

## Key ideas

- The branches of `select!` run in one task.
- A future not chosen is dropped at its current `await`.
- `Drop` frees resources on cancellation too.
- An operation is cancellation safe if it can be dropped without losing data.
- To continue the same future it is pinned and passed by reference.

## Minimal example

```rust
use std::time::Duration;
use tokio::time::sleep;

struct Table(&'static str);

impl Drop for Table {
    fn drop(&mut self) {
        println!("{} is free again", self.0);
    }
}

async fn serve() {
    let _table = Table("table 7");
    println!("tea is being made");
    sleep(Duration::from_secs(5)).await;
    println!("tea is served");
}

#[tokio::main]
async fn main() {
    tokio::select! {
        _ = serve() => println!("guest is happy"),
        _ = sleep(Duration::from_millis(30)) => println!("guest left"),
    }
    println!("next guest");
}
```

```text
tea is being made
table 7 is free again
guest left
next guest
```

## When to use it and when not

| Task | Tool |
|---|---|
| the first of several events | `select!` |
| all results | `join!` |
| independent work | `tokio::spawn` |
| only a time limit | `timeout` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | waiting for the first event, dropped futures, a loop with `select!` |
| [2. Advanced](advanced.en.md) | cancellation safety, `biased`, branch conditions |
| [3. Expert](expert.en.md) | a table of safe operations, cancellation and `Drop`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 04-select-and-cancellation level 5` |
| 6. Tests | not created yet — `/learn rust-async 04-select-and-cancellation level 6` |

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Goroutines and channels (Go)](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)
- [08 · Async and Embassy (Rust embedded)](../../../rust-embedded/modules/08-embassy/overview.en.md)
