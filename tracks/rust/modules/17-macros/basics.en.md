---
title: "17 · Macros: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-08
---

# 17 · Macros: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

First declarative macros.

## Rules and arms

```rust
macro_rules! greet {
    () => {
        println!("hello")
    };
    ($name:expr) => {
        println!("hello, {}", $name)
    };
    (twice $name:expr) => {
        greet!($name);
        greet!($name);
    };
}

fn main() {
    greet!();
    greet!("Ann");
    greet!(twice "Bob");
}
```

```text
hello
hello, Ann
hello, Bob
hello, Bob
```

Arms are tried top to bottom and the first match wins. The exclamation mark at the call distinguishes a macro from a function.

## Repetitions

```rust
use std::collections::BTreeMap;

macro_rules! map {
    ($($key:expr => $value:expr),* $(,)?) => {{
        let mut map = BTreeMap::new();
        $( map.insert($key, $value); )*
        map
    }};
}

fn main() {
    let ages = map! {
        "ann" => 30,
        "bob" => 25, // the trailing comma is accepted
    };
    println!("{ages:?}");
}
```

```text
{"ann": 30, "bob": 25}
```

`*` means zero or more, `+` one or more, `?` zero or one.

## Generating items

```rust
macro_rules! ids {
    ($($name:ident),+) => {
        $(
            #[derive(Debug, Clone, Copy, PartialEq)]
            pub struct $name(pub u64);

            impl $name {
                pub const KIND: &'static str = stringify!($name);
            }
        )+
    };
}

ids!(UserId, OrderId);

fn main() {
    println!("{:?} {}", UserId(1), UserId::KIND);
    println!("{:?} {}", OrderId(2), OrderId::KIND);
}
```

```text
UserId(1) UserId
OrderId(2) OrderId
```

## Fragment kinds

The specifier after the colon says what must appear in that position. A mismatch is a compile error:

```rust
macro_rules! square {
    ($x:literal) => {
        $x * $x
    };
}

fn main() {
    let n = 3;
    square!(n);
}
```

```text
error: no rules expected `n`
 --> main.rs:9:13
  |
1 | macro_rules! square {
  | ------------------- when calling this macro
...
9 |     square!(n);
  |             ^ no rules expected this token in macro call
  |
note: while trying to match meta-variable `$x:literal`
 --> main.rs:2:6
  |
2 |     ($x:literal) => {
  |      ^^^^^^^^^^
```

## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Python decorators and closures](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [Go reflection, unsafe and codegen](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [Reference: macros by example](https://doc.rust-lang.org/reference/macros-by-example.html)
- [Reference: procedural macros](https://doc.rust-lang.org/reference/procedural-macros.html)
- [The Book: macros](https://doc.rust-lang.org/book/ch20-05-macros.html)
- [syn](https://docs.rs/syn/3.0.10/syn/)
- [quote](https://docs.rs/quote/1.0.47/quote/)
- [proc_macro](https://doc.rust-lang.org/proc_macro/)
