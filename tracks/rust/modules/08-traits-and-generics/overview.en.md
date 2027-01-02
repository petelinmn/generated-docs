---
title: "08 · Traits and generics"
lang: en
track: rust
kind: module
doc: overview
slug: 08-traits-and-generics
part: 2
levels: [1, 2, 3, 4]
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 08 · Traits and generics

🌐 [Русский](overview.ru.md) · **English**

> A trait describes behaviour; generics write code for any type with that behaviour. By default everything is resolved at compile time.

## In short

Traits, bounds, `dyn Trait`, operator overloading and the orphan rule were checked by running Rust 1.100.1.

## Key ideas

- A type implements a trait explicitly with `impl`.
- Generic code may do only what its bounds promise.
- `impl Trait` and `<T>` mean static dispatch.
- `dyn Trait` means dynamic dispatch, for mixed collections.
- You cannot implement a foreign trait for a foreign type.

## Minimal example

```rust
trait Shape {
    fn area(&self) -> f64;

    fn name(&self) -> String {
        "shape".to_string() // a default implementation
    }

    fn describe(&self) -> String {
        format!("{} of area {:.1}", self.name(), self.area())
    }
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 {
        self.0 * self.0
    }
}

impl Shape for Circle {
    fn area(&self) -> f64 {
        std::f64::consts::PI * self.0 * self.0
    }

    fn name(&self) -> String {
        "circle".to_string()
    }
}

fn main() {
    println!("{}", Square(2.0).describe());
    println!("{}", Circle(1.0).describe());
}
```

```text
shape of area 4.0
circle of area 3.1
```

## When to use and when not

| Task | Means |
|---|---|
| One algorithm for many types | a generic |
| Different types in one collection | `dyn Trait` or an `enum` |
| A closed set of variants | an `enum` |
| Add methods to a foreign type | an extension trait |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | traits, bounds, derive |
| [2. Advanced theory](advanced.en.md) | dyn Trait, standard traits, the orphan rule |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 08-traits-and-generics level 5` |
| 6. Tests | not created yet — `/learn rust 08-traits-and-generics level 6` |

## Related materials

- [03 · Structs, enums and patterns](../../modules/03-structs-enums-and-patterns/overview.en.md)
- [Interfaces in Go](../../../golang/modules/04-interfaces/overview.en.md)
- [Generics in Go](../../../golang/modules/08-generics-and-iterators/overview.en.md)
- [C# interfaces and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [Rust lifetimes](../09-lifetimes/overview.en.md)
- [Rust closures and iterators](../10-closures-and-iterators/overview.en.md)
- [Rust advanced type system](../16-advanced-types/overview.en.md)
- [Rust macros](../17-macros/overview.en.md)
- [08 · Async in traits and closures (Rust async)](../../../rust-async/modules/08-async-traits-and-closures/overview.en.md)
- [04 · HAL and GPIO pins (Rust embedded)](../../../rust-embedded/modules/04-hal-and-gpio/overview.en.md)
