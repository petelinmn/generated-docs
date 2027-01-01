---
title: "01 · Basics and Cargo"
lang: en
track: rust
kind: module
doc: overview
slug: 01-basics-and-cargo
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 01 · Basics and Cargo

🌐 [Русский](overview.ru.md) · **English**

> Rust catches at compile time what other languages leave to run time: mutating the immutable, implicit conversions, a forgotten `match` case. Cargo handles builds and dependencies.

## In short

The examples, compiler messages and overflow behaviour were produced with Rust 1.100.1, edition 2024.

## Key ideas

- Variables are immutable unless declared `mut`.
- There are no implicit numeric conversions.
- Almost everything is an expression with a value.
- `match` must cover every case.
- Overflow is a bug, not ordinary behaviour.

## Minimal example

```rust
fn describe(n: i32) -> &'static str {
    match n {
        0 => "zero",
        1 | 2 => "small",
        3..=9 => "medium",
        x if x < 0 => "negative",
        _ => "large",
    }
}

fn main() {
    for n in [0, 2, 5, -4, 100] {
        print!("{} ", describe(n));
    }
    println!();
}
```

```text
zero small medium negative large 
```

## When to use and when not

| Task | Is Rust a fit |
|---|---|
| High and predictable performance | yes |
| System tools, embedded code, WebAssembly | yes |
| A quick prototype | simpler languages usually exist |
| A one-off script | usually not |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Cargo, variables, types, control flow |
| [2. Advanced theory](advanced.en.md) | overflow, conversions, build profiles |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 01-basics-and-cargo level 5` |
| 6. Tests | not created yet — `/learn rust 01-basics-and-cargo level 6` |

## Related materials

- [Go basics](../../../golang/modules/01-basics-and-toolchain/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
- [Rust ownership and borrowing](../02-ownership-and-borrowing/overview.en.md)
- [Rust modules and crates](../06-modules-and-crates/overview.en.md)
- [01 · The first tool (Rust CLI)](../../../rust-cli/modules/01-first-tool/overview.en.md)
