---
title: "03 · Structs, enums and patterns"
lang: en
track: rust
kind: module
doc: overview
slug: 03-structs-enums-and-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 03 · Structs, enums and patterns

🌐 [Русский](overview.ru.md) · **English**

> A Rust `enum` carries different data in different variants, and `match` must handle all of them. There is `Option` instead of `null`.

## In short

Methods, data-carrying enums, patterns, `Option` and type sizes were checked by running Rust 1.100.1.

## Key ideas

- A `struct` groups fields; an `enum` is one of several variants.
- Methods go in `impl`; `self` shows what a method does with the value.
- Absence is `Option<T>`, not `null`.
- `match` is exhaustive.
- Better to make invalid states unrepresentable.

## Minimal example

```rust
#[derive(Debug)]
enum Shape {
    Circle { radius: f64 },
    Rect { w: f64, h: f64 },
    Empty,
}

impl Shape {
    fn area(&self) -> f64 {
        match self {
            Shape::Circle { radius } => std::f64::consts::PI * radius * radius,
            Shape::Rect { w, h } => w * h,
            Shape::Empty => 0.0,
        }
    }
}

fn main() {
    let shapes = [
        Shape::Circle { radius: 1.0 },
        Shape::Rect { w: 2.0, h: 3.0 },
        Shape::Empty,
    ];
    for s in &shapes {
        println!("{s:?} -> {:.2}", s.area());
    }
}
```

```text
Circle { radius: 1.0 } -> 3.14
Rect { w: 2.0, h: 3.0 } -> 6.00
Empty -> 0.00
```

## When to use and when not

| Data | Type |
|---|---|
| All fields present together | `struct` |
| One of several variants | `enum` |
| The value may be absent | `Option<T>` |
| The same type, a different meaning | a newtype `struct Id(u64)` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | struct, impl, enum, Option, match |
| [2. Advanced theory](advanced.en.md) | Option combinators, bindings, layout |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 03-structs-enums-and-patterns level 5` |
| 6. Tests | not created yet — `/learn rust 03-structs-enums-and-patterns level 6` |

## Related materials

- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [Go structs and methods](../../../golang/modules/03-functions-structs-methods/overview.en.md)
- [Rust error handling](../05-error-handling/overview.en.md)
- [Rust traits and generics](../08-traits-and-generics/overview.en.md)
