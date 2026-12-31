---
title: "03 · Каналы и синхронизация: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 03 · Каналы и синхронизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## broadcast

Каждый получатель видит все значения, но буфер общий и ограниченный. Отставший теряет самые старые и узнаёт об этом:

```rust
use tokio::sync::broadcast::{self, error::RecvError};

#[tokio::main]
async fn main() {
    let (tx, mut rx) = broadcast::channel(2);
    for price in [450, 460, 470, 480] {
        tx.send(price).unwrap();
    }
    drop(tx);

    loop {
        match rx.recv().await {
            Ok(price) => println!("price {price}"),
            Err(RecvError::Lagged(missed)) => println!("lagged, missed {missed}"),
            Err(RecvError::Closed) => break,
        }
    }
}
```

```text
lagged, missed 2
price 470
price 480
```

## watch

Хранится только последнее значение: подходит для настроек и состояния.

```rust
use tokio::sync::watch;

#[tokio::main]
async fn main() {
    let (tx, mut rx) = watch::channel("open");
    tx.send("busy").unwrap();
    tx.send("closed").unwrap();

    rx.changed().await.unwrap();
    println!("now: {}", *rx.borrow_and_update());

    drop(tx);
    println!("sender gone: {}", rx.changed().await.is_err());
}
```

```text
now: closed
sender gone: true
```

Значение `busy` получатель не увидел.

## Какой мьютекс

Защитник `std::sync::Mutex`, живущий через `await`, не даёт задаче быть `Send`:

```rust
use std::sync::{Arc, Mutex};

async fn save() {}

#[tokio::main]
async fn main() {
    let total = Arc::new(Mutex::new(0));
    let handle = tokio::spawn(async move {
        let mut guard = total.lock().unwrap();
        *guard += 450;
        save().await;
        println!("{guard}");
    });
    handle.await.unwrap();
}
```

```text
error: future cannot be sent between threads safely
   --> src/main.rs:8:18
    |
  8 |       let handle = tokio::spawn(async move {
    |  __________________^
  9 | |         let mut guard = total.lock().unwrap();
 10 | |         *guard += 450;
 11 | |         save().await;
 12 | |         println!("{guard}");
 13 | |     });
    | |______^ future created by async block is not `Send`
    |
    = help: within `{async block@src/main.rs:8:31: 8:41}`, the trait `Send` is not implemented for `std::sync::MutexGuard<'_, i32>`
note: future is not `Send` as this value is used across an await
   --> src/main.rs:11:16
    |
  9 |         let mut guard = total.lock().unwrap();
    |             --------- has type `std::sync::MutexGuard<'_, i32>` which is not `Send`
 10 |         *guard += 450;
 11 |         save().await;
    |                ^^^^^ await occurs here, with `mut guard` maybe used later
note: required by a bound in `tokio::spawn`
   --> ~/.cargo/registry/tokio-1.55.1\src\task\spawn.rs:176:21
    |
174 |     pub fn spawn<F>(future: F) -> JoinHandle<F::Output>
175 |     where
176 |         F: Future + Send + 'static,
    |                     ^^^^ required by this bound in `spawn`
```

Если замок нужен только на короткое изменение, берите стандартный мьютекс и освобождайте до `await`:

```rust
use std::sync::{Arc, Mutex};
use tokio::task::JoinSet;

#[tokio::main]
async fn main() {
    let total = Arc::new(Mutex::new(0));
    let mut set = JoinSet::new();
    for _ in 0..100 {
        let total = total.clone();
        set.spawn(async move {
            tokio::task::yield_now().await;
            *total.lock().unwrap() += 450; // the guard never crosses an await
        });
    }
    set.join_all().await;
    println!("{}", total.lock().unwrap());
}
```

```text
45000
```

`tokio::sync::Mutex` нужен, когда замок действительно должен удерживаться через `await`, например вокруг одного соединения. Он дороже.

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Многопоточность (Rust)](../../../rust/modules/12-concurrency/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)

## Источники

- [broadcast](https://docs.rs/tokio/1/tokio/sync/broadcast/)
- [watch](https://docs.rs/tokio/1/tokio/sync/watch/)
- [tokio::sync::Mutex](https://docs.rs/tokio/1/tokio/sync/struct.Mutex.html)
