---
title: "06 · Modules and crates"
lang: en
track: rust
kind: module
doc: overview
slug: 06-modules-and-crates
part: 1
levels: [1, 2, 3, 4]
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-04
---

# 06 · Modules and crates

🌐 [Русский](overview.ru.md) · **English**

> A crate is the unit of compilation; modules split it up and control visibility. Everything is private by default.

## In short

Visibility, file layout, features, workspaces and the dependency tree were checked by running Cargo 1.100.1.

## Key ideas

- Everything is private unless marked `pub`.
- `mod` declares a module; `use` only shortens a path.
- The module tree is declared in code, not by the set of files.
- Features only add capabilities.
- `Cargo.lock` pins versions.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| Split code into parts | modules |
| Reuse in another program | a library crate |
| Several related crates | a workspace |
| An optional capability | a feature |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | mod, pub, use, library and binary |
| [2. Advanced theory](advanced.en.md) | features, workspaces, dependency versions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 06-modules-and-crates level 5` |
| 6. Tests | not created yet — `/learn rust 06-modules-and-crates level 6` |

## Related materials

- [01 · Basics and Cargo](../../modules/01-basics-and-cargo/overview.en.md)
- [Go packages and modules](../../../golang/modules/06-packages-and-modules/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)
- [Testing in Rust](../07-testing/overview.en.md)
- [Rust macros](../17-macros/overview.en.md)
- [Rust design and idioms](../20-design-and-idioms/overview.en.md)
