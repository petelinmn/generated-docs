---
title: "01 · Future и исполнитель"
lang: ru
track: rust-async
kind: module
doc: overview
slug: 01-futures-and-executor
part: 1
levels: [1, 2, 3, 4]
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# 01 · Future и исполнитель

🌐 **Русский** · [English](overview.en.md)

> Будущее (future) в Rust — это значение с методом `poll`. Оно ничего не делает само: его продвигает исполнитель, а о готовности сообщает `Waker`.

## Коротко

Модуль строит маленький исполнитель на стандартной библиотеке и объясняет, во что компилируется `async fn`.

## Ключевые идеи

- Вызов `async fn` только создаёт значение.
- `poll` возвращает `Ready` или `Pending` и не блокирует поток.
- Вернув `Pending`, будущее обязано позаботиться о вызове `wake`.
- `async fn` — конечный автомат, хранящий переменные между `await`.
- Исполнитель и таймеры не входят в язык.

## Минимальный пример

```rust
use std::future::Future;
use std::pin::pin;
use std::task::{Context, Poll, Waker};

async fn brew(tea: &str) -> String {
    println!("brewing {tea}");
    format!("cup of {tea}")
}

fn main() {
    let future = brew("sencha");
    println!("future created");

    let mut future = pin!(future);
    let mut cx = Context::from_waker(Waker::noop());
    match future.as_mut().poll(&mut cx) {
        Poll::Ready(cup) => println!("ready: {cup}"),
        Poll::Pending => println!("pending"),
    }
}
```

```text
future created
brewing sencha
ready: cup of sencha
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| много операций ожидания ввода-вывода | async |
| тяжёлые вычисления | потоки или `rayon` |
| простая утилита с одним запросом | синхронный код |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ленивость, `poll`, `Waker`, свой `block_on` |
| [2. Продвинутая теория](advanced.ru.md) | состояния `async fn`, размер будущего, `join` |
| [3. Экспертная теория](expert.ru.md) | контракт `poll`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 01-futures-and-executor level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 01-futures-and-executor level 6` |

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Async и Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [08 · Интерфейсы ОС (Rust systems)](../../../rust-systems/modules/08-os-interfaces/overview.ru.md)
- [08 · Async и Embassy (Rust embedded)](../../../rust-embedded/modules/08-embassy/overview.ru.md)
