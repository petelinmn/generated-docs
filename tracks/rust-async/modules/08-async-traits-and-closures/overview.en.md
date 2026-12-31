---
title: "08 · Async in traits and closures"
lang: en
track: rust-async
kind: module
doc: overview
slug: 08-async-traits-and-closures
part: 2
levels: [1, 2, 3, 4]
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 08 · Async in traits and closures

🌐 [Русский](overview.ru.md) · **English**

> An `async fn` in a trait works directly for generic code. `dyn` and running on another thread need extra tools.

## In short

The module covers asynchronous trait methods, trait objects, the `Send` bound and asynchronous closures.

## Key ideas

- An `async fn` in a trait is a method returning an unnamed future.
- Every implementation returns a future of its own type and size, so it is incompatible with `dyn`.
- `async-trait` packs the future into a `Box` and opens the way to `dyn`.
- For `tokio::spawn` the trait must promise `Send`.
- `async |x| …` and `AsyncFn` let a closure borrow its environment.

## Minimal example

```rust
trait Supplier {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct Local;
struct Remote {
    delivery: u32,
}

impl Supplier for Local {
    async fn price(&self, tea: &str) -> Option<u32> {
        (tea == "sencha").then_some(450)
    }
}

impl Supplier for Remote {
    async fn price(&self, tea: &str) -> Option<u32> {
        tokio::time::sleep(std::time::Duration::from_millis(5)).await;
        Some(tea.len() as u32 * 50 + self.delivery)
    }
}

async fn quote<S: Supplier>(supplier: &S, tea: &str) -> String {
    match supplier.price(tea).await {
        Some(price) => format!("{tea}: {price}"),
        None => format!("{tea}: not sold here"),
    }
}

#[tokio::main]
async fn main() {
    println!("{}", quote(&Local, "assam").await);
    println!("{}", quote(&Remote { delivery: 100 }, "assam").await);
}
```

```text
assam: not sold here
assam: 350
```

## When to use it and when not

| Situation | Tool |
|---|---|
| the implementation is known at compile time | an `async fn` in a trait |
| a list of different implementations, plugins | `async-trait` |
| a library trait for multithreaded code | `-> impl Future + Send` |
| an action is passed to a function | `AsyncFn` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `async fn` in a trait, generic code, `dyn` and `async-trait` |
| [2. Advanced](advanced.en.md) | the `Send` bound, async closures, `AsyncFn` |
| [3. Expert](expert.en.md) | what an `async fn` becomes, `dyn` compatibility, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 08-async-traits-and-closures level 5` |
| 6. Tests | not created yet — `/learn rust-async 08-async-traits-and-closures level 6` |

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Traits and generics (Rust)](../../../rust/modules/08-traits-and-generics/overview.en.md)
- [State and configuration (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)
