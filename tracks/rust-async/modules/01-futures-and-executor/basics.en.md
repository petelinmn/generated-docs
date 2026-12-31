---
title: "01 · Futures and the executor: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# 01 · Futures and the executor: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async in the Rust track](../../../rust/modules/13-async-and-tokio/basics.en.md), [traits](../../../rust/modules/08-traits-and-generics/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" service accepts orders and waits for answers from the warehouse and the delivery service. Thousands of orders can be waiting at once without a thread for each. To understand why code "does not run", "hangs" or does not compile, you need to know what happens under `async`/`.await`. By the end of the module the reader can:

- explain when the body of an `async fn` runs;
- implement `Future` by hand;
- write a minimal executor.

## Model: an order with a number

A cashier does not stand by the kettle. They take the order, and someone calls them when the tea is ready. Rust has three roles:

- A **future** is an unfinished computation that remembers where it stopped.
- An **executor** calls `poll` and decides when to do it.
- A **Waker** is the call: it tells the executor that polling again is worthwhile.

```mermaid
sequenceDiagram
  participant E as executor
  participant F as future
  participant X as event source
  E->>F: poll
  F->>X: keep the waker
  F-->>E: Pending
  X->>E: wake
  E->>F: poll
  F-->>E: Ready(value)
```

## A future is lazy

Save the program into `src/main.rs` and run `cargo run`. No external crates are needed.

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

Walkthrough:

- After calling `brew`, `brewing sencha` is not printed: the body has not started.
- It ran inside `poll`. There is nothing to wait for, so the answer is `Ready` at once.
- `pin!` fixes the future in place: `poll` requires `Pin<&mut Self>`. Why is in [module 10](../10-pin-and-self-references/overview.en.md).
- `Waker::noop()` is a waker that does nothing.

The difference from C# and JavaScript: there, calling an asynchronous function starts the work immediately.

## Your own Future and executor

Now the result does not appear at once: the "delivery" reports from another thread.

```rust
use std::future::Future;
use std::pin::{Pin, pin};
use std::sync::Arc;
use std::task::{Context, Poll, Wake, Waker};
use std::thread::{self, Thread};
use std::time::Duration;

/// Ready on the second poll; a helper thread plays the role of the outside event.
struct Delivery {
    started: bool,
}

impl Future for Delivery {
    type Output = &'static str;

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<Self::Output> {
        if self.started {
            println!("poll: delivered");
            return Poll::Ready("sencha");
        }
        self.started = true;
        println!("poll: not yet");
        let waker = cx.waker().clone();
        thread::spawn(move || {
            thread::sleep(Duration::from_millis(50));
            println!("event: calling wake");
            waker.wake();
        });
        Poll::Pending
    }
}

struct Unpark(Thread);

impl Wake for Unpark {
    fn wake(self: Arc<Self>) {
        self.0.unpark();
    }
}

fn block_on<F: Future>(future: F) -> F::Output {
    let mut future = pin!(future);
    let waker = Waker::from(Arc::new(Unpark(thread::current())));
    let mut cx = Context::from_waker(&waker);
    loop {
        match future.as_mut().poll(&mut cx) {
            Poll::Ready(value) => return value,
            Poll::Pending => thread::park(),
        }
    }
}

fn main() {
    let tea = block_on(async {
        println!("order placed");
        let tea = Delivery { started: false }.await;
        println!("got {tea}");
        tea
    });
    println!("result: {tea}");
}
```

```text
order placed
poll: not yet
event: calling wake
poll: delivered
got sencha
result: sencha
```

Line by line:

1. `order placed`: the first `poll` of the outer block started running it.
2. `poll: not yet`: `.await` polled `Delivery`, which kept the `Waker` and returned `Pending`.
3. `block_on` put the thread to sleep with `park()`: the processor is free.
4. `event: calling wake`: the event woke the thread.
5. `poll: delivered` and `got sencha`: execution continued **from the `await`**, and `order placed` was not repeated.

`Delivery` waits for one event. Real libraries do not use a thread per operation: they register the `Waker` with a single notification mechanism of the operating system.

## When to use

| Criterion | async | Threads |
|---|---|---|
| thousands of waiting operations | cheap | stack memory for each |
| computation | blocks the executor | fits |
| needs an executor library | yes | no |
| compiler error messages | harder | simpler |

The same in other languages: [C#](../../../csharp/modules/10-async-await/overview.en.md), [Python](../../../python/modules/14-asyncio/overview.en.md).

## Try it yourself

<details>
<summary>Remove the `waker.wake()` call from `Delivery::poll`. What happens?</summary>


The program hangs after `event: calling wake`: the executor sleeps and nobody wakes it. A typical bug of hand-written implementations.


</details>

<details>
<summary>Remove `.await` after `Delivery { started: false }`. What changes?</summary>


`Delivery` is never polled. The code does not compile, because `got {tea}` would print the `Delivery` value, which does not implement `Display`.


</details>

## Beginner mistakes

- ❌ Calling an `async fn` without `.await` → ✅ the compiler warns: `unused implementer of Future`.
- ❌ `thread::sleep` inside `async` → ✅ the executor's asynchronous timer.
- ❌ Expecting a future to start in the background by itself → ✅ that is what `spawn` is for ([module 02](../02-runtime-and-tasks/overview.en.md)).

## Summary

- A future is lazy.
- `poll` moves the work, the `Waker` asks for another poll.
- An executor is ordinary code.
- `Pending` without a later `wake` means a hang.

**Next:** a real executor with tasks and timers: [module 02](../02-runtime-and-tasks/overview.en.md).

## Related materials

- [Runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Async and Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [std::future::Future](https://doc.rust-lang.org/std/future/trait.Future.html)
- [std::task::Waker](https://doc.rust-lang.org/std/task/struct.Waker.html)
- [Async Book](https://rust-lang.github.io/async-book/)
