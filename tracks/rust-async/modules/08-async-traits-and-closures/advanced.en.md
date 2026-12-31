---
title: "08 · Async in traits and closures: advanced"
lang: en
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

# 08 · Async in traits and closures: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## The `Send` bound

[`tokio::spawn`](../02-runtime-and-tasks/basics.en.md) may move a task to another thread and demands `Send` from the future. But a trait with an `async fn` promises nothing about the future:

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

The supplier itself is `Send`, the future from `price` is unknown. The promise is written in the trait explicitly:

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

`async fn` is a shorthand for `fn … -> impl Future`. The expanded form lets you add `+ Send`, while the implementation is still written as an `async fn`: the compiler checks that its future is really `Send`. That is why the compiler warns about a public trait (`async_fn_in_trait`): the decision is needed in advance, a later bound breaks foreign implementations.

## Asynchronous closures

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

Walkthrough:

- `async |attempt| { … }` creates a closure whose call returns a future.
- That future **borrows** `log`. The former notation `|attempt| async move { … }` could not: the data had to be cloned or an `Arc<Mutex<…>>` used.
- `AsyncFnMut(u32) -> Result<T, E>` is the bound of the parameter. There are also `AsyncFn` (does not change the environment) and `AsyncFnOnce` (called once).

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Traits and generics (Rust)](../../../rust/modules/08-traits-and-generics/overview.en.md)
- [State and configuration (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)

## Sources

- [Lint async_fn_in_trait](https://doc.rust-lang.org/rustc/lints/listing/warn-by-default.html#async-fn-in-trait)
- [AsyncFnMut](https://doc.rust-lang.org/std/ops/trait.AsyncFnMut.html)
- [Async closures, Rust 1.85](https://blog.rust-lang.org/2025/02/20/Rust-1.85.0/#async-closures)
