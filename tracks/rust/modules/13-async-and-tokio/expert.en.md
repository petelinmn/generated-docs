---
title: "13 · Async and Tokio: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-08
---

# 13 · Async and Tokio: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). How futures work, Send, traits and pitfalls.

## The Future trait

`Future` has a single method, `poll`, returning `Ready(value)` or `Pending`. Having returned `Pending`, a future must make sure the `Waker` is woken when polling again makes sense. Here is a hand-driven executor, without Tokio:

```rust
use std::pin::Pin;
use std::task::{Context, Poll, Waker};

struct Countdown(u32);

impl Future for Countdown {
    type Output = &'static str;

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<Self::Output> {
        if self.0 == 0 {
            return Poll::Ready("done");
        }
        self.0 -= 1;
        cx.waker().wake_by_ref(); // asks to be polled again
        Poll::Pending
    }
}

async fn twice() -> String {
    let a = Countdown(1).await;
    let b = Countdown(2).await;
    format!("{a} {b}")
}

fn main() {
    let mut future = std::pin::pin!(twice());
    let mut cx = Context::from_waker(Waker::noop());
    for attempt in 1.. {
        match future.as_mut().poll(&mut cx) {
            Poll::Pending => println!("poll {attempt}: pending"),
            Poll::Ready(value) => {
                println!("poll {attempt}: {value}");
                break;
            }
        }
    }
}
```

```text
poll 1: pending
poll 2: pending
poll 3: pending
poll 4: done done
```

## The state machine and its size

The compiler turns an `async fn` into an enum of states, one per `.await` point.

```rust
async fn nothing() {}

async fn small() -> u8 {
    nothing().await;
    1
}

async fn big() -> u8 {
    let buffer = [1u8; 1024];
    nothing().await;
    buffer[0] // alive across the await, so it is stored in the future
}

fn main() {
    println!("small: {}", size_of_val(&small()) < 16);
    println!("big:   {}", size_of_val(&big()) >= 1024);
}
```

```text
small: true
big:   true
```

Such a machine may reference itself, so `poll` takes `Pin<&mut Self>`: once polled it must not move. A recursive `async fn` needs indirection, for example `Box::pin`.

## Send futures

`tokio::spawn` requires `Send + 'static`. A future is `Send` only if everything alive across `.await` is.

`src/main.rs`:

```rust
use std::rc::Rc;

#[tokio::main]
async fn main() {
    tokio::spawn(async {
        let value = Rc::new(1);
        tokio::task::yield_now().await; // `value` lives across this point
        println!("{value}");
    });
}
```

```console
$ cargo build -q
error: future cannot be sent between threads safely
    |
  5 | /     tokio::spawn(async {
  6 | |         let value = Rc::new(1);
  7 | |         tokio::task::yield_now().await; // `value` lives across this point
  8 | |         println!("{value}");
  9 | |     });
    | |______^ future created by async block is not `Send`
    |
    = help: within `{async block@src\main.rs:5:18: 5:23}`, the trait `Send` is not implemented for `Rc<i32>`
note: future is not `Send` as this value is used across an await
    |
  6 |         let value = Rc::new(1);
    |             ----- has type `Rc<i32>` which is not `Send`
  7 |         tokio::task::yield_now().await; // `value` lives across this point
    |                                  ^^^^^ await occurs here, with `value` maybe used later
note: required by a bound in `tokio::spawn`
    |
174 |     pub fn spawn<F>(future: F) -> JoinHandle<F::Output>
175 |     where
176 |         F: Future + Send + 'static,
    |                     ^^^^ required by this bound in `spawn`

error: could not compile `learn` (bin "learn") due to 1 previous error
```

Let the value go out of scope before the `.await`, or replace `Rc` with `Arc`.

## async in traits and closures

`src/main.rs`:

```rust
trait Store {
    async fn load(&self, id: u32) -> String;
}

struct Memory;

impl Store for Memory {
    async fn load(&self, id: u32) -> String {
        format!("item {id}")
    }
}

async fn show(store: &impl Store) {
    println!("{}", store.load(5).await);
}

#[tokio::main]
async fn main() {
    show(&Memory).await;

    let double = async |x: u32| x * 2; // an async closure
    println!("{}", double(21).await);
}
```

```console
$ cargo run -q
item 5
42
```

`async fn` in traits is stable since Rust 1.75, async closures since 1.85. Limits: such a trait cannot be used as `dyn Trait`, and a `Send` requirement on the returned future cannot be written in an `async fn` signature.

> ⚠️ Check: The version numbers and limits come from the release notes and the Reference; the limits were not run here.

## Tokio reference

| Tool | Purpose |
|---|---|
| `spawn`, `spawn_blocking` | a task; blocking work on a separate pool |
| `join!`, `try_join!` | wait for all; `try_join!` returns at the first error |
| `select!` | wait for the first |
| `JoinSet` | a set of tasks; dropping it aborts them |
| `time::{sleep, timeout, interval}` | time |
| `sync::{mpsc, oneshot, broadcast, watch}` | channels |
| `sync::{Mutex, RwLock, Semaphore, Notify}` | synchronization |
| `task::yield_now` | yield to the executor |

`#[tokio::main]` builds a multi-threaded runtime by default; `flavor = "current_thread"` runs everything on one thread.

## Pitfalls

- A forgotten `.await`: the compiler only warns, and the work does not happen.
- `.await` in a loop runs the operations one at a time.
- A `std::sync::Mutex` guard held across `.await` can stall the runtime.
- `abort` takes effect at the next await point; it cannot stop a task that never awaits, or a `spawn_blocking` that already started.
- Returning from `main` shuts the runtime down along with unfinished tasks.
- An unbounded `spawn` per request gives no backpressure: limit with a semaphore or a channel.
- Futures share one trait across runtimes, but Tokio timers and sockets need a Tokio runtime.

> ⚠️ Check: These points come from the Tokio documentation; they were not run here.

## Interview questions

<details><summary>1. What does calling an `async fn` without `.await` do?</summary>

It only creates a future.

→ [basics](basics.en.md#a-future-is-lazy)

</details>

<details><summary>2. How does `join!` differ from two `.await`s in a row?</summary>

It runs them concurrently.

→ [basics](basics.en.md#sequential-and-concurrent)

</details>

<details><summary>3. How does `spawn` differ from `join!`?</summary>

It creates a separate task.

→ [basics](basics.en.md#tasks)

</details>

<details><summary>4. How does cancellation happen?</summary>

The future is dropped.

→ [advanced](advanced.en.md#cancellation-by-dropping)

</details>

<details><summary>5. What is cancel safety?</summary>

Dropping loses no data.

→ [advanced](advanced.en.md#select)

</details>

<details><summary>6. What does dropping a `JoinHandle` do?</summary>

Detaches the task.

→ [advanced](advanced.en.md#abort-and-detaching)

</details>

<details><summary>7. Why is `thread::sleep` harmful?</summary>

It occupies the executor thread.

→ [advanced](advanced.en.md#blocking-code)

</details>

<details><summary>8. What does `poll` return?</summary>

`Ready` or `Pending`.

→ [expert](expert.en.md#the-future-trait)

</details>

<details><summary>9. Why `Pin`?</summary>

The state machine may reference itself.

→ [expert](expert.en.md#the-state-machine-and-its-size)

</details>

<details><summary>10. When is a future not `Send`?</summary>

A non-`Send` value lives across `.await`.

→ [expert](expert.en.md#send-futures)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [12 · Concurrency](../../modules/12-concurrency/overview.en.md)
- [10 · Closures and iterators](../../modules/10-closures-and-iterators/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [Python asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Go synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)

## Sources

- [The Book: async and await](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [Async Book](https://rust-lang.github.io/async-book/)
- [std::future::Future](https://doc.rust-lang.org/std/future/trait.Future.html)
- [Tokio tutorial](https://tokio.rs/tokio/tutorial)
- [tokio::select!](https://docs.rs/tokio/latest/tokio/macro.select.html)
- [Tokio: graceful shutdown](https://tokio.rs/tokio/topics/shutdown)
