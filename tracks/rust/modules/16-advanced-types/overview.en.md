---
title: "16 · Advanced type system"
lang: en
track: rust
kind: module
doc: overview
slug: 16-advanced-types
part: 3
levels: [1, 2, 3, 4]
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 16 · Advanced type system

🌐 [Русский](overview.ru.md) · **English**

> Rust's type system lets you move domain rules to compile time: a wrong state or a swapped argument becomes a type error.

## In short

Dynamic dispatch, associated types, newtypes, typestate, `Sized`, GATs and HRTBs were checked by running Rust 1.100.1.

## Key ideas

- `impl Trait` and generics dispatch statically, `dyn Trait` dynamically.
- An associated type is chosen by the implementation, a trait parameter by the caller.
- A newtype distinguishes values with the same representation and gets around the orphan rule.
- Typestate makes illegal transitions fail to compile.
- Type parameters are `Sized` by default.

## Minimal example

```rust
use std::marker::PhantomData;

struct Closed;
struct Open;

struct Connection<State> {
    log: Vec<&'static str>,
    state: PhantomData<State>, // zero bytes, exists only for the type checker
}

impl Connection<Closed> {
    fn new() -> Self {
        Connection {
            log: vec![],
            state: PhantomData,
        }
    }

    fn open(mut self) -> Connection<Open> {
        self.log.push("open");
        Connection {
            log: self.log,
            state: PhantomData,
        }
    }
}

impl Connection<Open> {
    fn send(&mut self) {
        self.log.push("send");
    }

    fn close(mut self) -> Connection<Closed> {
        self.log.push("close");
        Connection {
            log: self.log,
            state: PhantomData,
        }
    }
}

fn main() {
    let mut connection = Connection::new().open();
    connection.send();
    let closed = connection.close();
    println!("{:?}", closed.log);
}
```

```text
["open", "send", "close"]
```

## When to use and when not

| Task | Means |
|---|---|
| Different types in one collection, open set | `Box<dyn Trait>` |
| A closed set of variants | `enum` |
| Keep ids and units from being mixed up | newtype |
| Forbid a call order | typestate |
| No need for it | a plain struct with a run-time check |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | dyn Trait, associated types, newtype |
| [2. Advanced theory](advanced.en.md) | typestate, Sized, GATs, HRTBs, type erasure |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 16-advanced-types level 5` |
| 6. Tests | not created yet — `/learn rust 16-advanced-types level 6` |

## Related materials

- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [C# interfaces, structs and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [Rust design and idioms](../20-design-and-idioms/overview.en.md)
