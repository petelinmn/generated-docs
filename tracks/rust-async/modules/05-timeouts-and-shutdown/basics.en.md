---
title: "05 · Timeouts and shutdown: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Timeouts and shutdown: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-select-and-cancellation/basics.en.md) · **Time:** ~1 h

## What this module is about

The bank that processes "Tea Stall" payments sometimes does not answer, and the service is restarted from time to time. In both cases waiting has to stop in time. [Cancellation](../04-select-and-cancellation/basics.en.md) is already known; here it is applied to a whole program. By the end of the module the reader can:

- limit the time of an operation;
- ask tasks to stop;
- wait for them to finish.

## Model: closing the shop

In the evening the owner announces "we are closing": no new guests are let in, and orders already started are finished. Then the owner walks around the room and locks the door. A **graceful shutdown** is the same: a signal, finishing what was started, waiting, exit. Switching off the lights at once is also a shutdown, but the guests are left without tea.

```mermaid
sequenceDiagram
  participant M as main
  participant K as kitchen
  participant D as delivery
  M->>K: cancel()
  M->>D: cancel()
  K-->>M: saved, finished
  D-->>M: saved, finished
  M->>M: exit
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) and the `tokio-util` crate: `cargo add tokio-util --features rt`.

## A time limit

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

Walkthrough:

- `timeout` adds an outer `Result`: `Err` means "not in time", and `Ok` holds the result of the operation itself.
- So three outcomes are told apart: a payment, a refusal by the bank, silence of the bank.
- When the time is up, the `payment` future is dropped. But if the request had already reached the bank, the money may have been taken: cancellation works only on our side. Such an operation may be repeated only with an idempotency key.

## Stopping tasks

```rust
use std::time::Duration;
use tokio::time::sleep;
use tokio_util::sync::CancellationToken;
use tokio_util::task::TaskTracker;

async fn worker(name: &'static str, step: u64, stop: CancellationToken) {
    let mut done = 0;
    loop {
        tokio::select! {
            _ = stop.cancelled() => break,
            _ = sleep(Duration::from_millis(step)) => done += 1,
        }
    }
    sleep(Duration::from_millis(step / 10)).await; // save the results
    println!("{name}: finished after {done} orders");
}

#[tokio::main]
async fn main() {
    let stop = CancellationToken::new();
    let tracker = TaskTracker::new();
    tracker.spawn(worker("kitchen", 100, stop.clone()));
    tracker.spawn(worker("delivery", 200, stop.clone()));
    tracker.close(); // no more tasks

    sleep(Duration::from_millis(450)).await; // in a service: the stop signal
    println!("stopping");
    stop.cancel();
    tracker.wait().await;
    println!("bye");
}
```

```text
stopping
kitchen: finished after 4 orders
delivery: finished after 2 orders
bye
```

Walkthrough:

- A **cancellation token** (`CancellationToken`) is a shared flag. Copies of the token see the same flag.
- `stop.cancelled()` is a future that is ready after `cancel` is called. It stands as a branch in `select!`.
- After leaving the loop the task writes down its results: the signal does not interrupt it. That is what it is for instead of `abort`.
- A **`TaskTracker`** counts live tasks. `wait` returns when the tracker is closed and all tasks are finished.

Without `tracker.wait()` the `main` function would end right after `cancel`, and with it the runtime and all tasks.

## When to use

| Criterion | `CancellationToken` | `abort` | dropping a channel |
|---|---|---|---|
| the task can clean up | yes | no | yes |
| the task has to cooperate | yes | no | yes |
| many tasks at once | yes | one by one or `JoinSet` | only readers of the channel |

The closest relative is [`CancellationToken` in C#](../../../csharp/modules/10-async-await/overview.en.md), and in Go it is [`context`](../../../golang/modules/10-synchronization-and-context/overview.en.md).

## Try it yourself

<details>
<summary>Delete `tracker.close()`. What happens?</summary>


`wait` never returns: an open tracker expects new tasks to be added.


</details>

<details>
<summary>Replace `stop.cancel()` with `drop(stop)`. Do the tasks stop?</summary>


No: dropping a token reports nothing. There is `drop_guard()` for that, which calls `cancel` when dropped.


</details>

## Beginner mistakes

- ❌ A network call without a time limit → ✅ a `timeout` around each.
- ❌ Assuming nothing happened on the server after a timeout → ✅ the outcome is unknown.
- ❌ `cancel()` without waiting → ✅ `cancel`, then `wait`.

## Summary

- `timeout` returns `Err` if the time is up.
- A token asks, the task finishes by itself.
- `TaskTracker` lets you wait for all.
- A shutdown consists of a signal and waiting.

**Next:** what to do when values arrive one after another: [module 06](../06-streams/overview.en.md).

## Related materials

- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [context and synchronization (Go)](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Tokio: graceful shutdown](https://tokio.rs/tokio/topics/shutdown)
- [timeout](https://docs.rs/tokio/1/tokio/time/fn.timeout.html)
- [CancellationToken](https://docs.rs/tokio-util/0.7/tokio_util/sync/struct.CancellationToken.html)
- [TaskTracker](https://docs.rs/tokio-util/0.7/tokio_util/task/task_tracker/struct.TaskTracker.html)
