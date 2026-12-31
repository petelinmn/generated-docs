---
title: "Exercises: 10 · Pin and self-references"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Pin and self-references

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Yield once

**Task:** write a future that returns `Pending` once and then completes.

<details>
<summary>Hint</summary>


Before `Pending` it has to wake itself.


</details>

<details>
<summary>Solution</summary>


```rust
struct YieldOnce(bool);

impl Future for YieldOnce {
    type Output = ();
    fn poll(mut self: Pin<&mut Self>, context: &mut Context<'_>) -> Poll<()> {
        if self.0 {
            return Poll::Ready(());
        }
        self.0 = true;
        context.waker().wake_by_ref();
        Poll::Pending
    }
}
```

No projection is needed: `bool` is `Unpin`, and so is the whole struct.


</details>

## 2. The first of two

**Task:** write a function that waits for any of two futures with the same result without `select!`.

<details>
<summary>Solution</summary>


```rust
async fn first<T>(a: impl Future<Output = T>, b: impl Future<Output = T>) -> T {
    let mut a = pin!(a);
    let mut b = pin!(b);
    std::future::poll_fn(|context| {
        if let Poll::Ready(value) = a.as_mut().poll(context) {
            return Poll::Ready(value);
        }
        b.as_mut().poll(context)
    })
    .await
}
```

`poll_fn` turns a closure into a future.


</details>

## 3. A wrong signature

**Task:** the function `fn run(f: &mut impl Future)` cannot call `poll`. Suggest two corrected signatures.

<details>
<summary>Solution</summary>


`fn run(f: Pin<&mut impl Future>)`: the caller pins; `fn run(f: &mut (impl Future + Unpin))`: only movable futures are accepted, for example `Pin<Box<…>>`.


</details>
