---
title: "10 · Pin и самоссылки"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 10-pin-and-self-references
part: 3
levels: [1, 2, 3, 4]
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin и самоссылки

🌐 **Русский** · [English](overview.en.md)

> Будущее может хранить ссылку на собственное поле. Перемещение сделало бы её висячей, поэтому перед опросом будущее закрепляют: `Pin` обещает, что оно больше не сдвинется.

## Коротко

Модуль объясняет, откуда берутся самоссылки, что гарантирует `Pin` и как писать собственные будущие.

## Ключевые идеи

- Перемещение в Rust — побайтовое копирование на новый адрес.
- `async`-блок, взявший ссылку на свою переменную, ссылается сам на себя.
- `Pin<P>` запрещает получить `&mut T`, через который значение можно передвинуть.
- `Unpin` — признак типов, которым перемещение не вредит; таких большинство.
- `pin!` закрепляет на стеке, `Box::pin` — в куче.

## Минимальный пример

```rust
use std::future::Future;
use std::pin::pin;
use std::task::{Context, Poll, Waker};

async fn brew() -> &'static str {
    let cup = [1, 2, 3];
    let last = &cup[2]; // a reference into the future itself
    tokio::task::yield_now().await;
    if *last == 3 { "tea" } else { "broken cup" }
}

#[tokio::main]
async fn main() {
    let mut future = pin!(brew()); // on the stack
    let mut context = Context::from_waker(Waker::noop());
    let mut polls = 0;
    let drink = loop {
        polls += 1;
        if let Poll::Ready(drink) = future.as_mut().poll(&mut context) {
            break drink;
        }
    };
    println!("{drink} after {polls} polls");

    let boxed = Box::pin(brew()); // on the heap: can be stored and returned
    let mut queue = vec![boxed, Box::pin(brew())];
    println!("{} {}", queue.pop().unwrap().await, queue.pop().unwrap().await);
}
```

```text
tea after 2 polls
tea tea
```

## Когда использовать и когда нет

| Ситуация | Что делать |
|---|---|
| обычный `.await` | ничего: компилятор закрепляет сам |
| будущее в цикле `select!` | `tokio::pin!` |
| будущее в поле или коллекции | `Box::pin` |
| своя обёртка без выделения памяти | `pin-project-lite` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | почему будущее нельзя перемещать, `Pin`, `pin!`, `Box::pin` |
| [2. Продвинутая теория](advanced.ru.md) | своё будущее-обёртка, проекции, `pin-project-lite` |
| [3. Экспертная теория](expert.ru.md) | точный контракт, `PhantomPinned`, `Drop`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 10-pin-and-self-references level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 10-pin-and-self-references level 6` |

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [unsafe и FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Времена жизни (Rust)](../../../rust/modules/09-lifetimes/overview.ru.md)
