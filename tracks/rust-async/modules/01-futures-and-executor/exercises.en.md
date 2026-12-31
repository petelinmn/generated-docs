---
title: "Exercises: 01 · Futures and the executor"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# Exercises: 01 · Futures and the executor

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Yield once

**Task:** write a `YieldNow` future that returns `Pending` once.

<details>
<summary>Solution</summary>


```rust
struct YieldNow(bool);

impl Future for YieldNow {
    type Output = ();

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<()> {
        if self.0 {
            return Poll::Ready(());
        }
        self.0 = true;
        cx.waker().wake_by_ref();
        Poll::Pending
    }
}
```


</details>

## 2. Counting polls

**Task:** wrap any future and return the number of `poll` calls with the result.

<details>
<summary>Hint</summary>


For a wrapper over an `Unpin` future `Pin::new` is enough.


</details>

<details>
<summary>Solution</summary>


```rust
struct Counted<F>(F, u32);

impl<F: Future + Unpin> Future for Counted<F> {
    type Output = (F::Output, u32);

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<Self::Output> {
        self.1 += 1;
        match Pin::new(&mut self.0).poll(cx) {
            Poll::Ready(value) => Poll::Ready((value, self.1)),
            Poll::Pending => Poll::Pending,
        }
    }
}
```


</details>

## 3. Two futures

**Task:** write a future that is ready when both of two are ready.

<details>
<summary>Solution</summary>


Keep two `Option`s with results; in `poll` poll only the unfinished ones and return `Ready` when both are filled. Do not poll a finished future again.


</details>
