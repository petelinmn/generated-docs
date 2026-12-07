---
title: "09 · Lifetimes"
lang: en
track: rust
kind: module
doc: overview
slug: 09-lifetimes
part: 2
levels: [1, 2, 3, 4]
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 09 · Lifetimes

🌐 [Русский](overview.ru.md) · **English**

> A lifetime is the region where a reference is valid. Annotations extend nothing: they describe how references relate so the compiler can check it.

## In short

Annotations, elision, structs holding references and typical errors are shown with real Rust 1.100.1 output.

## Key ideas

- An annotation ties the output to the inputs.
- Elision rules usually supply the annotations.
- A struct holding a reference cannot outlive its source.
- `'static` means "can live as long as needed".
- Owning a value is simpler than borrowing it.

## Minimal example

```rust
// The result lives no longer than both arguments.
fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    let first = String::from("borrowing");
    let second = String::from("rules");
    println!("{}", longest(&first, &second));
}
```

```text
borrowing
```

## When to use and when not

| Situation | Solution |
|---|---|
| A function returns part of an argument | an annotation or elision |
| Temporary parsing without copies | a struct with `'a` |
| Long-lived data | own it: `String`, `Vec` |
| Handing to a thread | `move`, `Arc` or `thread::scope` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | annotations, elision, structs with references |
| [2. Advanced theory](advanced.en.md) | multiple parameters, static, variance |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 09-lifetimes level 5` |
| 6. Tests | not created yet — `/learn rust 09-lifetimes level 6` |

## Related materials

- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [Span and Memory in C#](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Rust closures and iterators](../10-closures-and-iterators/overview.en.md)
- [Rust smart pointers](../11-smart-pointers/overview.en.md)
- [Rust advanced type system](../16-advanced-types/overview.en.md)
