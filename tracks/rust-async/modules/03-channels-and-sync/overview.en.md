---
title: "03 · Channels and synchronization"
lang: en
track: rust-async
kind: module
doc: overview
slug: 03-channels-and-sync
part: 1
levels: [1, 2, 3, 4]
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 03 · Channels and synchronization

🌐 [Русский](overview.ru.md) · **English**

> Tasks exchange data through channels or shared state behind a lock. A bounded channel also slows down senders that are too fast.

## In short

The module covers the four kinds of Tokio channels, a task owning state and the choice of a mutex.

## Key ideas

- `mpsc` is a queue from many senders to one receiver.
- A bounded capacity gives backpressure.
- `oneshot` carries one answer.
- `broadcast` delivers to every subscriber, `watch` keeps the latest value.
- A channel closes when one of its sides is dropped.

## Minimal example

```rust
use tokio::sync::mpsc;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel::<String>(2);

    for shop in ["web", "app"] {
        let tx = tx.clone();
        tokio::spawn(async move {
            for number in 1..=2 {
                tx.send(format!("{shop}-{number}")).await.unwrap();
            }
        });
    }
    drop(tx); // otherwise recv never returns None

    let mut orders = Vec::new();
    while let Some(order) = rx.recv().await {
        orders.push(order);
    }
    orders.sort();
    println!("{orders:?}");
}
```

```text
["app-1", "app-2", "web-1", "web-2"]
```

## When to use it and when not

| Task | Tool |
|---|---|
| a work queue | `mpsc` |
| the answer to a request | `oneshot` |
| an event for all subscribers | `broadcast` |
| the current state or setting | `watch` |
| a counter, a shared cache | `Mutex` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `mpsc`, `oneshot`, backpressure, the owner task |
| [2. Advanced](advanced.en.md) | `broadcast`, `watch`, choosing a mutex |
| [3. Expert](expert.en.md) | channel properties, deadlocks, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 03-channels-and-sync level 5` |
| 6. Tests | not created yet — `/learn rust-async 03-channels-and-sync level 6` |

## Related materials

- [Runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Concurrency (Rust)](../../../rust/modules/12-concurrency/overview.en.md)
- [Goroutines and channels (Go)](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
