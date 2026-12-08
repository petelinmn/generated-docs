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
updated: 2026-12-08
---

# 13 · Async and Tokio: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

First async functions and running things concurrently.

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
