---
title: "06 · Modules and crates: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 06 · Modules and crates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Modules, visibility and files.

## Modules and visibility

```rust
mod shop {
    pub mod cart {
        #[derive(Debug)]
        pub struct Item {
            pub name: String,
            price: u32, // private: only this module sees it
        }

        impl Item {
            pub fn new(name: &str, price: u32) -> Self {
                Self {
                    name: name.into(),
                    price: checked(price),
                }
            }

            pub fn price(&self) -> u32 {
                self.price
            }
        }

        fn checked(price: u32) -> u32 {
            price.max(1)
        }
    }
}

use shop::cart::Item;

fn main() {
    let item = Item::new("pen", 0);
    println!("{} {} {item:?}", item.name, item.price());
}
```

```text
pen 1 Item { name: "pen", price: 1 }
```

```rust
mod shop {
    pub struct Item {
        price: u32,
    }

    impl Item {
        pub fn new() -> Self {
            Item { price: 5 }
        }
    }
}

fn main() {
    let item = shop::Item::new();
    println!("{}", item.price);
}
```

```text
error[E0616]: field `price` of struct `Item` is private
  --> main.rs:15:25
   |
15 |     println!("{}", item.price);
   |                         ^^^^^ private field
```

A private item is visible in its module and in everything nested inside it. Fields of a `pub struct` are still private, while variants of a `pub enum` are public.

## Files

A package may contain a library (`src/lib.rs`) and a binary (`src/main.rs`). The binary uses the library by the package name.

`src/lib.rs`:

```rust
//! A tiny greeting library.

mod format; // src/format.rs
pub mod greet; // src/greet/mod.rs or src/greet.rs

pub use greet::hello; // re-export: callers write learn::hello
```

`src/format.rs`:

```rust
pub(crate) fn shout(text: &str) -> String {
    text.to_uppercase()
}
```

`src/greet.rs`:

```rust
pub mod polite; // src/greet/polite.rs

pub fn hello(name: &str) -> String {
    crate::format::shout(&format!("hello, {name}"))
}
```

`src/greet/polite.rs`:

```rust
pub fn hello(name: &str) -> String {
    format!("{}, if you please", super::hello(name))
}
```

`src/main.rs`:

```rust
use learn::greet::polite;

fn main() {
    println!("{}", learn::hello("Ann"));
    println!("{}", polite::hello("Bob"));
}
```

```console
$ cargo run -q
HELLO, ANN
HELLO, BOB, if you please
```

`crate::` is a path from the crate root, `super::` from the parent module, `self::` from the current one. A file not declared with `mod` is not compiled.

## Visibility levels

```rust
mod outer {
    pub mod inner {
        pub(super) fn for_outer() -> &'static str {
            "visible in outer"
        }

        pub(crate) fn for_crate() -> &'static str {
            "visible in this crate"
        }
    }

    pub fn call() -> &'static str {
        inner::for_outer()
    }
}

fn main() {
    println!("{}", outer::call());
    println!("{}", outer::inner::for_crate());

    use std::collections::{BTreeMap as Map, BTreeSet};
    let m: Map<u8, u8> = Map::new();
    let s: BTreeSet<u8> = BTreeSet::new();
    println!("{} {}", m.len(), s.len());
}
```

```text
visible in outer
visible in this crate
0 0
```

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Basics and Cargo](../../modules/01-basics-and-cargo/overview.en.md)
- [Go packages and modules](../../../golang/modules/06-packages-and-modules/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)

## Sources

- [The Book: packages, crates and modules](https://doc.rust-lang.org/book/ch07-00-managing-growing-projects-with-packages-crates-and-modules.html)
- [Reference: visibility and privacy](https://doc.rust-lang.org/reference/visibility-and-privacy.html)
- [Cargo: specifying dependencies](https://doc.rust-lang.org/cargo/reference/specifying-dependencies.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [Cargo: workspaces](https://doc.rust-lang.org/cargo/reference/workspaces.html)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
