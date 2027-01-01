---
title: "01 · The WebAssembly model"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 01-wasm-model
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · The WebAssembly model

🌐 [Русский](overview.ru.md) · **English**

> WebAssembly is a small computer inside a program: its own code, its own memory and no way out except those it was given.

## In brief

A WebAssembly (WASM) module is a file with functions that a browser, Node.js or a separate runtime executes. This module shows what it consists of and how two sides exchange data.

## Key ideas

- The file does not depend on a processor or a system.
- Only numbers pass through the border.
- **Linear memory** is an array of bytes that both sides see.
- **Imports** are everything a module can do outside.
- An error inside is a **trap**: the call is stopped, the host is intact.

## Minimal example

`src/lib.rs`:

```rust
/// The price of a line of the order in kopecks.
#[unsafe(no_mangle)]
pub extern "C" fn total(price: u32, count: u32) -> u32 {
    price * count
}

/// A place in the memory of the module where JavaScript puts the prices.
static mut PRICES: [u32; 100] = [0; 100];

#[unsafe(no_mangle)]
pub extern "C" fn prices() -> *mut u32 {
    &raw mut PRICES as *mut u32
}

#[unsafe(no_mangle)]
pub extern "C" fn sum(count: usize) -> u32 {
    // SAFETY: the module has one thread, and JavaScript does not write during the call.
    let prices = unsafe { &*(&raw const PRICES) };
    prices[..count].iter().sum()
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
cp target/wasm32-unknown-unknown/release/price.wasm .
wasm-tools print price.wasm | grep -E "^  \(export"
```

```text
  (export "memory" (memory 0))
  (export "prices" (func $prices))
  (export "sum" (func $sum))
  (export "total" (func $total))
```

## When to use it and when not

| Task | Does it fit |
|---|---|
| computing, parsing, images, encryption | yes |
| one code on a server and in a browser | yes |
| plugins of others that are not trusted | yes |
| buttons and forms on an ordinary page | no: JavaScript is simpler |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what a module is, calling a function, linear memory |
| [2. Advanced](advanced.en.md) | imports, memory growth, traps, type limits |
| [3. Expert](expert.en.md) | the structure of a file, the stack machine, features, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 01-wasm-model level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 01-wasm-model level 6` |

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [The border with another language](../../../rust-systems/modules/04-ffi/overview.en.md)
- [WebAssembly in Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)
