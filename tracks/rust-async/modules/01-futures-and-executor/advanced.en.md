---
title: "01 · Futures and the executor: advanced"
lang: en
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

# 01 · Futures and the executor: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## An async fn is a state machine

The compiler turns the function into an enum-like type of states, one per `await`. Variables needed after an `await` become fields of that type. So the size of a future depends on what survives an `await`:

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

`large` carries the buffer inside, while `short_lived` released it before the `await`. Keep large data living across `await` in a `Vec` or `Box`.

## Several futures on one thread

The executor polls those that are not ready in turn:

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

This is cooperative multitasking: switching is possible only where a future returns control. This executor polls everyone in a circle; a real one polls only woken tasks.

## Related materials

- [Runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Async and Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [Async/await, Rust Reference](https://doc.rust-lang.org/reference/expressions/await-expr.html)
- [std::pin](https://doc.rust-lang.org/std/pin/)
