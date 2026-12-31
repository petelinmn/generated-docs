---
title: "03 · Channels and synchronization: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 03 · Channels and synchronization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-runtime-and-tasks/basics.en.md) · **Time:** ~1.5 h

## What this module is about

"Tea Stall" orders come from the website and from the app, and there is one warehouse. If every task changes the stock itself, synchronization is needed; if one task owns the warehouse, the others send it messages. By the end of the module the reader can:

- pass messages between tasks;
- bound a queue;
- get an answer to a request;
- finish a handler.

## Model: an order window

A **channel** is a queue with two ends: a sender puts, a receiver takes. An **owner task** is the only one touching the data; the technique is called an actor.

```mermaid
flowchart LR
  W[web task] -->|Command| Q[mpsc, capacity 8]
  A[app task] -->|Command| Q
  Q --> S[warehouse task owns stock]
  S -->|oneshot reply| W
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) with `tokio` and `features = full`.

## A queue from many to one

```rust
use tokio::sync::mpsc;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel::<String>(2);

    for shop in ["web", "app"] {
        let tx = tx.clone();
        tokio::spawn(async move {
            for number in 1..=2 {
                tx.send(format!("{shop}-{number}")).await.unwrap();
            }
        });
    }
    drop(tx); // otherwise recv never returns None

    let mut orders = Vec::new();
    while let Some(order) = rx.recv().await {
        orders.push(order);
    }
    orders.sort();
    println!("{orders:?}");
}
```

```text
["app-1", "app-2", "web-1", "web-2"]
```

Walkthrough:

- `channel(2)` holds at most two messages; when full, `send().await` waits.
- `tx.clone()` gives each task its own sender.
- `recv` returns `None` when **all** senders are dropped. That is why the original `tx` is dropped explicitly.
- The order between tasks is not defined, so the result is sorted. Messages of one sender arrive in order.

## A full and a closed queue

```rust
use tokio::sync::mpsc;
use tokio::sync::mpsc::error::TrySendError;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel(2);
    for order in 1..=3 {
        match tx.try_send(order) {
            Ok(()) => println!("{order}: queued"),
            Err(TrySendError::Full(order)) => println!("{order}: queue is full"),
            Err(TrySendError::Closed(order)) => println!("{order}: nobody listens"),
        }
    }
    println!("received: {:?}", rx.recv().await);
    println!("free slots: {}", tx.capacity());

    drop(rx);
    println!("after drop: {}", tx.send(4).await.is_err());
}
```

```text
1: queued
2: queued
3: queue is full
received: Some(1)
free slots: 1
after drop: true
```

**Backpressure** means the receiver cannot keep up, and senders have to wait or get a refusal. Without a limit the queue grows until memory runs out. `try_send` refuses at once and gives the message back.

## Request and answer

```rust
use std::collections::HashMap;
use tokio::sync::{mpsc, oneshot};

enum Command {
    Take {
        tea: String,
        reply: oneshot::Sender<bool>,
    },
}

async fn warehouse(mut commands: mpsc::Receiver<Command>) {
    let mut stock = HashMap::from([("sencha".to_string(), 1)]);
    while let Some(Command::Take { tea, reply }) = commands.recv().await {
        let taken = match stock.get_mut(&tea) {
            Some(left) if *left > 0 => {
                *left -= 1;
                true
            }
            _ => false,
        };
        let _ = reply.send(taken); // the customer may have left
    }
}

#[tokio::main]
async fn main() {
    let (tx, rx) = mpsc::channel(8);
    let worker = tokio::spawn(warehouse(rx));

    for customer in ["Ann", "Bob"] {
        let (reply, answer) = oneshot::channel();
        tx.send(Command::Take { tea: "sencha".into(), reply }).await.unwrap();
        println!("{customer}: {}", answer.await.unwrap());
    }

    drop(tx);
    worker.await.unwrap();
    println!("warehouse stopped");
}
```

```text
Ann: true
Bob: false
warehouse stopped
```

Walkthrough:

- The stock is an ordinary `HashMap` without locks: only `warehouse` touches it.
- A `oneshot` sender is put into the command, the address for one answer.
- The first customer got the tea, the second did not: commands are processed one at a time, and there is no race.
- Dropping `tx` ends the loop, and the task stops by itself.

## When to use

| Criterion | Owner task | `Mutex` |
|---|---|---|
| long operations on the state | natural | the lock is held long |
| simple reads and writes | much code | short |
| order of operations | a queue | not defined |
| backpressure | yes | no |

## Try it yourself

<details>
<summary>In the first program delete `drop(tx)`. What happens?</summary>


The program hangs: the receiver waits for new messages because one sender is still alive in `main`.


</details>

<details>
<summary>In the third program set the stock to 2. What do the customers see?</summary>


Both get `true`.


</details>

## Beginner mistakes

- ❌ `unbounded_channel` by default → ✅ a bounded capacity.
- ❌ A forgotten sender → ✅ `drop` it or move it into a task.
- ❌ `unwrap` on `reply.send` → ✅ the receiver may be gone, which is not a warehouse error.

## Summary

- `mpsc` connects tasks, `oneshot` returns an answer.
- Capacity sets the backpressure.
- Closing a channel is the signal to finish.
- A state owner removes the need for locks.

**Next:** how to wait on several channels at once and what happens to the ones not chosen: [module 04](../04-select-and-cancellation/overview.en.md).

## Related materials

- [Runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Concurrency (Rust)](../../../rust/modules/12-concurrency/overview.en.md)
- [Goroutines and channels (Go)](../../../golang/modules/09-goroutines-and-channels/overview.en.md)

## Sources

- [Tokio: channels](https://tokio.rs/tokio/tutorial/channels)
- [mpsc](https://docs.rs/tokio/1/tokio/sync/mpsc/)
- [oneshot](https://docs.rs/tokio/1/tokio/sync/oneshot/)
