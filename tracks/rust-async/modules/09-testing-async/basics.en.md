---
title: "09 · Testing asynchronous code: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# 09 · Testing asynchronous code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 08](../08-async-traits-and-closures/basics.en.md), [tests in Rust](../../../rust/modules/07-testing/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" kitchen is a task reading orders from a channel, and a price request is repeated with a pause of up to a minute. An ordinary `#[test]` cannot wait, and nobody will wait a minute on every run. By the end of the module the reader can:

- write asynchronous tests;
- check tasks and channels;
- control time.

## Model: a laboratory with its own clock

An hour-long experiment can be made quickly if the laboratory has its own clock and may move it. Tokio counts time by its own clock. In a test it is **paused**, and as soon as all tasks can only wait, the hands jump to the nearest alarm.

```mermaid
flowchart LR
  T[test: await] --> I{all tasks wait?}
  I -->|no| R[run the ready task] --> I
  I -->|yes| J[move the clock to the nearest timer] --> R
```

## Setup

`cargo add --dev tokio --features full,test-util`. The `test-util` feature opens time control; `full` does not include it. The examples run with `cargo test`.

## Checking a task

```rust
use std::time::Duration;
use tokio::sync::mpsc;

async fn kitchen(mut orders: mpsc::Receiver<u32>, done: mpsc::Sender<String>) {
    while let Some(id) = orders.recv().await {
        tokio::time::sleep(Duration::from_millis(10)).await;
        if done.send(format!("order {id} is ready")).await.is_err() {
            break;
        }
    }
}

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;

    #[tokio::test]
    async fn cooks_in_order_and_stops() {
        let (orders_tx, orders_rx) = mpsc::channel(4);
        let (done_tx, mut done_rx) = mpsc::channel(4);
        let task = tokio::spawn(kitchen(orders_rx, done_tx));

        orders_tx.send(1).await.unwrap();
        orders_tx.send(2).await.unwrap();
        assert_eq!(done_rx.recv().await.as_deref(), Some("order 1 is ready"));
        assert_eq!(done_rx.recv().await.as_deref(), Some("order 2 is ready"));

        drop(orders_tx);
        assert_eq!(done_rx.recv().await, None);
        task.await.unwrap(); // a panic inside the task fails the test here
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.03s
```

Walkthrough:

- `#[tokio::test]` creates a separate single-threaded runtime. Tests do not disturb each other.
- The test talks to the task as the rest of the code does: through channels. Waiting on `recv` replaces "sleep and check".
- Closing the channel checks the stop as well.
- `task.await.unwrap()` is required: a [panic in a task](../02-runtime-and-tasks/basics.en.md) does not fail the test by itself.

## Time under control

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep, timeout};

async fn with_retry(mut ask: impl AsyncFnMut() -> Option<u32>) -> Option<u32> {
    for pause in [1, 10, 60] {
        if let Some(price) = ask().await {
            return Some(price);
        }
        sleep(Duration::from_secs(pause)).await;
    }
    None
}

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;

    #[tokio::test(start_paused = true)]
    async fn gives_up_after_three_attempts() {
        let real = std::time::Instant::now();
        let start = Instant::now();
        let mut calls = 0;

        let price = with_retry(async || {
            calls += 1;
            None
        })
        .await;

        assert_eq!(price, None);
        assert_eq!(calls, 3);
        assert_eq!(start.elapsed(), Duration::from_secs(71)); // virtual time
        assert!(real.elapsed() < Duration::from_secs(1)); // real time
    }

    #[tokio::test(start_paused = true)]
    async fn a_silent_supplier_times_out() {
        let answer = timeout(Duration::from_secs(30), std::future::pending::<u32>()).await;
        assert!(answer.is_err());
    }
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Walkthrough:

- Three attempts with pauses of 1, 10 and 60 seconds took 71 seconds of the Tokio clock and less than a real second.
- So a duration can be compared **exactly**, without "about".
- `std::time::Instant` does not notice the paused clock. Code that measures time must take `tokio::time::Instant`.
- `pending()` is a future that never ends: a perfect silent supplier.

## When to use

| Way | Speed | Reliability | What it checks |
|---|---|---|---|
| paused time | instant | full | Tokio timers |
| a real `sleep` in a test | slow | fails on a loaded machine | almost nothing |
| a real server in a container | seconds | good | compatibility with the system |

In C# the same role is played by `FakeTimeProvider`, in Go by the `testing/synctest` package.

## Try it yourself

<details>
<summary>Remove `start_paused = true`. How long does the first test take?</summary>


71 seconds, and the exact comparison fails: the real clock adds milliseconds.


</details>

<details>
<summary>Add `panic!()` at the start of `kitchen` and remove the last line of the test. Does it fail?</summary>


Yes, but because `recv` returned `None`. The check does not mention a panic.


</details>

## Beginner mistakes

- ❌ `sleep(100ms)` for a task to finish → ✅ wait for its message or `JoinHandle`.
- ❌ A forgotten `await` on the function under test → ✅ read the `unused_must_use` warning.
- ❌ A constant port number → ✅ port `0`.

## Summary

- The attribute gives the test a runtime.
- A test synchronizes with a task through a channel, not a pause.
- A paused clock makes timers instant and exact.
- A task is always awaited.

**Next:** why a future must not be moved and what `Pin` is: [module 10](../10-pin-and-self-references/overview.en.md).

## Related materials

- [Async in traits and closures](../08-async-traits-and-closures/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)

## Sources

- [Tokio: unit testing](https://tokio.rs/tokio/topics/testing)
- [tokio::time::pause](https://docs.rs/tokio/1/tokio/time/fn.pause.html)
