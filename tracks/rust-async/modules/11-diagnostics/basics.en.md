---
title: "11 · Diagnostics and performance: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Diagnostics and performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-runtime-and-tasks/basics.en.md), [module 05](../05-timeouts-and-shutdown/basics.en.md) · **Time:** ~1 h

## What this module is about

Once a day the "Tea Stall" service answers in ten seconds although the processor is idle. A debugger shows threads waiting for a system event: they do not tell which order is stuck and why. By the end of the module the reader can:

- keep a log in which records of one order are linked;
- tell a blocked runtime from waiting;
- find the culprit.

## Model: a kitchen with one cook

A cook handles ten dishes and, while one is boiling, works on another. The complaint "slow" has two causes. Either the cook spends half an hour chopping onions and does not look at the rest: **blocking**. Or a dish waits for groceries nobody is bringing: a **hang**. In the former case all dishes stand still, in the latter one.

```mermaid
flowchart TD
  S[slow] --> A{everything is slow?}
  A -->|yes| B{is the CPU busy?}
  B -->|one core at 100%| C[computation without await]
  B -->|idle| D[blocking call: file, std mutex, sync HTTP]
  A -->|one request| E{is there a timeout?}
  E -->|no| F[an endless wait: lock, channel, network]
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) and `cargo add tracing tracing-subscriber`.

## A log with context

`println!` from a hundred simultaneous tasks is a mess. The `tracing` crate adds a **span**: a stretch of work with a name and fields inside which records are made.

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

Walkthrough:

- Every record starts with `order{id=…}`: everything about order 2 can be selected by a search.
- `#[instrument]` opens a span for the duration of the function and records the arguments. `skip(card)` removes the card number: without it the number would get into the log.
- `.instrument(span)` attaches a span to a future. It opens on every poll and closes when the task yields the thread. So interleaving does not mix the records.
- The order of lines changes from run to run, the link to the order does not.

## Who occupied the thread

A watchdog task wakes up every 20 ms. If it woke later, the thread was occupied:

```rust
use std::time::Duration;
use tokio::time::{Instant, MissedTickBehavior, interval};

async fn watchdog() {
    let period = Duration::from_millis(20);
    let mut tick = interval(period);
    tick.set_missed_tick_behavior(MissedTickBehavior::Delay);
    tick.tick().await;
    let mut last = Instant::now();
    loop {
        tick.tick().await;
        let late = last.elapsed().saturating_sub(period);
        if late > Duration::from_millis(100) {
            println!("the runtime was blocked for more than 100 ms");
        }
        last = Instant::now();
    }
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    tokio::spawn(watchdog());
    tokio::time::sleep(Duration::from_millis(70)).await;

    std::thread::sleep(Duration::from_millis(300)); // the culprit
    tokio::time::sleep(Duration::from_millis(70)).await;

    let work = || std::thread::sleep(Duration::from_millis(300));
    tokio::task::spawn_blocking(work).await.unwrap(); // the cure
    println!("done");
}
```

```text
the runtime was blocked for more than 100 ms
done
```

Walkthrough:

- `std::thread::sleep` stopped the thread, and the watchdog reported the delay. In its place there may be reading a file, compression, a synchronous HTTP client.
- The same work in [`spawn_blocking`](../02-runtime-and-tasks/advanced.en.md) did not disturb the watchdog.
- The runtime here is single-threaded. On eight threads one block is unnoticeable, while eight at once stop everything: hence "once a day".

## When to use

| Tool | What is visible | Price |
|---|---|---|
| `tracing` | the story of a request | small, always on |
| a watchdog timer | the fact of blocking | negligible |
| `tokio-console` | every task and its polls | noticeable, while debugging |
| a profiler | where the processor time goes | on demand |

For collecting traces from several services see [observability](../../../observability/overview.en.md).

## Try it yourself

<details>
<summary>Replace `.instrument(…)` with `let _guard = span.enter();` inside the `async` block. What breaks?</summary>


The span stays open while the task waits, and records of another task on the same thread get into a foreign order. Besides, such a future is not `Send`, and `spawn` does not accept it.


</details>

<details>
<summary>Change the runtime of the watchdog example to a multithreaded one. Does the message appear?</summary>


Most likely not: `main` blocks its own thread, and the watchdog wakes on another.


</details>

## Beginner mistakes

- ❌ `span.enter()` across an `await` → ✅ `#[instrument]` or `.instrument`.
- ❌ `#[instrument]` on a function with a password → ✅ `skip` or `skip_all`.
- ❌ "Let's add threads" → ✅ find the block first.

## Summary

- Everything is slow: look for blocking; one thing is slow: for waiting.
- A span links the records of one request.
- A late timer gives away an occupied thread.
- A timeout turns a hang into an error with a place.

**Next:** how to build a program so that there are fewer such problems: [module 12](../12-design-patterns/overview.en.md).

## Related materials

- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Tokio: tracing](https://tokio.rs/tokio/topics/tracing)
- [tracing: instrument](https://docs.rs/tracing/0.1/tracing/attr.instrument.html)
