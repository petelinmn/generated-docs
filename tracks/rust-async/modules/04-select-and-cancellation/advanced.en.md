---
title: "04 · select! and cancellation: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! and cancellation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Cancellation safety

An operation is **cancellation safe** if it can be dropped at an `await` and started again without losing data. The function below takes two orders in a row from a channel and lacks this property:

```rust
use std::time::Duration;
use tokio::sync::mpsc;
use tokio::time::{interval, sleep};

// Not cancellation safe: the received items live inside the future.
async fn read_pair(rx: &mut mpsc::Receiver<u32>) -> (u32, u32) {
    let first = rx.recv().await.unwrap();
    let second = rx.recv().await.unwrap();
    (first, second)
}

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel(8);
    tokio::spawn(async move {
        for id in 1..=4 {
            tx.send(id).await.unwrap();
            sleep(Duration::from_millis(40)).await;
        }
        sleep(Duration::from_secs(1)).await;
    });

    let mut tick = interval(Duration::from_millis(60));
    tick.tick().await;
    for _ in 0..3 {
        tokio::select! {
            pair = read_pair(&mut rx) => println!("pair {pair:?}"),
            _ = tick.tick() => println!("tick"),
        }
    }
}
```

```text
pair (1, 2)
tick
tick
```

Order 3 is gone: it had already been taken from the channel and lay in the local variable `first` when the timer fired. The compiler does not catch such a mistake.

The fix is to keep what has been collected **outside** the branch and leave one safe operation in the branch:

```rust
use std::time::Duration;
use tokio::sync::mpsc;
use tokio::time::{interval, sleep};

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel(8);
    tokio::spawn(async move {
        for id in 1..=4 {
            tx.send(id).await.unwrap();
            sleep(Duration::from_millis(40)).await;
        }
    });

    let mut tick = interval(Duration::from_millis(60));
    tick.tick().await;
    let mut pending = Vec::new(); // survives a cancelled branch
    loop {
        tokio::select! {
            next = rx.recv() => match next {
                Some(id) => {
                    pending.push(id);
                    if pending.len() == 2 {
                        println!("pair {pending:?}");
                        pending.clear();
                    }
                }
                None => break,
            },
            _ = tick.tick() => println!("tick"),
        }
    }
}
```

```text
pair [1, 2]
tick
tick
pair [3, 4]
tick
```

## Continuing the same future

If `brew()` is written right in the branch of a loop, brewing starts anew on each step. A pinned future is polled by reference:

```rust
use std::time::Duration;
use tokio::time::{Instant, interval, sleep};

async fn brew() -> &'static str {
    sleep(Duration::from_millis(100)).await;
    "tea"
}

#[tokio::main]
async fn main() {
    let start = Instant::now();
    let mut tick = interval(Duration::from_millis(40));
    tick.tick().await;

    let brewing = brew();
    tokio::pin!(brewing);
    let mut ticks = 0;
    let drink = loop {
        tokio::select! {
            drink = &mut brewing => break drink, // the same future continues
            _ = tick.tick() => ticks += 1,
        }
    };
    println!("{drink} after {ticks} ticks, under 200 ms: {}", start.elapsed().as_millis() < 200);
}
```

```text
tea after 2 ticks, under 200 ms: true
```

`tokio::pin!` pins the value in place. Why this is needed is explained in [module 10](../10-pin-and-self-references/overview.en.md).

## The polling order

By default `select!` starts polling from a random branch so that none starves. `biased` sets the order from top to bottom:

```rust
use tokio::sync::mpsc;

async fn count(prefer_first: bool) -> (u32, u32) {
    let (tx_a, mut a) = mpsc::channel(1000);
    let (tx_b, mut b) = mpsc::channel(1000);
    for i in 0..1000 {
        tx_a.send(i).await.unwrap();
        tx_b.send(i).await.unwrap();
    }
    let (mut from_a, mut from_b) = (0, 0);
    for _ in 0..500 {
        if prefer_first {
            tokio::select! {
                biased;
                _ = a.recv() => from_a += 1,
                _ = b.recv() => from_b += 1,
            }
        } else {
            tokio::select! {
                _ = a.recv() => from_a += 1,
                _ = b.recv() => from_b += 1,
            }
        }
    }
    (from_a, from_b)
}

#[tokio::main]
async fn main() {
    println!("biased: {:?}", count(true).await);
    let (a, b) = count(false).await;
    println!("random: both were served {}", a > 150 && b > 150);
}
```

```text
biased: (500, 0)
random: both were served true
```

`biased` is needed when priority matters: a stop signal is checked before the queue. A fast source goes last, otherwise it pushes the others out.

## Conditions and `else`

- `recv = rx.recv(), if open => …` means the branch takes part only if the condition is true. The future is still **created**, but not polled.
- `else => …` runs when all branches are disabled. Without `else` that situation panics.

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Goroutines and channels (Go)](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Cancellation safety](https://docs.rs/tokio/1/tokio/macro.select.html#cancellation-safety)
- [tokio::pin!](https://docs.rs/tokio/1/tokio/macro.pin.html)
