---
title: "11 · Diagnostics and performance"
lang: en
track: rust-async
kind: module
doc: overview
slug: 11-diagnostics
part: 3
levels: [1, 2, 3, 4]
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Diagnostics and performance

🌐 [Русский](overview.ru.md) · **English**

> An asynchronous program most often breaks in two ways: one task has occupied a thread, or everyone is waiting for something. A log with context, metrics and a watchdog timer show which.

## In short

The module covers finding blocks and hangs, `tracing` with spans, Tokio metrics and tokio-console.

## Key ideas

- A call stack does not show what a task waits for: it lies in memory, not on the stack.
- A span links log records to an order even when tasks interleave.
- Long code without an `await` stops its neighbours.
- Two tasks taking locks in different orders freeze forever.
- Measuring comes before tuning.

## Minimal example

```rust
use tracing::{Instrument, info, info_span, instrument};

#[instrument(skip(card))]
async fn charge(amount: u32, card: &str) -> bool {
    tokio::task::yield_now().await;
    info!(digits = card.len(), "asking the bank");
    amount < 1000
}

#[tokio::main]
async fn main() {
    tracing_subscriber::fmt().without_time().with_ansi(false).with_target(false).init();

    let mut tasks = Vec::new();
    for (order, amount) in [(1, 450), (2, 5000)] {
        let work = async move {
            let paid = charge(amount, "4111111111111111").await;
            info!(paid, "order processed");
        };
        tasks.push(tokio::spawn(work.instrument(info_span!("order", id = order))));
    }
    for task in tasks {
        task.await.unwrap();
    }
}
```

```text
 INFO order{id=1}:charge{amount=450}: asking the bank digits=16
 INFO order{id=1}: order processed paid=true
 INFO order{id=2}:charge{amount=5000}: asking the bank digits=16
 INFO order{id=2}: order processed paid=false
```

## When to use it and when not

| Symptom | Tool |
|---|---|
| all answers suddenly slow | a watchdog timer, a search for blocking code |
| one request hangs | spans, timeouts |
| memory grows | the number of live tasks, queue lengths |
| high processor load | a profiler |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | symptoms, a log with context, finding a block |
| [2. Advanced](advanced.en.md) | runtime metrics, a deadlock, tokio-console |
| [3. Expert](expert.en.md) | the poll budget, tuning the runtime, profiling, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 11-diagnostics level 5` |
| 6. Tests | not created yet — `/learn rust-async 11-diagnostics level 6` |

## Related materials

- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Observability](../../../observability/overview.en.md)
