---
title: "10 · Pin and self-references"
lang: en
track: rust-async
kind: module
doc: overview
slug: 10-pin-and-self-references
part: 3
levels: [1, 2, 3, 4]
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin and self-references

🌐 [Русский](overview.ru.md) · **English**

> A future may store a reference to its own field. A move would leave it dangling, so a future is pinned before polling: `Pin` promises that it will not shift any more.

## In short

The module explains where self-references come from, what `Pin` guarantees and how to write your own futures.

## Key ideas

- A move in Rust is a byte copy to a new address.
- An `async` block that took a reference to its own variable refers to itself.
- `Pin<P>` forbids getting a `&mut T` through which the value could be moved.
- `Unpin` marks types that a move does not harm; they are the majority.
- `pin!` pins on the stack, `Box::pin` on the heap.

## Minimal example

```rust
use std::future::Future;
use std::pin::pin;
use std::task::{Context, Poll, Waker};

async fn brew() -> &'static str {
    let cup = [1, 2, 3];
    let last = &cup[2]; // a reference into the future itself
    tokio::task::yield_now().await;
    if *last == 3 { "tea" } else { "broken cup" }
}

#[tokio::main]
async fn main() {
    let mut future = pin!(brew()); // on the stack
    let mut context = Context::from_waker(Waker::noop());
    let mut polls = 0;
    let drink = loop {
        polls += 1;
        if let Poll::Ready(drink) = future.as_mut().poll(&mut context) {
            break drink;
        }
    };
    println!("{drink} after {polls} polls");

    let boxed = Box::pin(brew()); // on the heap: can be stored and returned
    let mut queue = vec![boxed, Box::pin(brew())];
    println!("{} {}", queue.pop().unwrap().await, queue.pop().unwrap().await);
}
```

```text
tea after 2 polls
tea tea
```

## When to use it and when not

| Situation | What to do |
|---|---|
| an ordinary `.await` | nothing: the compiler pins by itself |
| a future in a `select!` loop | `tokio::pin!` |
| a future in a field or a collection | `Box::pin` |
| your own wrapper without allocation | `pin-project-lite` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | why a future must not be moved, `Pin`, `pin!`, `Box::pin` |
| [2. Advanced](advanced.en.md) | your own wrapper future, projections, `pin-project-lite` |
| [3. Expert](expert.en.md) | the exact contract, `PhantomPinned`, `Drop`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 10-pin-and-self-references level 5` |
| 6. Tests | not created yet — `/learn rust-async 10-pin-and-self-references level 6` |

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [unsafe and FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Lifetimes (Rust)](../../../rust/modules/09-lifetimes/overview.en.md)
