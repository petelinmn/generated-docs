---
title: "Rust"
lang: en
track: rust
kind: track
doc: overview
slug: rust
tags: [rust, ownership, systems-programming, memory-safety]
versions: "Rust 1.100; edition 2024"
default_level: 4
status: draft
updated: 2026-12-28
---

# Rust

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Rust is a statically typed, compiled language without a garbage collector. Memory safety comes from ownership and borrowing rules that the compiler checks. That gives its strengths (performance, predictability, no data races in safe code) and its price: a steeper learning curve and long compile times. Cargo handles builds, dependencies and tests.

**Prerequisites:** any programming language and a command line. Comparing with [Go](../golang/overview.en.md) and [C#](../csharp/overview.en.md) helps.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`; the materials were checked on Rust 1.100.1, edition 2024 |
| Editor | VS Code with the rust-analyzer extension |
| Formatting and checks | `cargo fmt`, `cargo clippy` |
| Module code | levels 1–4 without `code/`: examples inside the documents |
| Level 6 tests | the built-in `#[test]`, `cargo test` in `code/` |
| Run an example | `cargo new learn`, paste into `src/main.rs`, `cargo run` |

> Examples without external crates are complete programs, and the output was produced by running under Windows (`x86_64-pc-windows-msvc`). Crate versions are stated in the modules that use them.

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Basics and Cargo](modules/01-basics-and-cargo/overview.en.md) — `cargo`, variables, types, functions, control flow
- [02 · Ownership and borrowing](modules/02-ownership-and-borrowing/overview.en.md) — moves, `Copy`, references, slices, the borrow checker rules
- [03 · Structs, enums and patterns](modules/03-structs-enums-and-patterns/overview.en.md) — `struct`, `impl`, `enum`, `Option`, `match`
- [04 · Collections and strings](modules/04-collections-and-strings/overview.en.md) — `Vec`, `HashMap`, `String` and `&str`, UTF-8
- [05 · Error handling](modules/05-error-handling/overview.en.md) — `Result`, `?`, custom error types, `panic!`, `thiserror`, `anyhow`
- [06 · Modules and crates](modules/06-modules-and-crates/overview.en.md) — `mod`, visibility, `use`, dependencies, features, workspaces
- [07 · Testing](modules/07-testing/overview.en.md) — unit, integration and doc tests, `cargo test`, `clippy`

### Part 2. Advanced topics

- [08 · Traits and generics](modules/08-traits-and-generics/overview.en.md) — implementations, bounds, derived traits, monomorphization
- [09 · Lifetimes](modules/09-lifetimes/overview.en.md) — annotations, elision rules, structs holding references, `'static`
- [10 · Closures and iterators](modules/10-closures-and-iterators/overview.en.md) — `Fn`, `FnMut`, `FnOnce`, adapters, custom iterators
- [11 · Smart pointers](modules/11-smart-pointers/overview.en.md) — `Box`, `Rc`, `Arc`, `RefCell`, `Weak`, `Drop`, `Cow`
- [12 · Concurrency](modules/12-concurrency/overview.en.md) — threads, channels, `Mutex`, atomics, `Send` and `Sync`
- [13 · Async and Tokio](modules/13-async-and-tokio/overview.en.md) — `Future`, `async`/`.await`, tasks, cancellation, blocking code
- [14 · I/O and serde](modules/14-io-and-serde/overview.en.md) — `Read` and `Write`, files, paths, processes, JSON
- [15 · Web services](modules/15-web-services/overview.en.md) — `axum`, extractors, state, errors, shutdown

### Part 3. Expert topics

- [16 · Advanced type system](modules/16-advanced-types/overview.en.md) — `dyn Trait`, associated types, newtype, typestate, `Sized`
- [17 · Macros](modules/17-macros/overview.en.md) — `macro_rules!`, hygiene, procedural macros
- [18 · Unsafe and FFI](modules/18-unsafe-and-ffi/overview.en.md) — raw pointers, invariants, `extern`, undefined behaviour
- [19 · Performance and memory](modules/19-performance-and-memory/overview.en.md) — type layout, allocations, build profiles, measuring
- [20 · Design and idioms](modules/20-design-and-idioms/overview.en.md) — crate APIs, builders, conversions, SemVer, common mistakes

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Related tracks

- [Rust: async and Tokio](../rust-async/overview.en.md)
- [Rust: web services](../rust-web/overview.en.md)
- [Rust: databases](../rust-databases/overview.en.md)
- [Go](../golang/overview.en.md) — the other choice: a garbage collector and a simple language
- [C#](../csharp/overview.en.md) and [Python](../python/overview.en.md) — exceptions instead of `Result`, GC instead of ownership
- [Linux](../linux/overview.en.md) — the processes, threads and memory under Rust's abstractions
- [System Design](../system-design/overview.en.md) — the services written in Rust
- [Rust: command-line tools](../rust-cli/overview.en.md)
- [Rust: systems programming](../rust-systems/overview.en.md)
- [Rust and WebAssembly](../rust-wasm/overview.en.md)
- [Rust: embedded systems](../rust-embedded/overview.en.md)

## Sources

- [The Rust Programming Language](https://doc.rust-lang.org/book/)
- [The Rust Reference](https://doc.rust-lang.org/reference/)
- [Standard library](https://doc.rust-lang.org/std/)
- [Release notes](https://doc.rust-lang.org/stable/releases.html)
