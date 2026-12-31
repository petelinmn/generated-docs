---
title: "04 · select! and cancellation: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! and cancellation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-channels-and-sync/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" order handler waits for three things at once: a new order, report time and a closing signal. [Channels](../03-channels-and-sync/basics.en.md) deliver events, but `recv().await` waits for only one. By the end of the module the reader can:

- wait for the first of several events;
- write a handler loop that can stop;
- explain what happens to a branch not chosen.

## Model: a waiter and several bells

A waiter listens for bells from all tables and goes to the first one. **`select!`** polls several futures and runs the body of the branch whose future is ready first. It drops the others, destroying the future values. This is **cancellation**. There is no separate "cancel" command: a future nobody polls [does not run](../01-futures-and-executor/basics.en.md).

```mermaid
flowchart TD
  S[select!] --> O[orders.recv]
  S --> R[report.tick]
  S --> C[stop]
  O -->|ready first| B[run its body]
  R -.->|dropped| X[cancelled]
  C -.->|dropped| X
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) with `tokio` and `features = full`.

## The first answer

Two suppliers are asked for a price, and one answer is enough:

```rust
use std::time::Duration;
use tokio::time::sleep;

async fn supplier(name: &str, delay: u64) -> String {
    sleep(Duration::from_millis(delay)).await;
    println!("{name}: answer is ready");
    format!("{name}: 450")
}

#[tokio::main]
async fn main() {
    let price = tokio::select! {
        price = supplier("fast", 20) => price,
        price = supplier("slow", 60) => price,
    };
    println!("chosen {price}");

    sleep(Duration::from_millis(100)).await;
    println!("done");
}
```

```text
fast: answer is ready
chosen fast: 450
done
```

There is no `slow: answer is ready` line although the program waited another 100 ms. The slow request did not finish in the background, it vanished with its future. This is how `select!` differs from `tokio::spawn`: a spawned task would have gone on.

## What happens on cancellation

```rust
use std::time::Duration;
use tokio::time::sleep;

struct Table(&'static str);

impl Drop for Table {
    fn drop(&mut self) {
        println!("{} is free again", self.0);
    }
}

async fn serve() {
    let _table = Table("table 7");
    println!("tea is being made");
    sleep(Duration::from_secs(5)).await;
    println!("tea is served");
}

#[tokio::main]
async fn main() {
    tokio::select! {
        _ = serve() => println!("guest is happy"),
        _ = sleep(Duration::from_millis(30)) => println!("guest left"),
    }
    println!("next guest");
}
```

```text
tea is being made
table 7 is free again
guest left
next guest
```

Walkthrough:

- `serve` reached `sleep` and stopped at `await`.
- The guest left earlier, and the `serve` branch is dropped. The `tea is served` line never runs.
- Local variables are destroyed as on a normal exit: the table is free. That is why files, connections and locks do not leak.
- The table was freed **before** the `guest left` line: `select!` first drops the other branches, then runs the body.

Cancellation is possible only at an `await`. Code between two `await`s runs as a whole.

## A handler loop

```rust
use std::time::Duration;
use tokio::sync::{mpsc, oneshot};
use tokio::time::{interval, sleep};

#[tokio::main]
async fn main() {
    let (orders_tx, mut orders) = mpsc::channel::<u32>(8);
    let (stop_tx, mut stop) = oneshot::channel::<()>();

    tokio::spawn(async move {
        for id in 1..=2 {
            sleep(Duration::from_millis(40)).await;
            orders_tx.send(id).await.unwrap();
        }
        sleep(Duration::from_millis(40)).await;
        stop_tx.send(()).unwrap();
        orders_tx.closed().await; // keep the channel open
    });

    let mut report = interval(Duration::from_millis(100));
    report.tick().await; // the first tick is immediate
    loop {
        tokio::select! {
            Some(id) = orders.recv() => println!("order {id}"),
            _ = report.tick() => println!("report"),
            _ = &mut stop => {
                println!("closing");
                break;
            }
        }
    }
}
```

```text
order 1
order 2
report
closing
```

Walkthrough:

- On every loop step the branches are created anew and one of them runs.
- `Some(id) = orders.recv()` is a pattern: if the channel is closed and `None` arrives, the branch is disabled until this `select!` ends.
- `&mut stop` passes the future by reference so that it survives the loop step: `oneshot::Receiver` is itself a future.
- The `recv` not chosen was dropped many times, yet no order was lost. For `recv` this is guaranteed, for an arbitrary function it is not.

## When to use

| Criterion | `select!` | `join!` | `spawn` |
|---|---|---|---|
| how many results | the first | all | each separately |
| the others | cancelled | run | live on their own |
| parallel on cores | no | no | yes |
| access to local variables | yes | yes | `'static` only |

The Go counterpart is [`select` over channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md), but there an operation not chosen simply does not happen, while here started work is dropped.

## Try it yourself

<details>
<summary>In the first program start the slow supplier with `tokio::spawn` and wait for its `JoinHandle` in `select!`. What changes?</summary>


The line `slow: answer is ready` appears: dropping a `JoinHandle` does not stop the task.


</details>

<details>
<summary>In the third program replace `&mut stop` with `stop`. What does the compiler say?</summary>


An error about a moved value: the first loop step would take `stop` for itself.


</details>

## Beginner mistakes

- ❌ Assuming a branch not chosen will finish → ✅ it is dropped.
- ❌ An important file write inside a branch → ✅ a separate task and a channel.
- ❌ Long synchronous code in a branch body → ✅ while it runs, the other branches are not polled.

## Summary

- `select!` takes the first ready future.
- Cancellation is dropping a future at an `await`.
- `Drop` always runs.
- A loop with `select!` is the usual shape of a long-lived task.

**Next:** how to limit running time and stop the whole program: [module 05](../05-timeouts-and-shutdown/overview.en.md).

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Goroutines and channels (Go)](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Tokio: select](https://tokio.rs/tokio/tutorial/select)
- [tokio::select!](https://docs.rs/tokio/1/tokio/macro.select.html)
