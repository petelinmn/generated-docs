---
title: "01 · Basics and Cargo: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 01 · Basics and Cargo: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reference and subtleties.

## Scalar types

| Type | Size | Note |
|---|---|---|
| `i8`…`i128`, `u8`…`u128` | 1–16 bytes | `i32` is the default integer type |
| `isize`, `usize` | pointer-sized | indices and lengths are `usize` |
| `f32`, `f64` | 4 and 8 bytes | `f64` by default |
| `bool` | 1 byte | only `true` and `false`, not a number |
| `char` | 4 bytes | a Unicode scalar value, not a byte |
| `()` | 0 | the "empty" value |
| `!` | — | "never returns" |

Since Rust 1.100 the never type `!` is a full type: you can write `Option<!>`, for instance; before that it was allowed only as a function's return type.

## Expressions and diverging arms

`panic!`, `return`, `break`, `continue` and an endless `loop` have type `!`, which fits any type. So you can write:

```rust
let n: i32 = match text.parse() {
    Ok(v) => v,
    Err(_) => return,
};
```

`let … else` says the same more briefly:

```rust
let Ok(n) = text.parse::<i32>() else {
    return;
};
```

## Editions

An edition (2015, 2018, 2021, 2024) is set per crate and lets syntax and defaults change without breaking old code. Crates of different editions work together freely. `cargo fix --edition` helps migrate. New compiler releases appear every six weeks.

> ⚠️ Check: `cargo fix --edition` was not run here.

## Integer literals and inference

- A suffix sets the type: `10u64`, `1.5f32`; `_` separates digit groups.
- Prefixes: `0x`, `0o`, `0b`; `b'A'` is a byte of type `u8`.
- Types are inferred from use within a function; parameters and return types are written out.
- An integer literal does not become a float: `let x: f64 = 1;` is an error, write `1.0`.

## Interview questions

<details><summary>1. How does shadowing differ from `mut`?</summary>

Shadowing creates a new variable.

→ [basics](basics.en.md#variables)

</details>

<details><summary>2. Are there implicit numeric conversions?</summary>

No.

→ [basics](basics.en.md#types)

</details>

<details><summary>3. What does a final `;` do?</summary>

The block's value becomes `()`.

→ [basics](basics.en.md#functions-and-expressions)

</details>

<details><summary>4. How to get a value out of `loop`?</summary>

`break value`.

→ [basics](basics.en.md#loops)

</details>

<details><summary>5. What if a `match` is not exhaustive?</summary>

A compile error.

→ [basics](basics.en.md#match)

</details>

<details><summary>6. Overflow in debug and release?</summary>

A panic and wrapping respectively.

→ [advanced](advanced.en.md#overflow)

</details>

<details><summary>7. How does integer division round?</summary>

Toward zero.

→ [advanced](advanced.en.md#floats-and-division)

</details>

<details><summary>8. `const` versus `static`?</summary>

A `const` is inlined, a `static` has an address.

→ [advanced](advanced.en.md#const-and-static)

</details>

<details><summary>9. Why can `return` be a `match` arm?</summary>

Its type is `!`.

→ [expert](expert.en.md#expressions-and-diverging-arms)

</details>

<details><summary>10. Why editions?</summary>

To evolve without breaking old code.

→ [expert](expert.en.md#editions)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [Go basics](../../../golang/modules/01-basics-and-toolchain/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [The Book: common programming concepts](https://doc.rust-lang.org/book/ch03-00-common-programming-concepts.html)
- [Reference: numeric types](https://doc.rust-lang.org/reference/types/numeric.html)
- [Reference: type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)
- [std::fmt](https://doc.rust-lang.org/std/fmt/)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Edition Guide](https://doc.rust-lang.org/edition-guide/)
