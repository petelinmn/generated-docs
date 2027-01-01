---
title: "07 · The component model: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · The component model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [WASI](../06-wasi/overview.en.md) · **Time:** ~40 min

## What this module is about

An ordinary WebAssembly module can pass numbers. The agreement "address, length, who frees" is different for every pair of languages. The component model writes it down once for everyone. By the end of the module the reader can:

- describe the interface of a discount in WIT;
- write a component in Rust;
- call it from the command line.

## Model: a socket and a plug

WIT is a drawing of a socket. One workshop makes the socket by it, another makes the plug, and they fit although the masters have never met. What the plug is made of inside does not matter to the socket.

```mermaid
flowchart LR
  W["shop.wit"] --> A["a plugin in Rust<br>export rules"]
  W --> B["the shop<br>import rules"]
  A --- B
```

An **export** is what a component can do, an **import** is what it needs.

## Preparation

The target `wasm32-wasip2` and Wasmtime come from the previous module. `wasm-tools` is needed too:

```bash
cargo install wasm-tools
```

`Cargo.toml`:

```toml
[package]
name = "discount"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wit-bindgen = "0.64.1"
```

## The description

The file `wit/shop.wit` is shown in the [overview](overview.en.md).

| WIT | Rust |
|---|---|
| `enum kind { green, black }` | `enum Kind { Green, Black }` |
| `record line { … }` | `struct Line` |
| `variant refusal { too-many(u32) }` | `enum Refusal { TooMany(u32) }` |
| `list<line>` | `Vec<Line>` |
| `option<u32>`, `result<u32, refusal>` | `Option<u32>`, `Result<u32, Refusal>` |
| `string` | `String` |

An `interface` gathers types and functions, a `world` says what a component gives and what it asks for.

## The implementation

`generate!` reads the folder `wit/` and creates a trait `Guest`, the list of what has to be written. If a function is forgotten or a type is wrong, it does not build. `export!` connects the implementation.

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/discount.wasm .
wasm-tools component wit discount.wasm | head -12
```

```text
package root:component;

world root {
  import wasi:io/poll@0.2.12;
  import wasi:clocks/monotonic-clock@0.2.12;
  import wasi:clocks/wall-clock@0.2.12;
  import wasi:io/error@0.2.12;
  import wasi:io/streams@0.2.12;
  import wasi:cli/stdout@0.2.12;
  import wasi:cli/stderr@0.2.12;
  import wasi:cli/stdin@0.2.12;
  import wasi:cli/environment@0.2.12;
```

The interface is read from the ready file: documentation does not get lost.

The command `--invoke` in the [overview](overview.en.md) called the function with a real list of records and showed answers of three kinds.

## When to use

| | components | `wasm-bindgen` | C ABI |
|---|---|---|---|
| languages | Rust, C, Go, JS, Python, C# | Rust and JavaScript | almost all |
| types | records, variants, lists | classes, JS objects | numbers and pointers |
| isolation | each has its own memory | its own memory | none |
| a browser | through `jco` | yes | no |

**Does not fit:** a hot loop with millions of small calls. Every string and list is copied.

## Try it yourself

<details>
<summary>Add a value `white` to `kind` without changing the Rust code.</summary>


It builds: there is no `match` over all kinds in the code. With a `match` the compiler would demand a branch.


</details>

<details>
<summary>Call `total` with `kind: red`.</summary>


Wasmtime refuses before the call: there is no such value in the description.


</details>

## Beginner mistakes

- ❌ `too_many` in WIT → ✅ `too-many`: words with a hyphen.
- ❌ Building for `wasm32-unknown-unknown` → ✅ `wasm32-wasip2`, it gives a component at once.
- ❌ A `bin` instead of a `cdylib` → ✅ `crate-type = ["cdylib"]`.
- ❌ An error as a string for all cases → ✅ a `variant` so that the caller can tell them apart.

## Summary

- WIT is a contract that all languages understand.
- A component carries its description with it.
- In Rust the contract becomes a trait.

**Next:** running someone else's plugins inside your own program is in [module 08](../08-embedding/overview.en.md).

## Related materials

- [WASI](../06-wasi/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [FFI in Rust](../../../rust-systems/modules/04-ffi/overview.en.md)

## Sources

- [Component Model](https://component-model.bytecodealliance.org/)
- [WIT](https://component-model.bytecodealliance.org/design/wit.html)
- [wit-bindgen](https://docs.rs/wit-bindgen/latest/wit_bindgen/)
