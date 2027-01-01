---
title: "05 · Error handling"
lang: en
track: rust
kind: module
doc: overview
slug: 05-error-handling
part: 1
levels: [1, 2, 3, 4]
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-07
---

# 05 · Error handling

🌐 [Русский](overview.ru.md) · **English**

> Rust has no exceptions: an expected failure is a `Result` value that cannot be mistaken for success. `panic!` is for bugs in the program itself.

## In short

`Result`, the `?` operator, custom types, `thiserror`, `anyhow` and panic behaviour were checked by running Rust 1.100.1.

## Key ideas

- `Result<T, E>` is success or an error.
- `?` returns the error to the caller.
- Panic is for broken assumptions.
- Libraries need error types, applications need context.
- Handle an error once.

## Minimal example

```rust
use std::num::ParseIntError;

fn sum(a: &str, b: &str) -> Result<i64, ParseIntError> {
    let x: i64 = a.parse()?; // on Err: return it right away
    let y: i64 = b.parse()?;
    Ok(x + y)
}

fn main() {
    println!("{:?}", sum("2", "3"));
    println!("{:?}", sum("2", "x"));
}
```

```text
Ok(5)
Err(ParseIntError { kind: InvalidDigit })
```

## When to use and when not

| Situation | Use |
|---|---|
| File not found, invalid input | `Result` |
| There is simply no value | `Option` |
| A program invariant is broken | `panic!`, `assert!` |
| A library | your own `enum`, often via `thiserror` |
| An application | `anyhow` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Result, ?, panic |
| [2. Advanced theory](advanced.en.md) | custom error types, thiserror, anyhow |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 05-error-handling level 5` |
| 6. Tests | not created yet — `/learn rust 05-error-handling level 6` |

## Related materials

- [03 · Structs, enums and patterns](../../modules/03-structs-enums-and-patterns/overview.en.md)
- [Errors in Go](../../../golang/modules/05-errors/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)
- [Testing in Rust](../07-testing/overview.en.md)
- [Rust I/O and serde](../14-io-and-serde/overview.en.md)
- [Rust design and idioms](../20-design-and-idioms/overview.en.md)
- [05 · Errors and input validation (Rust web)](../../../rust-web/modules/05-errors-and-validation/overview.en.md)
- [04 · Errors for the user (Rust CLI)](../../../rust-cli/modules/04-errors/overview.en.md)
