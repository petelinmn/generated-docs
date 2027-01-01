---
title: "Rust and WebAssembly"
lang: en
track: rust-wasm
kind: track
doc: overview
slug: rust-wasm
tags: [rust, webassembly, wasm-bindgen, wasi]
versions: "Rust 1.101, wasm-bindgen 0.2, WASI"
default_level: 4
status: draft
updated: 2027-01-01
---

# Rust and WebAssembly

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WebAssembly is a portable binary format that runs in the browser and in standalone runtimes. The track is about compiling [Rust](../rust/overview.en.md) to it: calls between Rust and JavaScript, WASI and the component model.

**Prerequisites:** Rust: modules 01–08; for the browser part, the basics of [JavaScript](../javascript/overview.en.md).

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is price and discount calculation of an online shop, shared by the browser and the server.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `rustup target add wasm32-unknown-unknown` or `wasm32-wasip2`; `wasm-bindgen-cli`, Wasmtime |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The WebAssembly model](modules/01-wasm-model/overview.en.md) — module, linear memory, imports and exports
- [02 · The first module in the browser](modules/02-first-module/overview.en.md) — `cdylib`, loading from JavaScript
- [03 · wasm-bindgen](modules/03-wasm-bindgen/overview.en.md) — types across the boundary, strings and structs, errors
- [04 · Web APIs](modules/04-web-apis/overview.en.md) — `web-sys`, `js-sys`, DOM, events, promises

### Part 2. Advanced topics

- [05 · UI frameworks](modules/05-frameworks/overview.en.md) — Leptos and alternatives, comparison with JavaScript
- [06 · WASI](modules/06-wasi/overview.en.md) — files, variables, networking, capabilities
- [07 · The component model](modules/07-component-model/overview.en.md) — WIT, components, linking different languages
- [08 · Embedding](modules/08-embedding/overview.en.md) — Wasmtime as a library, plugins, limits

### Part 3. Expert topics

- [09 · Size and speed](modules/09-size-and-performance/overview.en.md) — binary optimization, boundary cost, profiling
- [10 · Testing and debugging](modules/10-testing-and-debugging/overview.en.md) — `wasm-bindgen-test`, debugging in the browser
- [11 · Threads and limitations](modules/11-threads-and-limits/overview.en.md) — Web Workers, shared memory, what WASM lacks

## Related tracks

- [Rust](../rust/overview.en.md)
- [JavaScript](../javascript/overview.en.md)
- [Web platform](../web-platform/overview.en.md)

## Sources

- [The wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/)
- [The WebAssembly Component Model](https://component-model.bytecodealliance.org/)
