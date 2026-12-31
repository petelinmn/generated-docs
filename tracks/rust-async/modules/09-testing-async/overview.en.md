---
title: "09 · Testing asynchronous code"
lang: en
track: rust-async
kind: module
doc: overview
slug: 09-testing-async
part: 2
levels: [1, 2, 3, 4]
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# 09 · Testing asynchronous code

🌐 [Русский](overview.ru.md) · **English**

> `#[tokio::test]` starts a runtime for the test, and a paused clock turns minutes of waiting into an instant.

## In short

The module covers checking tasks, channels, timers, network code and dependencies without a real network and real time.

## Key ideas

- An asynchronous test needs a runtime: the attribute creates it.
- `start_paused = true` stops the Tokio clock; it jumps to the nearest timer.
- A panic in a task is visible only through its `JoinHandle`.
- Code generic over a trait is checked with a fake implementation.
- A `sleep` in a test "to let it finish" is a source of random failures.

## Minimal example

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

## When to use it and when not

| What is checked | Tool |
|---|---|
| logic with timers | paused time |
| a protocol | `tokio_test::io` or `duplex` |
| an external system | a fake implementation of a trait |
| races in your own primitives | `loom` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `#[tokio::test]`, checking tasks and channels, paused time |
| [2. Advanced](advanced.en.md) | fake dependencies, `tokio_test::io`, checking cancellation |
| [3. Expert](expert.en.md) | step-by-step polling, races, loom, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 09-testing-async level 5` |
| 6. Tests | not created yet — `/learn rust-async 09-testing-async level 6` |

## Related materials

- [Async in traits and closures](../08-async-traits-and-closures/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
