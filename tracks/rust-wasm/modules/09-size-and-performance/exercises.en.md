---
title: "Exercises: 09 · Size and speed"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Size and speed

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A price table without needless copies

**Task:** ten thousand prices are raised by a percent and drawn. One copy on the way in, none on the way out. Show the danger of the fast path.

<details>
<summary>Hint</summary>


`js_sys::Float32Array::view` is a window into memory.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "ex09"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
js-sys = "0.3.109"
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

/// The whole work inside: one call for a table instead of a call for a cell.
#[wasm_bindgen]
pub struct Table { prices: Vec<f32> }

#[wasm_bindgen]
impl Table {
    /// Takes the array of JavaScript: one copy.
    #[wasm_bindgen(constructor)]
    pub fn new(prices: Vec<f32>) -> Self { Self { prices } }

    pub fn raise(&mut self, percent: f32) {
        for p in &mut self.prices { *p += *p * percent / 100.0; }
    }

    /// A window into the memory. Invalid after any call that may allocate.
    pub fn view(&self) -> js_sys::Float32Array {
        // SAFETY: JavaScript reads at once and does not keep it.
        unsafe { js_sys::Float32Array::view(&self.prices) }
    }
}
```

`main.mjs`:

```js
import { Table } from './pkg/ex09.js'

const table = new Table(Float32Array.of(450, 900))
table.raise(10)
const view = table.view()
console.log(view.join(' '))

new Table(new Float32Array(10_000_000)) // the memory grew
console.log('the old view has', view.length, 'numbers, a new one', table.view().length)
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/ex09.wasm
node main.mjs
```

```text
495 990
the old view has 0 numbers, a new one 2
```

After memory grew the old window is empty: 0 numbers. That is why `view()` is called anew before every reading and not kept.


</details>

## 2. A size limit in CI

**Task:** the size of the site tripled in a year, and nobody noticed. Write a check.

<details>
<summary>Hint</summary>


The compressed size and a limit in the repository.


</details>

<details>
<summary>Solution</summary>

```bash
size=$(gzip -9 -c pkg/shop_bg.wasm | wc -c)
limit=60000
echo "compressed: $size of $limit"
[ "$size" -le "$limit" ] || { twiggy top -n 15 target/wasm32-unknown-unknown/release/shop.wasm; exit 1; }
```

The limit is changed by a separate change with an explanation. On a failure one sees at once what grew.

</details>

## 3. Is rewriting worth it

**Task:** judge three requests: a) speed up a list of goods that jerks when scrolled; b) speed up resizing of a photo before sending; c) speed up parsing of 2 MB of JSON.

<details>
<summary>Hint</summary>


Where does the time go?


</details>

<details>
<summary>Solution</summary>

a) No: the time goes to the layout of the page, a virtual list and fewer elements help. b) Yes: many numbers, SIMD, one call; plus a Worker. c) Rather no: `JSON.parse` is written in C++ and gives ready objects; a gain is possible if the data stay in Rust and a short result goes outside. First measure.

</details>
