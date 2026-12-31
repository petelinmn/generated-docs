---
title: "08 · Async in traits and closures: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 08 · Async in traits and closures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 07](../07-networking-and-io/basics.en.md), [traits](../../../rust/modules/08-traits-and-generics/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" has several suppliers: the prices of one lie in the warehouse, those of another in a foreign API. The rest of the code does not care who answers. A [trait](../../../rust/modules/08-traits-and-generics/basics.en.md) describes the common ability, but now the answer has to be waited for. By the end of the module the reader can:

- declare asynchronous methods in a trait;
- write functions that work with any implementation;
- keep different implementations in one list.

## Model: two kinds of contract

A **generic function** is a contract with a supplier known in advance: the compiler creates a separate version of the function for each. A **trait object** (`dyn`) is a contract "send anyone": the type is found out at run time, and everyone must fit one form.

An asynchronous method returns a [future](../01-futures-and-executor/basics.en.md), and every implementation has one of its own size: it stores different local variables. This does not bother the first contract, the second needs packaging of one size, a box on the heap.

```mermaid
flowchart TD
  T[trait Supplier: async fn price]
  T --> G["generic: quote::&lt;Local&gt;, quote::&lt;Remote&gt;"]
  T --> D["dyn Supplier: needs Box of a future"]
  G --> F1[future of its own size, no allocation]
  D --> F2["Pin&lt;Box&lt;dyn Future&gt;&gt;: one size, an allocation per call"]
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) and `cargo add async-trait`.

## An asynchronous method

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

Walkthrough:

- An ordinary `async fn` is written in the trait and in the implementations, no crates are needed.
- `quote` does not know whether the supplier waits for the network or answers at once.
- Calling `price` without `.await` does nothing: it is a future, as with any `async fn`.

## A list of different suppliers

An attempt to put them into one vector does not build:

```rust
trait Supplier {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct Local;

impl Supplier for Local {
    async fn price(&self, _tea: &str) -> Option<u32> {
        Some(450)
    }
}

#[tokio::main]
async fn main() {
    let suppliers: Vec<Box<dyn Supplier>> = vec![Box::new(Local)];
    println!("{}", suppliers.len());
}
```

```text
error[E0038]: the trait `Supplier` is not dyn compatible
  --> src/main.rs:15:32
   |
15 |     let suppliers: Vec<Box<dyn Supplier>> = vec![Box::new(Local)];
   |                                ^^^^^^^^ `Supplier` is not dyn compatible
   |
note: for a trait to be dyn compatible it needs to allow building a vtable
      for more information, visit <https://doc.rust-lang.org/reference/items/traits.html#dyn-compatibility>
  --> src/main.rs:2:14
   |
 1 | trait Supplier {
   |       -------- this trait is not dyn compatible...
 2 |     async fn price(&self, tea: &str) -> Option<u32>;
   |              ^^^^^ ...because method `price` is `async`
   = help: consider moving `price` to another trait
   = help: only type `Local` implements `Supplier`; consider using it directly instead.
```

The compiler says the trait is not `dyn` compatible and points at `price`. The reason is the unknown size of the future. The **`async-trait`** crate rewrites the method so that it returns a packed future:

```rust
use async_trait::async_trait;

#[async_trait]
trait Supplier: Send + Sync {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct Local;
struct Remote(u32);

#[async_trait]
impl Supplier for Local {
    async fn price(&self, tea: &str) -> Option<u32> {
        (tea == "sencha").then_some(450)
    }
}

#[async_trait]
impl Supplier for Remote {
    async fn price(&self, _tea: &str) -> Option<u32> {
        Some(self.0)
    }
}

#[tokio::main]
async fn main() {
    let suppliers: Vec<Box<dyn Supplier>> = vec![Box::new(Local), Box::new(Remote(480))];
    for tea in ["sencha", "assam"] {
        let mut best = None;
        for supplier in &suppliers {
            let price = supplier.price(tea).await;
            best = best.into_iter().chain(price).min();
        }
        println!("{tea}: {best:?}");
    }
}
```

```text
sencha: Some(450)
assam: Some(480)
```

Walkthrough:

- The attribute is put on the trait and on **every** implementation.
- `Send + Sync` on the trait lets suppliers be passed between threads.
- The price is a memory allocation per call. Next to a network request it is unnoticeable.

## When to use

| Criterion | an `async fn` in a trait | `async-trait` | an enum |
|---|---|---|---|
| different types in one list | no | yes | yes |
| memory allocation | no | per call | no |
| new implementations from outside | yes | yes | no |
| complexity of types | a parameter in signatures | `Box<dyn …>` | `match` |

If there are two or three variants and all are yours, an enum with a `price` method is the simplest. In C# and Go the question does not arise: there the result of waiting always lies on the heap.

## Try it yourself

<details>
<summary>Remove `#[async_trait]` from one implementation. What does the compiler say?</summary>


The lifetimes in the method signature do not match the declaration: the attribute changes the real signature, so it is needed on both sides.


</details>

<details>
<summary>Add a supplier that always answers `None`. Does the best price change?</summary>


No: `None` adds no price to the chain, the minimum is taken over the others.


</details>

## Beginner mistakes

- ❌ `async-trait` everywhere out of habit → ✅ it is needed only for `dyn`.
- ❌ Blocking code in a trait's `async fn` → ✅ `spawn_blocking` in the implementation.
- ❌ A trait for the sake of one implementation → ✅ an ordinary struct.

## Summary

- An `async fn` in a trait is supported by the language.
- Generic code works without packing.
- For `dyn` the future is put into a `Box`.
- The choice depends on whether implementations are known at compile time.

**Next:** how to check code with waiting and time in it: [module 09](../09-testing-async/overview.en.md).

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Traits and generics (Rust)](../../../rust/modules/08-traits-and-generics/overview.en.md)
- [State and configuration (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)

## Sources

- [Async fn in traits](https://blog.rust-lang.org/2023/12/21/async-fn-rpit-in-traits/)
- [async-trait](https://docs.rs/async-trait/latest/async_trait/)
