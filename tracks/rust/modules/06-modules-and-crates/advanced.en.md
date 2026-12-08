---
title: "06 · Modules and crates: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 06 · Modules and crates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Dependencies, features and workspaces.

## Dependencies

`Cargo.toml`:

```toml
[package]
name = "learn"
version = "0.1.0"
edition = "2024"

[dependencies]
serde_json = "=1.0.157"
```

`src/main.rs`:

```rust
fn main() {
    println!("{}", serde_json::json!({ "ok": true }));
}
```

```console
$ cargo run -q
{"ok":true}
$ cargo tree
learn v0.1.0 (.)
└── serde_json v1.0.157
    ├── itoa v1.0.19
    ├── memchr v2.8.4
    ├── serde_core v1.0.229
    └── zmij v1.0.23
```

| Requirement | Allowed versions |
|---|---|
| `"1.2.3"` | `>=1.2.3, <2.0.0` |
| `"0.2.3"` | `>=0.2.3, <0.3.0` |
| `"=1.2.3"` | exactly this one |
| `"~1.2.3"` | `>=1.2.3, <1.3.0` |

`cargo add name` adds a dependency; `cargo update` refreshes `Cargo.lock` within the requirements. Besides `[dependencies]` there are `[dev-dependencies]` (tests and examples) and `[build-dependencies]` (the build script).

> ⚠️ Check: Of the table only the exact `=` requirement was run.

## Features

`Cargo.toml`:

```toml
[package]
name = "learn"
version = "0.1.0"
edition = "2024"

[features]
default = []
loud = []
```

`src/main.rs`:

```rust
fn greeting() -> &'static str {
    if cfg!(feature = "loud") {
        "HELLO"
    } else {
        "hello"
    }
}

#[cfg(feature = "loud")]
fn extra() {
    println!("this function exists only with the feature");
}

fn main() {
    println!("{}", greeting());
    #[cfg(feature = "loud")]
    extra();
}
```

```console
$ cargo run -q
hello
$ cargo run -q --features loud
HELLO
this function exists only with the feature
```

Features are unified: if one crate in the graph enables a capability, it is enabled for all. So features must only add, never change behaviour.

## Workspaces

`Cargo.toml`:

```toml
[workspace]
members = ["app", "core"]
resolver = "3"

[workspace.package]
edition = "2024"
```

`core/Cargo.toml`:

```toml
[package]
name = "core-logic"
version = "0.1.0"
edition.workspace = true
```

`core/src/lib.rs`:

```rust
pub fn total(prices: &[u32]) -> u32 {
    prices.iter().sum()
}
```

`app/Cargo.toml`:

```toml
[package]
name = "app"
version = "0.1.0"
edition.workspace = true

[dependencies]
core-logic = { path = "../core" }
```

`app/src/main.rs`:

```rust
fn main() {
    println!("{}", core_logic::total(&[2, 3]));
}
```

```console
$ cargo run -q -p app
5
```

A workspace has one `Cargo.lock` and a shared `target` directory. `cargo test --workspace` checks every crate.

> ⚠️ Check: `cargo test --workspace` was not run here.

## Related materials

- [Expert theory](expert.en.md)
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
