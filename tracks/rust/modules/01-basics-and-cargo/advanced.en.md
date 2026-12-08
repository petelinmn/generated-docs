---
title: "01 · Basics and Cargo: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 01 · Basics and Cargo: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Numbers, formatting and build profiles.

## Overflow

In a debug build overflow panics:

```rust
use std::hint::black_box;

fn main() {
    let x: u8 = black_box(255); // hide the value from the compiler
    println!("{}", x + 1);
}
```

```text

thread 'main' panicked at main.rs:5:20:
attempt to add with overflow
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

With optimization (`-O`; in Cargo the `release` profile) the checks are off by default and the value wraps:

```rust
use std::hint::black_box;

fn main() {
    let x: u8 = black_box(255);
    println!("{}", x + 1);
}
```

```text
0
```

When the behaviour matters, state the intent:

```rust
fn main() {
    let x: u8 = 255;
    println!("{:?}", x.checked_add(1));
    println!("{}", x.wrapping_add(1));
    println!("{}", x.saturating_add(1));
    println!("{:?}", x.overflowing_add(1));
}
```

```text
None
0
255
(0, true)
```

The checks can be kept in release too: `overflow-checks = true` in the `Cargo.toml` profile.

> ⚠️ Check: The `overflow-checks` setting in `Cargo.toml` was not run here.

## Floats and division

```rust
fn main() {
    let sum = 0.1 + 0.2;
    println!("{sum} {}", sum == 0.3);
    println!("{}", (sum - 0.3_f64).abs() < 1e-9);
    let nan = f64::NAN;
    println!("{} {} {}", nan == nan, nan.is_nan(), 1.0 / 0.0);
    println!("{} {}", 7 / -2, 7 % -2);
}
```

```text
0.30000000000000004 false
true
false true inf
-3 1
```

Integer division rounds toward zero, and the remainder takes the sign of the dividend. Dividing an integer by zero panics.

## Formatting

```rust
fn main() {
    let name = "Ann";
    let price = 1234.5;
    println!("[{name:>6}] [{name:<6}] [{name:^6}]");
    println!("{price:.2} {:08.3} {:+}", 3.5, 5);
    println!("{:x} {:#X} {:#b}", 255, 255, 5);
    println!("{:?}", (name, [1, 2]));
    println!("{{literal braces}} {n}", n = 3);
}
```

```text
[   Ann] [Ann   ] [ Ann  ]
1234.50 0003.500 +5
ff 0xFF 0b101
("Ann", [1, 2])
{literal braces} 3
```

`{}` requires the `Display` trait, `{:?}` requires `Debug`; `{:#?}` pretty-prints.

## const and static

A `const` is a value inlined at every use; its type is mandatory and it is evaluated at compile time. A `static` is a single object with a fixed address for the whole program. A mutable `static mut` needs `unsafe` and is almost never needed: atomics and `Mutex` exist.

## Related materials

- [Expert theory](expert.en.md)
- [Go basics](../../../golang/modules/01-basics-and-toolchain/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [The Book: common programming concepts](https://doc.rust-lang.org/book/ch03-00-common-programming-concepts.html)
- [Reference: numeric types](https://doc.rust-lang.org/reference/types/numeric.html)
- [Reference: type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)
- [std::fmt](https://doc.rust-lang.org/std/fmt/)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Edition Guide](https://doc.rust-lang.org/edition-guide/)
