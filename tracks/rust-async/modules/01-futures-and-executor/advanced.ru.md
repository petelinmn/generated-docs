---
title: "01 · Future и исполнитель: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# 01 · Future и исполнитель: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## async fn — конечный автомат

Компилятор превращает функцию в тип-перечисление состояний: по одному на каждый `await`. Переменные, нужные после `await`, становятся полями этого типа. Поэтому размер будущего зависит от того, что переживает `await`:

```rust
async fn pause() {}

async fn small() {
    let id = 1u64;
    pause().await;
    println!("{id}");
}

async fn large() {
    let buffer = [0u8; 4096];
    pause().await;
    println!("{}", buffer.len() + buffer[0] as usize);
}

async fn short_lived() {
    let length = {
        let buffer = [0u8; 4096];
        buffer.len() + buffer[0] as usize
    };
    pause().await;
    println!("{length}");
}

fn main() {
    println!("small: {}", size_of_val(&small()) < 64);
    println!("large: {}", size_of_val(&large()) >= 4096);
    println!("short_lived: {}", size_of_val(&short_lived()) < 64);
}
```

```text
small: true
large: true
short_lived: true
```

`large` несёт буфер внутри себя, а `short_lived` освободил его до `await`. Крупные данные, живущие через `await`, держите в `Vec` или `Box`.

## Несколько будущих на одном потоке

Исполнитель по очереди опрашивает всех, кто не готов:

```rust
use std::future::Future;
use std::pin::Pin;
use std::task::{Context, Poll, Waker};

struct Steps {
    name: &'static str,
    left: u32,
}

impl Future for Steps {
    type Output = ();

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<()> {
        println!("{}: {} left", self.name, self.left);
        if self.left == 0 {
            return Poll::Ready(());
        }
        self.left -= 1;
        cx.waker().wake_by_ref();
        Poll::Pending
    }
}

fn main() {
    let mut tasks = vec![Steps { name: "a", left: 2 }, Steps { name: "b", left: 1 }];
    let mut cx = Context::from_waker(Waker::noop());
    while !tasks.is_empty() {
        tasks.retain_mut(|task| Pin::new(task).poll(&mut cx).is_pending());
    }
}
```

```text
a: 2 left
b: 1 left
a: 1 left
b: 0 left
a: 0 left
```

Это кооперативная многозадачность: переключение возможно только там, где будущее вернуло управление. Этот исполнитель опрашивает всех по кругу; настоящий опрашивает только разбуженные задачи.

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Async и Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [Async/await, Rust Reference](https://doc.rust-lang.org/reference/expressions/await-expr.html)
- [std::pin](https://doc.rust-lang.org/std/pin/)
