---
title: "13 · Async и Tokio: базовая теория"
lang: ru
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

# 13 · Async и Tokio: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первые асинхронные функции и конкурентный запуск.

## Подключение и первый запуск

```toml
[dependencies]
tokio = { version = "1", features = ["full"] }
```

`#[tokio::main]` создаёт runtime и выполняет на нём тело `main`.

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

## Future ленив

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

Это отличается от `Task` в C# и от горутин: вызов функции ничего не запускает.

## Последовательно и одновременно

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

`join!` опрашивает несколько future в одной задаче. Это конкурентность без дополнительных потоков.

## Задачи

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

`tokio::spawn` отдаёт future в runtime: задача выполняется самостоятельно, возможно в другом потоке.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · Многопоточность](../../modules/12-concurrency/overview.ru.md)
- [10 · Замыкания и итераторы](../../modules/10-closures-and-iterators/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [Синхронизация и context в Go](../../../golang/modules/10-synchronization-and-context/overview.ru.md)

## Источники

- [The Book: async and await](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [Async Book](https://rust-lang.github.io/async-book/)
- [std::future::Future](https://doc.rust-lang.org/std/future/trait.Future.html)
- [Tokio tutorial](https://tokio.rs/tokio/tutorial)
- [tokio::select!](https://docs.rs/tokio/latest/tokio/macro.select.html)
- [Tokio: graceful shutdown](https://tokio.rs/tokio/topics/shutdown)
