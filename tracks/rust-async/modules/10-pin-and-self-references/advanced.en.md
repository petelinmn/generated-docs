---
title: "10 · Pin and self-references: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin and self-references: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A wrapper over a future

Your own future usually holds another one and adds something: a counter, a measurement, a limit. `poll` gets a `Pin<&mut Self>`, while the nested one needs a `Pin<&mut F>`. Going from a pinned struct to its field is called a **projection**. `pin-project-lite` creates it without `unsafe`:

```rust
use pin_project_lite::pin_project;
use std::future::Future;
use std::pin::Pin;
use std::task::{Context, Poll};
use std::time::{Duration, Instant};

pin_project! {
    struct Timed<F> {
        #[pin]
        inner: F,          // may refer to itself: stays pinned
        polls: u32,        // plain data
        started: Option<Instant>,
    }
}

impl<F: Future> Future for Timed<F> {
    type Output = (F::Output, u32, Duration);

    fn poll(self: Pin<&mut Self>, context: &mut Context<'_>) -> Poll<Self::Output> {
        let this = self.project();
        let started = *this.started.get_or_insert_with(Instant::now);
        *this.polls += 1; // &mut u32
        match this.inner.poll(context) {
            // Pin<&mut F>
            Poll::Ready(value) => Poll::Ready((value, *this.polls, started.elapsed())),
            Poll::Pending => Poll::Pending,
        }
    }
}

fn timed<F: Future>(inner: F) -> Timed<F> {
    Timed { inner, polls: 0, started: None }
}

#[tokio::main]
async fn main() {
    let (drink, polls, spent) = timed(async {
        tokio::time::sleep(Duration::from_millis(30)).await;
        "tea"
    })
    .await;
    println!("{drink}: {polls} polls, at least 30 ms: {}", spent >= Duration::from_millis(30));
}
```

```text
tea: 2 polls, at least 30 ms: true
```

Walkthrough:

- A field with `#[pin]` becomes `Pin<&mut F>` in the projection, the others ordinary `&mut`.
- `polls` equals two: the first poll set the timer, the second happened after the wake-up.
- When returning `Pending` we wake nothing ourselves: the nested future took care of it, having got the same `context`.

## A simpler wrapper

If an allocation does not matter, the field is made a `Pin<Box<…>>`:

```rust
use std::future::Future;
use std::pin::Pin;
use std::task::{Context, Poll};

struct Named<T> {
    name: &'static str,
    inner: Pin<Box<dyn Future<Output = T> + Send>>, // Unpin, so Named is Unpin
}

impl<T> Future for Named<T> {
    type Output = T;

    fn poll(mut self: Pin<&mut Self>, context: &mut Context<'_>) -> Poll<T> {
        let result = self.inner.as_mut().poll(context);
        if result.is_ready() {
            println!("{} finished", self.name);
        }
        result
    }
}

#[tokio::main]
async fn main() {
    let task = Named { name: "brewing", inner: Box::pin(async { 7 }) };
    println!("{}", task.await);
}
```

```text
brewing finished
7
```

Then the whole struct is `Unpin`, and fields are accessed as usual. A future is stored the same way in a long-lived struct next to other data.

| | `pin-project-lite` | `Pin<Box<dyn Future>>` |
|---|---|---|
| allocation | none | one |
| the type in signatures | generic | one |
| where it fits | libraries, middleware | application code |

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [unsafe and FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Lifetimes (Rust)](../../../rust/modules/09-lifetimes/overview.en.md)

## Sources

- [pin-project-lite](https://docs.rs/pin-project-lite/0.2/pin_project_lite/)
- [std::pin: projections](https://doc.rust-lang.org/std/pin/index.html#projections-and-structural-pinning)
