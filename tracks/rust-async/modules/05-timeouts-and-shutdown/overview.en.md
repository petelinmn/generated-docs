---
title: "05 · Timeouts and shutdown"
lang: en
track: rust-async
kind: module
doc: overview
slug: 05-timeouts-and-shutdown
part: 2
levels: [1, 2, 3, 4]
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Timeouts and shutdown

🌐 [Русский](overview.ru.md) · **English**

> `timeout` limits one wait, and a `CancellationToken` asks the whole program to stop. A graceful shutdown is a signal plus waiting for the tasks.

## In short

The module covers a time limit for an operation, an overall deadline for a chain of steps and finishing a service without losing work.

## Key ideas

- `timeout` drops the future when the time is up.
- A deadline is handier than separate timeouts for several steps.
- A token is a request: the task decides where to stop.
- `TaskTracker` waits until all tasks finish.
- Shutdown needs a limit too.

## Minimal example

```rust
use std::time::Duration;
use tokio::time::{sleep, timeout};

async fn payment(delay: u64) -> Result<u32, &'static str> {
    sleep(Duration::from_millis(delay)).await;
    if delay == 20 { Err("card declined") } else { Ok(450) }
}

#[tokio::main]
async fn main() {
    for delay in [10, 20, 500] {
        match timeout(Duration::from_millis(100), payment(delay)).await {
            Ok(Ok(amount)) => println!("paid {amount}"),
            Ok(Err(reason)) => println!("refused: {reason}"),
            Err(_) => println!("no answer in 100 ms"),
        }
    }
}
```

```text
paid 450
refused: card declined
no answer in 100 ms
```

## When to use it and when not

| Task | Tool |
|---|---|
| one network operation | `timeout` |
| several steps with a common deadline | `timeout_at` |
| stopping a service | `CancellationToken` and `TaskTracker` |
| immediate interruption | `abort` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `timeout`, `CancellationToken`, waiting for tasks |
| [2. Advanced](advanced.en.md) | an overall deadline, child tokens, a limit on shutdown |
| [3. Expert](expert.en.md) | OS signals, the order of shutdown, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 05-timeouts-and-shutdown level 5` |
| 6. Tests | not created yet — `/learn rust-async 05-timeouts-and-shutdown level 6` |

## Related materials

- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [context and synchronization (Go)](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)
