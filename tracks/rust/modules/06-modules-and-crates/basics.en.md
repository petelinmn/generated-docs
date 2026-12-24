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
updated: 2026-12-24
---

# 06 · Modules and crates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A program from one `main.rs` file stops being convenient as it grows. The module shows how to split code into modules and files, manage visibility and add other people's libraries. In [module 02](../02-ownership-and-borrowing/basics.en.md) and [module 03](../03-structs-enums-and-patterns/basics.en.md) all code fit in one file and the question "who sees what" did not arise. By the end of the module the reader can:

- declare nested modules and open items with `pub`;
- lay modules out in files and use `crate::`, `super::` and `pub use`;
- choose a visibility level: `pub`, `pub(crate)`, `pub(super)`;
- add an external crate with `cargo add` and read `Cargo.toml` and `Cargo.lock`.

## The model: a building with floors and doors

A **module (`mod`)** is a section of code with its own namespace: a floor of a building. A **package** is what `Cargo.toml` describes; a **crate** is a unit of compilation: a library (`src/lib.rs`) or an executable (`src/main.rs`). Everything not marked `pub` is **private**: visible only in its own module and nested ones. An analogy: rooms are locked by default and `pub` hangs a sign "entrance free". `pub use` creates a second door: a "re-export" brings a nested name out to a convenient place. Dependencies are other crates that Cargo downloads from crates.io (`cargo add`).

```mermaid
flowchart TB
  P["package learn: Cargo.toml"] --> L["lib.rs (crate learn)"]
  P --> B["main.rs (binary)"]
  L --> M1["mod format (private)"]
  L --> M2["pub mod greet"]
  M2 --> M3["pub mod polite"]
  B -->|"use learn::greet::polite"| M3
  P -->|"[dependencies]"| D["semver (crates.io)"]
```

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

## A scenario: adding an external crate

Ready-made libraries are added through `Cargo.toml`. The command `cargo add semver` adds a crate for parsing versions to the `[dependencies]` section (the version at the time of checking is 1.0.28) and `cargo` downloads it from crates.io and records the exact versions in `Cargo.lock`.

`Cargo.toml`:

```toml
[package]
name = "learn"
version = "0.1.0"
edition = "2024"

[dependencies]
semver = "1.0.28"
```

`src/main.rs`:

```rust
use semver::{Version, VersionReq};

fn main() {
    let req = VersionReq::parse("^1.2").unwrap();
    for text in ["1.2.0", "1.9.3", "2.0.0", "1.1.9"] {
        let v = Version::parse(text).unwrap();
        println!("{text} matches ^1.2: {}", req.matches(&v));
    }
}
```

```text
1.2.0 matches ^1.2: true
1.9.3 matches ^1.2: true
2.0.0 matches ^1.2: false
1.1.9 matches ^1.2: false
```

### Walkthrough

- `semver = "1.0.28"` means compatible versions `^1.0.28`: Cargo may take any `1.x` not lower than `1.0.28` but not `2.0`. The concrete version chosen is fixed in `Cargo.lock`; for applications it is kept in the repository and for libraries usually not.
- `use semver::{Version, VersionReq};` introduces names from an external crate: the path starts with the crate name just as `learn::hello` in the example above started with the name of the own package.
- The rule `^1.2` lets `1.2.0` and `1.9.3` through but not `1.1.9` or `2.0.0`: this is also how Cargo chooses versions of dependencies by itself.
- Choosing a dependency is a decision with consequences: one looks at the download count, the date of the last release and open issues and a check for known vulnerabilities is done by `cargo audit` (it was not run in the checking environment).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| hide implementation details | private fields and functions | `pub` on everything |
| show a function to crate neighbors but not outside | `pub(crate)` | `pub` |
| a convenient path for library users | `pub use` | forcing a long path |
| shared code for several binaries | a library `lib.rs` and binaries | copying |
| several related packages | a workspace | separate repositories with paths |
| ready functionality (version parsing, JSON) | an external crate | your own implementation without a reason |

Comparison with analogues: Visibility in Rust is private by default like `internal` in [C#](../../../csharp/modules/01-dotnet-platform/overview.en.md) and not by the case of a letter as in [Go](../../../golang/modules/06-packages-and-modules/basics.en.md). Files are not included automatically: without `mod` a file is not compiled. Cargo corresponds to `pip` and `venv` from [Python](../../../python/modules/04-modules-and-packages/overview.en.md) but is built in and fixes versions in `Cargo.lock`. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the compiler report for `shop::Item { price: 1 }` if the field `price` has no `pub`?
2. What does the line `pub use greet::hello;` in `lib.rs` do?
3. Which versions does the dependency `semver = "1.0.28"` allow?

<details>
<summary>Answers</summary>

1. The error `E0451: field price of struct Item is private`: a struct with private fields cannot be created with a literal outside its module; a public function `new` is provided for this.
2. It re-exports the function: users write `learn::hello` instead of `learn::greet::hello` and the internal module structure can be changed.
3. Any compatible `1.x` not lower than `1.0.28` but not `2.0`; the exact version is fixed by `Cargo.lock`.

</details>

## Summary

- Everything is private by default; `pub` opens an item and fields of a `pub struct` stay private until marked.
- A package holds a library (`lib.rs`) and binaries (`main.rs`); a module in a file is included with the line `mod name;` and otherwise the file is not compiled.
- Paths: `crate::` from the root, `super::` from the parent, `self::` from the current one; `use` introduces short names and `pub use` re-exports.
- Visibility levels: `pub`, `pub(crate)`, `pub(super)`.
- `cargo add` adds a dependency to `Cargo.toml` and `Cargo.lock` fixes exact versions.

**Next:** how to check that code works — unit and integration tests, `cargo test` — in [module 07](../07-testing/basics.en.md).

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
