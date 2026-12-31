---
title: "Rust: async and Tokio"
lang: en
track: rust-async
kind: track
doc: overview
slug: rust-async
tags: [rust, async-await, tokio, concurrency]
versions: "Rust 1.101, Tokio 1.55"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: async and Tokio

🌐 [Русский](overview.ru.md) · **English**

## In short

Asynchronous code in [Rust](../rust/overview.en.md) differs from C# or JavaScript: a future does nothing until it is polled, and the executor comes as a library. The track goes deep into it: from `Future` and `poll` to cancellation, shutdown and diagnostics. The first introduction is in [module 13 of the Rust track](../rust/modules/13-async-and-tokio/overview.en.md).

**Prerequisites:** Rust: modules 01–03, 05, 08, 10–13.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is processing orders of the "Tea Stall" online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Libraries | Tokio 1.55, tokio-util, futures |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `cargo new learn`, add crates with `cargo add`, paste the code into `src/main.rs`, `cargo run` |

> The examples were run on Windows with Rust 1.101.0 (`x86_64-pc-windows-gnullvm`).

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Futures and the executor](modules/01-futures-and-executor/overview.en.md) — `poll`, `Waker`, what `async` compiles into, your own executor
- [02 · Runtime and tasks](modules/02-runtime-and-tasks/overview.en.md) — `spawn`, `JoinSet`, runtime flavors, blocking code
- [03 · Channels and synchronization](modules/03-channels-and-sync/overview.en.md) — `mpsc`, `oneshot`, `broadcast`, `watch`, `Mutex`, `Semaphore`
- [04 · select! and cancellation](modules/04-select-and-cancellation/overview.en.md) — what happens to a dropped future, cancel safety

### Part 2. Advanced topics

- [05 · Timeouts and shutdown](modules/05-timeouts-and-shutdown/overview.en.md) — `timeout`, `CancellationToken`, graceful shutdown
- [06 · Streams](modules/06-streams/overview.en.md) — `Stream`, adapters, bounding concurrency
- [07 · Networking and I/O](modules/07-networking-and-io/overview.en.md) — TCP, `AsyncRead` and `AsyncWrite`, framing
- [08 · Async in traits and closures](modules/08-async-traits-and-closures/overview.en.md) — `async fn` in traits, `Send`, `AsyncFn`
- [09 · Testing](modules/09-testing-async/overview.en.md) — `#[tokio::test]`, controlling time

### Part 3. Expert topics

- [10 · Pin and self-references](modules/10-pin-and-self-references/overview.en.md) — why a future cannot be moved, `Unpin`
- [11 · Diagnostics and performance](modules/11-diagnostics/overview.en.md) — hangs, `tracing`, tokio-console
- [12 · Design](modules/12-design-patterns/overview.en.md) — actors, backpressure, synchronous boundaries

## Related tracks

- [Rust](../rust/overview.en.md)
- [Rust: web services](../rust-web/overview.en.md)
- [Rust: databases](../rust-databases/overview.en.md)

## Sources

- [The Rust Programming Language: async](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [Tokio tutorial](https://tokio.rs/tokio/tutorial)
