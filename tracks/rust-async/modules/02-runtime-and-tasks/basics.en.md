---
title: "02 · Runtime and tasks: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 02 · Runtime and tasks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-futures-and-executor/basics.en.md) · **Time:** ~1.5 h

## What this module is about

Placing an order, the "Tea Stall" checks the stock of each item and sends an e-mail. The checks can go concurrently, and the customer need not wait for the e-mail. By the end of the module the reader can:

- run waits concurrently;
- create tasks and collect results;
- avoid stopping the runtime with blocking code.

## Model: a task queue and worker threads

The **runtime** is the executor of [module 01](../01-futures-and-executor/basics.en.md) with timers and networking. A **task** is a light analogue of a thread: a future the runtime polls by itself.

```mermaid
flowchart LR
  S[tokio::spawn] --> Q[task queue]
  Q --> W1[worker thread 1]
  Q --> W2[worker thread 2]
  R[reactor: timers, network] -->|wake| Q
```

## Setup

```bash
cargo new learn && cd learn
cargo add tokio --features full
```

Each program of the module replaces `src/main.rs` completely. `#[tokio::main]` creates a runtime and runs `main` on it.

## One by one and concurrently

```rust
use std::time::{Duration, Instant};
use tokio::time::sleep;

async fn check(tea: &'static str) -> &'static str {
    sleep(Duration::from_millis(100)).await;
    tea
}

#[tokio::main]
async fn main() {
    let start = Instant::now();
    let a = check("sencha").await;
    let b = check("assam").await;
    println!("one by one: {a} {b}, at least 200 ms: {}", start.elapsed().as_millis() >= 200);

    let start = Instant::now();
    let (a, b) = tokio::join!(check("sencha"), check("assam"));
    println!("join!: {a} {b}, under 190 ms: {}", start.elapsed().as_millis() < 190);
}
```

```text
one by one: sencha assam, at least 200 ms: true
join!: sencha assam, under 190 ms: true
```

Two `await`s in a row add the delays. `join!` polls both futures in the current task, so the total is close to the longest delay.

## Tasks

```rust
use std::time::Duration;
use tokio::task::JoinSet;
use tokio::time::sleep;

async fn check(id: u64) -> u64 {
    sleep(Duration::from_millis(30 * id)).await;
    id * 10
}

#[tokio::main]
async fn main() {
    let handle = tokio::spawn(async {
        println!("spawned task runs on its own");
        7
    });
    sleep(Duration::from_millis(20)).await;
    println!("main awaits the handle: {}", handle.await.unwrap());

    let mut set = JoinSet::new();
    for id in [3, 1, 2] {
        set.spawn(check(id));
    }
    while let Some(result) = set.join_next().await {
        println!("finished: {}", result.unwrap());
    }

    let broken = tokio::spawn(async {
        if true {
            panic!("broken order");
        }
    });
    let error = broken.await.unwrap_err();
    println!("is_panic: {}, the program goes on", error.is_panic());
}
```

```text
spawned task runs on its own
main awaits the handle: 7
finished: 10
finished: 20
finished: 30
is_panic: true, the program goes on
```

Walkthrough:

- The task started working right after `spawn`, without waiting for `handle.await`.
- `JoinSet` returns results **as they are ready**: 10, 20, 30, although started as 3, 1, 2.
- A panic in a task does not bring the program down: it arrives as an error at `await`.

## Blocking code

A **blocking call** holds the thread and does not return control: `std::thread::sleep`, a synchronous read of a large file, long computation.

```rust
use std::sync::Arc;
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;

async fn ticks_during(blocking_properly: bool) -> u32 {
    let ticks = Arc::new(AtomicU32::new(0));
    let counter = ticks.clone();
    let ticker = tokio::spawn(async move {
        loop {
            tokio::time::sleep(Duration::from_millis(10)).await;
            counter.fetch_add(1, Ordering::Relaxed);
        }
    });
    tokio::task::yield_now().await; // let the ticker start

    let work = || std::thread::sleep(Duration::from_millis(200));
    if blocking_properly {
        tokio::task::spawn_blocking(work).await.unwrap();
    } else {
        work();
    }
    ticker.abort();
    ticks.load(Ordering::Relaxed)
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    println!("thread::sleep in async, ticks: {}", ticks_during(false).await);
    println!("spawn_blocking, ticks > 5: {}", ticks_during(true).await > 5);
}
```

```text
thread::sleep in async, ticks: 0
spawn_blocking, ticks > 5: true
```

On a single-threaded runtime not one tick happened during 200 ms of blocking: the timer task never got control. `spawn_blocking` runs the work on a separate thread pool, and the other tasks go on.

## When to use

| Criterion | `join!` | `spawn` |
|---|---|---|
| where it runs | in the current task | a separate task |
| parallel on several cores | no | possible |
| borrowing local variables | yes | no (`'static`) |
| outlives the caller | no | yes |

For computation on all cores threads or `rayon` are more convenient ([Rust module 12](../../../rust/modules/12-concurrency/overview.en.md)).

## Try it yourself

<details>
<summary>In the second program remove the `sleep` before `handle.await`. Does the order of the two lines change?</summary>


No: the task's message is printed before `await` returns its result. But the order relative to anything else `main` does is no longer guaranteed.


</details>

<details>
<summary>In the first program replace `join!` with two spawned tasks. What changes?</summary>


The time stays around 100 ms, but two `JoinHandle`s must be awaited and the arguments must be `'static`.


</details>

## Beginner mistakes

- ❌ `std::thread::sleep` in `async` → ✅ `tokio::time::sleep`.
- ❌ `spawn` where `join!` is enough → ✅ fewer tasks, simpler cancellation and errors.
- ❌ Ignoring a `JoinHandle` → ✅ the task's panic goes unnoticed by the caller.

## Summary

- Concurrency comes from `join!` or `spawn`.
- `JoinSet` returns results as they are ready.
- A task's panic is an `Err` for the awaiter.
- Blocking work goes to `spawn_blocking`.

**Next:** how tasks exchange data: [module 03](../03-channels-and-sync/overview.en.md).

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Concurrency (Rust)](../../../rust/modules/12-concurrency/overview.en.md)

## Sources

- [Tokio: spawning](https://tokio.rs/tokio/tutorial/spawning)
- [tokio::task](https://docs.rs/tokio/1/tokio/task/)
- [JoinSet](https://docs.rs/tokio/1/tokio/task/struct.JoinSet.html)
