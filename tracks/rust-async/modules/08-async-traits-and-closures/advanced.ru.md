---
title: "08 · Async в трейтах и замыканиях: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 08 · Async в трейтах и замыканиях: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Граница `Send`

[`tokio::spawn`](../02-runtime-and-tasks/basics.ru.md) может перенести задачу в другой поток и требует `Send` от будущего. Но трейт с `async fn` ничего о будущем не обещает:

```rust
trait Supplier {
    async fn price(&self, tea: &str) -> u32;
}

fn ask_in_background<S: Supplier + Send + Sync + 'static>(supplier: S) {
    tokio::spawn(async move {
        println!("{}", supplier.price("sencha").await);
    });
}

fn main() {}
```

```text
error: future cannot be sent between threads safely
   --> src/main.rs:6:5
    |
  6 | /     tokio::spawn(async move {
  7 | |         println!("{}", supplier.price("sencha").await);
  8 | |     });
    | |______^ future created by async block is not `Send`
    |
    = help: within `{async block@src/main.rs:6:18: 6:28}`, the trait `Send` is not implemented for `impl Future<Output = u32>`
note: future is not `Send` as it awaits another future which is not `Send`
   --> src/main.rs:7:24
    |
```

Сам поставщик `Send`, а будущее из `price` — неизвестно. Обещание записывают в трейте явно:

```rust
use std::future::Future;

trait Supplier: Send + Sync + 'static {
    fn price(&self, tea: &str) -> impl Future<Output = u32> + Send;
}

struct Local;

impl Supplier for Local {
    async fn price(&self, tea: &str) -> u32 {
        tea.len() as u32 * 75
    }
}

fn ask_in_background<S: Supplier>(supplier: S) -> tokio::task::JoinHandle<u32> {
    tokio::spawn(async move { supplier.price("sencha").await })
}

#[tokio::main]
async fn main() {
    println!("{}", ask_in_background(Local).await.unwrap());
}
```

```text
450
```

`async fn` — сокращение для `fn … -> impl Future`. Развёрнутая запись позволяет добавить `+ Send`, а реализация по-прежнему пишется как `async fn`: компилятор проверит, что её будущее действительно `Send`. Поэтому для публичного трейта компилятор предупреждает (`async_fn_in_trait`): решить нужно заранее, позже граница сломает чужие реализации.

## Асинхронные замыкания

```rust
async fn retry<T, E>(attempts: u32, mut action: impl AsyncFnMut(u32) -> Result<T, E>) -> Result<T, E> {
    let mut attempt = 1;
    loop {
        match action(attempt).await {
            Err(_) if attempt < attempts => attempt += 1,
            result => return result,
        }
    }
}

#[tokio::main]
async fn main() {
    let mut log = Vec::new();
    let result = retry(3, async |attempt| {
        tokio::task::yield_now().await;
        log.push(attempt); // borrows a local variable
        if attempt < 3 { Err("busy") } else { Ok("tea") }
    })
    .await;
    println!("{result:?}, attempts {log:?}");
}
```

```text
Ok("tea"), attempts [1, 2, 3]
```

Разбор:

- `async |attempt| { … }` создаёт замыкание, вызов которого возвращает будущее.
- Это будущее **заимствует** `log`. Прежняя запись `|attempt| async move { … }` так не умела: пришлось бы клонировать данные или брать `Arc<Mutex<…>>`.
- `AsyncFnMut(u32) -> Result<T, E>` — граница для параметра. Есть также `AsyncFn` (не меняет окружение) и `AsyncFnOnce` (вызывается раз).

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Трейты и обобщения (Rust)](../../../rust/modules/08-traits-and-generics/overview.ru.md)
- [Состояние и конфигурация (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)

## Источники

- [Lint async_fn_in_trait](https://doc.rust-lang.org/rustc/lints/listing/warn-by-default.html#async-fn-in-trait)
- [AsyncFnMut](https://doc.rust-lang.org/std/ops/trait.AsyncFnMut.html)
- [Async closures, Rust 1.85](https://blog.rust-lang.org/2025/02/20/Rust-1.85.0/#async-closures)
