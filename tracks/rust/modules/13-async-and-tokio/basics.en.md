---
title: "13 · Async and Tokio: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-24
---

# 13 · Async and Tokio: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The threads from [module 12](../12-concurrency/basics.en.md) are expensive: each has its own stack and waiting for a network reply occupies a whole thread. For thousands of simultaneous waits asynchrony (async) is used: while waiting a function hands the thread to other tasks. In Rust the mechanism is built differently from other languages and needs a runtime. By the end of the module the reader can:

- write an `async fn` and call it with `.await`;
- explain that a future is lazy;
- run tasks in parallel: `join!`, `spawn`, `JoinSet`;
- limit the number of simultaneous tasks and the waiting time: `Semaphore`, `timeout`, `select!`.

## The model: a waiter with several tables

A **future** is a value "work that will finish someday", an object with a `poll` method. An `async fn` returns such a future but starts nothing. A **runtime**, here `tokio`, is the waiter: it polls futures and when one waits for I/O (`.await`) moves on to another. That is why one thread serves many tasks. A **task** is a future handed to the runtime through `tokio::spawn`: it lives independently. The rule: between `.await` points the code must not block the thread or all tables stop.

```mermaid
flowchart LR
  F["async fn call → Future (lazy)"] -->|".await / spawn"| R["tokio runtime"]
  R --> P["poll"]
  P -->|"Pending: I/O not ready"| R
  P -->|"Ready(value)"| D["result"]
```

## Setup and a first run

```toml
[dependencies]
tokio = { version = "1", features = ["full"] }
```

`#[tokio::main]` builds a runtime and runs the body of `main` on it.

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::sleep;

async fn fetch(id: u32) -> String {
    sleep(Duration::from_millis(10)).await;
    format!("user {id}")
}

#[tokio::main]
async fn main() {
    println!("{}", fetch(1).await);
}
```

```console
$ cargo run -q
user 1
```

## A future is lazy

`src/main.rs`:

```rust
async fn greet() {
    println!("inside");
}

#[tokio::main]
async fn main() {
    let future = greet(); // nothing has run yet
    println!("created");
    future.await;
}
```

```console
$ cargo run -q
created
inside
```

This differs from a C# `Task` and from goroutines: calling the function starts nothing.

## Sequential and concurrent

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep};

async fn step(name: &str, ms: u64) -> &str {
    println!("{name} starts");
    sleep(Duration::from_millis(ms)).await;
    println!("{name} ends");
    name
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    let start = Instant::now();
    step("a", 100).await;
    step("b", 100).await;
    println!(
        "one after another: {}",
        start.elapsed() >= Duration::from_millis(200)
    );

    let start = Instant::now();
    let pair = tokio::join!(step("slow", 100), step("fast", 50));
    println!("{pair:?}");
    println!("together: {}", start.elapsed() < Duration::from_millis(150));
}
```

```console
$ cargo run -q
a starts
a ends
b starts
b ends
one after another: true
slow starts
fast starts
fast ends
slow ends
("slow", "fast")
together: true
```

`join!` polls several futures inside one task. It is concurrency without extra threads.

## Tasks

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::task::JoinSet;
use tokio::time::sleep;

#[tokio::main]
async fn main() {
    let handle = tokio::spawn(async { 6 * 7 });
    println!("{}", handle.await.unwrap());

    let mut set = JoinSet::new();
    for ms in [60, 20, 40] {
        set.spawn(async move {
            sleep(Duration::from_millis(ms)).await;
            ms
        });
    }
    while let Some(done) = set.join_next().await {
        print!("{} ", done.unwrap()); // in completion order
    }
    println!();
}
```

```console
$ cargo run -q
42
20 40 60 
```

`tokio::spawn` hands a future to the runtime: the task runs on its own, possibly on another thread.

## A scenario: parallel requests with a limit and a timeout

Four items must be fetched. At most two requests may run at a time and each gets 100 ms. Item 3 "hangs". The `Cargo.toml` is as in the section above.

```rust
use std::time::Duration;
use tokio::sync::Semaphore;
use tokio::task::JoinSet;
use tokio::time::{sleep, timeout};
use std::sync::Arc;

async fn fetch(id: u32) -> Result<String, String> {
    // Pretend that item 3 hangs.
    let delay = if id == 3 { 500 } else { 20 * id as u64 };
    sleep(Duration::from_millis(delay)).await;
    Ok(format!("item {id}"))
}

#[tokio::main]
async fn main() {
    // At most two requests at a time, each with its own deadline.
    let limit = Arc::new(Semaphore::new(2));
    let mut set = JoinSet::new();
    for id in 1..=4 {
        let limit = Arc::clone(&limit);
        set.spawn(async move {
            let _permit = limit.acquire().await.unwrap();
            match timeout(Duration::from_millis(100), fetch(id)).await {
                Ok(Ok(text)) => format!("{text}: ok"),
                Ok(Err(e)) => format!("item {id}: error {e}"),
                Err(_) => format!("item {id}: timed out"),
            }
        });
    }
    let mut results = Vec::new();
    while let Some(done) = set.join_next().await {
        results.push(done.unwrap());
    }
    results.sort();
    for line in results {
        println!("{line}");
    }

    // select! takes the first branch to finish and drops the other future.
    tokio::select! {
        v = fetch(1) => println!("fetch won: {v:?}"),
        _ = sleep(Duration::from_millis(5)) => println!("timer won"),
    }
}
```

```console
$ cargo run -q
item 1: ok
item 2: ok
item 3: timed out
item 4: ok
timer won
```

A blocking call inside `async` stops everyone:

```rust
use std::time::Duration;

#[tokio::main(flavor = "current_thread")]
async fn main() {
    let ticker = tokio::spawn(async {
        for i in 0..3 {
            println!("tick {i}");
            tokio::time::sleep(Duration::from_millis(10)).await;
        }
    });
    // Blocks the only thread: the ticker cannot run until this returns.
    std::thread::sleep(Duration::from_millis(100));
    println!("blocking done");
    ticker.await.unwrap();
}
```

```console
$ cargo run -q
blocking done
tick 0
tick 1
tick 2
```

### Walkthrough

- `Semaphore::new(2)` hands out two permits; the other tasks wait in `acquire()`. A task is an `async` block so waiting does not occupy a thread.
- `timeout(100 ms, fetch(id))` returns `Err` if the future did not finish in time: item 3 gets `timed out` and the others `ok`. A cancelled future is simply dropped.
- `select!` waits for the first of two futures and drops the other; here the timer wins because `fetch(1)` takes 20 ms against 5 ms.
- In the second example `std::thread::sleep` holds the only thread and the `ticker` task does not start: `tick 0` is printed only after `blocking done`. Blocking work is moved to `spawn_blocking` or `tokio::time::sleep` is used.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| thousands of connections, waiting for network and files | `async` + `tokio` | a thread per connection |
| several requests at once, wait for all | `join!` / `JoinSet` | sequential `.await` |
| limit parallelism, a waiting deadline | `Semaphore`, `timeout`, `select!` | endless waiting |
| heavy CPU computation | threads or `spawn_blocking` ([module 12](../12-concurrency/basics.en.md)) | a long loop inside `async` |
| a simple sequential utility | ordinary synchronous code | `async` without need |

Comparison with analogues: `async/await` is familiar from [C#](../../../csharp/modules/10-async-await/overview.en.md), [Python asyncio](../../../python/modules/14-asyncio/overview.en.md) and [Go](../../../golang/modules/10-synchronization-and-context/overview.en.md) (which uses goroutines and `context` instead). Unlike a C# `Task` a Rust future is lazy and does not start without `.await` or `spawn`; the runtime is not in the standard library and is added (`tokio`). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if `fetch(1);` is called without `.await` and `spawn`?
2. Why does `join!(step("slow", 100), step("fast", 50))` take about 100 ms and not 150?
3. What changes in the scenario if `Semaphore::new(2)` is replaced by `Semaphore::new(4)`?

<details>
<summary>Answers</summary>

1. Nothing: the future is created but not polled so the body does not run (the compiler warns about an unused value).
2. The futures are polled simultaneously in one task: the waits overlap and the total time is the maximum of the two and not the sum.
3. All four requests start at once; the result is the same but tasks do not wait for a permit. Item 3 still gets `timed out`.

</details>

## Summary

- An `async fn` returns a lazy future; it runs only when it is `.await`ed or passed to `spawn`.
- The runtime (`tokio`) polls futures and frees the thread while waiting for I/O.
- `join!` waits for several futures in one task while `spawn` and `JoinSet` create independent tasks.
- `timeout`, `select!` and `Semaphore` limit time and parallelism; a cancelled future is dropped.
- A blocking call inside `async` stops all tasks on the thread: use `spawn_blocking`.

**Next:** how to read and write files and convert data to JSON — I/O and `serde` — in [module 14](../14-io-and-serde/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [12 · Concurrency](../../modules/12-concurrency/overview.en.md)
- [10 · Closures and iterators](../../modules/10-closures-and-iterators/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [Python asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Go synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)

## Sources

- [The Book: async and await](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [Async Book](https://rust-lang.github.io/async-book/)
- [std::future::Future](https://doc.rust-lang.org/std/future/trait.Future.html)
- [Tokio tutorial](https://tokio.rs/tokio/tutorial)
- [tokio::select!](https://docs.rs/tokio/latest/tokio/macro.select.html)
- [Tokio: graceful shutdown](https://tokio.rs/tokio/topics/shutdown)
