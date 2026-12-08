---
title: "13 · Async и Tokio: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-08
---

# 13 · Async и Tokio: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Паника в задаче

`src/main.rs`:

```rust
#[tokio::main]
async fn main() {
    let handle = tokio::spawn(async { panic!("task failed") });
    let error: tokio::task::JoinError = handle.await.unwrap_err();
    println!("panic: {}", error.is_panic());
    println!("main goes on");
}
```

```console
$ cargo run -q
panic: true
main goes on

thread 'tokio-rt-worker' panicked at src\main.rs:3:39:
task failed
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## Отмена через уничтожение

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::{sleep, timeout};

struct Noisy;

impl Drop for Noisy {
    fn drop(&mut self) {
        println!("the future was dropped");
    }
}

async fn slow() -> u32 {
    let _noisy = Noisy;
    sleep(Duration::from_secs(60)).await;
    println!("never printed");
    1
}

#[tokio::main]
async fn main() {
    let result = timeout(Duration::from_millis(20), slow()).await;
    println!("timed out: {}", result.is_err());
}
```

```console
$ cargo run -q
the future was dropped
timed out: true
```

Future уничтожается, и код после `.await` не выполняется. Отмена возможна только в точке `.await`.

## select

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::sync::mpsc;
use tokio::time::sleep;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel::<u32>(8);
    tokio::spawn(async move {
        for n in 1..=3 {
            tx.send(n).await.unwrap();
        }
        sleep(Duration::from_secs(60)).await; // keeps the sender alive
    });

    loop {
        tokio::select! {
            Some(n) = rx.recv() => println!("message {n}"),
            _ = sleep(Duration::from_millis(50)) => {
                println!("quiet for 50 ms, stopping");
                break;
            }
        }
    }
}
```

```console
$ cargo run -q
message 1
message 2
message 3
quiet for 50 ms, stopping
```

`select!` ждёт первую готовую ветвь, а future остальных уничтожает. Поэтому в цикле используйте операции, безопасные к отмене (cancel safe): `recv` у `mpsc` безопасен, а `write_all` и `read_exact` — нет.

## abort и отсоединение

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::sleep;

#[tokio::main]
async fn main() {
    let handle = tokio::spawn(async {
        loop {
            sleep(Duration::from_millis(5)).await;
        }
    });
    sleep(Duration::from_millis(20)).await;
    handle.abort();
    println!("cancelled: {}", handle.await.unwrap_err().is_cancelled());

    // Dropping a handle does not stop the task: it detaches it.
    let (tx, rx) = tokio::sync::oneshot::channel();
    drop(tokio::spawn(async move { tx.send("still ran").unwrap() }));
    println!("{}", rx.await.unwrap());
}
```

```console
$ cargo run -q
cancelled: true
still ran
```

## Мягкая остановка

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::sync::watch;
use tokio::time::sleep;

async fn worker(id: u32, mut stop: watch::Receiver<bool>) -> String {
    loop {
        tokio::select! {
            _ = stop.changed() => return format!("worker {id} cleaned up"),
            _ = sleep(Duration::from_millis(5)) => {} // one unit of work
        }
    }
}

#[tokio::main]
async fn main() {
    let (stop_tx, stop_rx) = watch::channel(false);
    let a = tokio::spawn(worker(1, stop_rx.clone()));
    let b = tokio::spawn(worker(2, stop_rx));

    sleep(Duration::from_millis(20)).await;
    stop_tx.send(true).unwrap();
    println!("{}", a.await.unwrap());
    println!("{}", b.await.unwrap());
}
```

```console
$ cargo run -q
worker 1 cleaned up
worker 2 cleaned up
```

Вместо `abort` задаче передают сигнал, чтобы она сама завершила работу. Готовый `CancellationToken` есть в крейте `tokio-util`.

## Блокирующий код

`src/main.rs`:

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep};

async fn ticker(start: Instant) -> bool {
    sleep(Duration::from_millis(10)).await;
    start.elapsed() >= Duration::from_millis(100) // was it delayed?
}

#[tokio::main(flavor = "current_thread")]
async fn main() {
    let start = Instant::now();
    let (late, ()) = tokio::join!(ticker(start), async {
        std::thread::sleep(Duration::from_millis(100)); // blocks the runtime thread
    });
    println!("with thread::sleep, ticker was late: {late}");

    let start = Instant::now();
    let (late, _) = tokio::join!(
        ticker(start),
        tokio::task::spawn_blocking(|| std::thread::sleep(Duration::from_millis(100)))
    );
    println!("with spawn_blocking, ticker was late: {late}");
}
```

```console
$ cargo run -q
with thread::sleep, ticker was late: true
with spawn_blocking, ticker was late: false
```

Синхронный ввод-вывод, долгие вычисления и `std::thread::sleep` выносите в `spawn_blocking`.

## Каналы Tokio

`src/main.rs`:

```rust
use tokio::sync::{broadcast, mpsc, oneshot, watch};

#[tokio::main]
async fn main() {
    let (tx, mut rx) = mpsc::channel(1);
    println!("mpsc: {:?} {}", tx.try_send(1), tx.try_send(2).is_err());
    println!("      {:?}", rx.recv().await);

    let (tx, rx) = oneshot::channel();
    tx.send("one answer").unwrap();
    println!("oneshot: {:?}", rx.await);

    let (tx, mut a) = broadcast::channel(8);
    let mut b = tx.subscribe();
    tx.send("news").unwrap();
    println!("broadcast: {:?} {:?}", a.recv().await, b.recv().await);

    let (tx, rx) = watch::channel(1);
    tx.send(2).unwrap();
    tx.send(3).unwrap();
    println!("watch: {}", *rx.borrow()); // only the latest value is kept
}
```

```console
$ cargo run -q
mpsc: Ok(()) true
      Some(1)
oneshot: Ok("one answer")
broadcast: Ok("news") Ok("news")
watch: 3
```

## Ограничение и общее состояние

`src/main.rs`:

```rust
use std::sync::Arc;
use std::sync::atomic::{AtomicUsize, Ordering};
use std::time::Duration;
use tokio::sync::Semaphore;
use tokio::time::sleep;

#[tokio::main]
async fn main() {
    let permits = Arc::new(Semaphore::new(3));
    let running = Arc::new(AtomicUsize::new(0));
    let peak = Arc::new(AtomicUsize::new(0));

    let tasks: Vec<_> = (0..10)
        .map(|_| {
            let (permits, running, peak) = (permits.clone(), running.clone(), peak.clone());
            tokio::spawn(async move {
                let _permit = permits.acquire().await.unwrap();
                let now = running.fetch_add(1, Ordering::SeqCst) + 1;
                peak.fetch_max(now, Ordering::SeqCst);
                sleep(Duration::from_millis(10)).await;
                running.fetch_sub(1, Ordering::SeqCst);
            })
        })
        .collect();
    for task in tasks {
        task.await.unwrap();
    }
    println!("peak concurrency: {}", peak.load(Ordering::SeqCst));
}
```

```console
$ cargo run -q
peak concurrency: 3
```

`std::sync::Mutex` подходит, если блокировка не держится через `.await`. Если держится — нужен `tokio::sync::Mutex`:

`src/main.rs`:

```rust
use std::sync::Arc;
use tokio::sync::Mutex;

#[tokio::main]
async fn main() {
    let log = Arc::new(Mutex::new(Vec::new()));
    let tasks: Vec<_> = (1..=3)
        .map(|id| {
            let log = Arc::clone(&log);
            tokio::spawn(async move {
                let mut guard = log.lock().await;
                guard.push(id);
                tokio::task::yield_now().await; // the guard is held across .await
                guard.push(id);
            })
        })
        .collect();
    for task in tasks {
        task.await.unwrap();
    }
    let log = log.lock().await;
    println!(
        "pairs stayed together: {}",
        log.chunks(2).all(|p| p[0] == p[1])
    );
}
```

```console
$ cargo run -q
pairs stayed together: true
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
