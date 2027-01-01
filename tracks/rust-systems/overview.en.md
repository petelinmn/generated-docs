---
title: "Rust: systems programming"
lang: en
track: rust-systems
kind: track
doc: overview
slug: rust-systems
tags: [rust, unsafe, ffi, atomics, memory]
versions: "Rust 1.101"
default_level: 4
status: draft
updated: 2027-01-01
---

# Rust: systems programming

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A track about low-level [Rust](../rust/overview.en.md): data layout, `unsafe` and its invariants, interoperation with C, atomics, allocators and system calls. The first introduction is in modules 18 and 19 of the Rust track.

**Prerequisites:** Rust: modules 01–12, 18.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is a key–value store for an online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `cargo run`; `unsafe` is checked with Miri on nightly; FFI needs a C compiler |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Memory and layout](modules/01-memory-layout/overview.en.md) — stack and heap, alignment, `repr`
- [02 · Raw pointers](modules/02-raw-pointers/overview.en.md) — `unsafe`, invariants, undefined behaviour
- [03 · Safe abstractions](modules/03-safe-abstractions/overview.en.md) — the contract, `MaybeUninit`, `Drop`, writing a `Vec`
- [04 · FFI](modules/04-ffi/overview.en.md) — calling C from Rust and back, bindgen, ownership across the boundary

### Part 2. Advanced topics

- [05 · Aliasing and Miri](modules/05-aliasing-and-miri/overview.en.md) — reference rules in `unsafe`, `UnsafeCell`, checking
- [06 · Atomics](modules/06-atomics/overview.en.md) — memory ordering, writing a spinlock and a channel
- [07 · Allocators](modules/07-allocators/overview.en.md) — `GlobalAlloc`, arenas, pools
- [08 · OS interfaces](modules/08-os-interfaces/overview.en.md) — system calls, `mmap`, files and sockets

### Part 3. Expert topics

- [09 · Lock-free structures](modules/09-lock-free/overview.en.md) — CAS, the ABA problem, epoch-based reclamation
- [10 · SIMD and performance](modules/10-simd-and-performance/overview.en.md) — caches, vectorization, profiling
- [11 · Without the standard library](modules/11-no-std-and-runtime/overview.en.md) — `core` and `alloc`, panics, the entry point

## Related tracks

- [Rust](../rust/overview.en.md)
- [Operating systems](../operating-systems/overview.en.md)
- [Computer architecture](../computer-architecture/overview.en.md)

## Sources

- [The Rustonomicon](https://doc.rust-lang.org/nomicon/)
- [std::sync::atomic](https://doc.rust-lang.org/std/sync/atomic/)
