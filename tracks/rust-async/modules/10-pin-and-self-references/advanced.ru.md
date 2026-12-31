---
title: "10 · Pin и самоссылки: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin и самоссылки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Обёртка над будущим

Своё будущее обычно хранит чужое и что-то добавляет: счётчик, замер, предел. `poll` получает `Pin<&mut Self>`, а для вложенного нужен `Pin<&mut F>`. Переход от закреплённой структуры к её полю называют **проекцией** (projection). `pin-project-lite` создаёт её без `unsafe`:

```rust
use pin_project_lite::pin_project;
use std::future::Future;
use std::pin::Pin;
use std::task::{Context, Poll};
use std::time::{Duration, Instant};

pin_project! {
    struct Timed<F> {
        #[pin]
        inner: F,          // may refer to itself: stays pinned
        polls: u32,        // plain data
        started: Option<Instant>,
    }
}

impl<F: Future> Future for Timed<F> {
    type Output = (F::Output, u32, Duration);

    fn poll(self: Pin<&mut Self>, context: &mut Context<'_>) -> Poll<Self::Output> {
        let this = self.project();
        let started = *this.started.get_or_insert_with(Instant::now);
        *this.polls += 1; // &mut u32
        match this.inner.poll(context) {
            // Pin<&mut F>
            Poll::Ready(value) => Poll::Ready((value, *this.polls, started.elapsed())),
            Poll::Pending => Poll::Pending,
        }
    }
}

fn timed<F: Future>(inner: F) -> Timed<F> {
    Timed { inner, polls: 0, started: None }
}

#[tokio::main]
async fn main() {
    let (drink, polls, spent) = timed(async {
        tokio::time::sleep(Duration::from_millis(30)).await;
        "tea"
    })
    .await;
    println!("{drink}: {polls} polls, at least 30 ms: {}", spent >= Duration::from_millis(30));
}
```

```text
tea: 2 polls, at least 30 ms: true
```

Разбор:

- Поле с `#[pin]` в проекции становится `Pin<&mut F>`, остальные — обычными `&mut`.
- `polls` равен двум: первый опрос завёл таймер, второй случился после пробуждения.
- Возвращая `Pending`, мы ничего не будим сами: об этом позаботилось вложенное будущее, получив тот же `context`.

## Обёртка попроще

Если выделение памяти не важно, поле делают `Pin<Box<…>>`:

```rust
use std::future::Future;
use std::pin::Pin;
use std::task::{Context, Poll};

struct Named<T> {
    name: &'static str,
    inner: Pin<Box<dyn Future<Output = T> + Send>>, // Unpin, so Named is Unpin
}

impl<T> Future for Named<T> {
    type Output = T;

    fn poll(mut self: Pin<&mut Self>, context: &mut Context<'_>) -> Poll<T> {
        let result = self.inner.as_mut().poll(context);
        if result.is_ready() {
            println!("{} finished", self.name);
        }
        result
    }
}

#[tokio::main]
async fn main() {
    let task = Named { name: "brewing", inner: Box::pin(async { 7 }) };
    println!("{}", task.await);
}
```

```text
brewing finished
7
```

Тогда вся структура `Unpin`, и к полям обращаются как обычно. Так же хранят будущее в долгоживущей структуре рядом с другими данными.

| | `pin-project-lite` | `Pin<Box<dyn Future>>` |
|---|---|---|
| выделение | нет | одно |
| тип в сигнатурах | обобщённый | один |
| где уместно | библиотеки, middleware | прикладной код |

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [unsafe и FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Времена жизни (Rust)](../../../rust/modules/09-lifetimes/overview.ru.md)

## Источники

- [pin-project-lite](https://docs.rs/pin-project-lite/0.2/pin_project_lite/)
- [std::pin: projections](https://doc.rust-lang.org/std/pin/index.html#projections-and-structural-pinning)
