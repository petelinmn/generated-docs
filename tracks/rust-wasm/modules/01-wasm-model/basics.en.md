---
title: "01 · The WebAssembly model: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · The WebAssembly model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [modules and crates](../../../rust/modules/06-modules-and-crates/overview.en.md), basics of [JavaScript](../../../javascript/overview.en.md) · **Time:** ~40 min

## What this module is about

A shop computes the price of an order on a server and wants to show the same price on a page at once, without a request. Writing the computation a second time in JavaScript means getting two different prices one day. Rust can be built into a file that a browser executes. By the end of the module the reader can:

- explain what a module, an instance and linear memory are;
- build a function and call it from JavaScript;
- pass an array having only numbers.

## Model: a craftsman behind glass

Imagine a craftsman in a closed room with a glass wall. They are given notes **with numbers** and hand back a note with a number. In the room there is a long table with numbered places: this is memory. Through a small window the table can be reached from outside too. There is no telephone in the room until one is installed.

```mermaid
flowchart LR
  subgraph W["instance of a module"]
    F["functions"] --> M["linear memory<br>bytes 0, 1, 2 …"]
  end
  J["JavaScript"] -->|"total(450, 3)"| F
  J <-->|"memory.buffer"| M
  F -->|"only imports"| J
```

- A **module** is a compiled file, like a class.
- An **instance** is a module with a memory of its own, like an object. Many can be created.

## Preparation

```bash
rustup target add wasm32-unknown-unknown
```

In the name of the target: 32-bit addresses, an unknown vendor, an unknown system, that is, none. Node.js and `wasm-tools` are needed too.

`Cargo.toml`:

```toml
[package]
name = "price"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]
```

`cdylib` orders a file that someone outside loads.

## The first call

The code is in the [overview](overview.en.md). `extern "C"` fixes the way arguments are passed, `no_mangle` keeps the name. The last command prints what is seen from outside: the memory and three functions.

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('price.wasm'))
const { total, prices, sum, memory } = instance.exports

console.log(total(450, 3))

// The same bytes are seen by both sides.
const cells = new Uint32Array(memory.buffer, prices(), 100)
cells.set([450, 900, 300])
console.log(sum(3), 'at address', prices() > 0)
```

```bash
node call.mjs
```

```text
1350
1650 at address true
```

1. `instantiate` checks the file, compiles it and creates an instance.
2. `total(450, 3)` is an ordinary function call, without a server and without copies.
3. An array cannot be passed like this: a WASM function has only numbers.

## An array through memory

`prices()` returns an address, just a number, a place on the table. JavaScript creates a **view** (`Uint32Array`) of the same memory from this address and puts three prices. Then it tells the function how many there are.

Neither side knows about the types of the other. Write `Float32Array`, and there is no error, there are wrong numbers.

All passing of strings and structures works like this. In [module 02](../02-first-module/overview.en.md) it is done by hand, and from the third one `wasm-bindgen` takes this work over.

## When to use

| | WASM | JavaScript | A server |
|---|---|---|---|
| speed of computing | high, steady | high after warming up | any |
| access to the page | through JavaScript | direct | none |
| ready Rust code | yes | rewrite | yes |
| delay | none | none | the network |

**Does not fit:** hiding an algorithm. Everyone downloads the file, and it can be taken apart.

## Try it yourself

<details>
<summary>Pass a string `'450'` to `total`.</summary>


JavaScript turns it into a number: the answer is 1350. There is no type check at the border.


</details>

<details>
<summary>What happens with `sum(200)`?</summary>


A panic in Rust: the slice is shorter. For JavaScript it is an exception `RuntimeError`.


</details>

## Beginner mistakes

- ❌ Expecting a function to take an array or a string → ✅ an address and a length.
- ❌ `println!` in `wasm32-unknown-unknown` → ✅ it is silent: there is nowhere to print.
- ❌ Building without `--release` → ✅ the file is thousands of times bigger.
- ❌ Forgetting `crate-type` → ✅ without `cdylib` there is no `.wasm` file.

## Summary

- A module is code, an instance is code with memory.
- Numbers go through the border, the rest lies in shared memory.
- Without imports a module can do nothing but compute.

**Next:** the same function on a real page and the first strings are in [module 02](../02-first-module/overview.en.md).

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [The border with another language](../../../rust-systems/modules/04-ffi/overview.en.md)
- [WebAssembly in Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)

## Sources

- [MDN: WebAssembly concepts](https://developer.mozilla.org/en-US/docs/WebAssembly/Guides/Concepts)
- [rustc: wasm32-unknown-unknown](https://doc.rust-lang.org/rustc/platform-support/wasm32-unknown-unknown.html)
- [WebAssembly specification](https://webassembly.github.io/spec/core/)
