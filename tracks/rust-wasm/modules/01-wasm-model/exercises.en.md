---
title: "Exercises: 01 · The WebAssembly model"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · The WebAssembly model

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A discount for the whole price list

**Task:** JavaScript gives an array of prices and a percent, the module changes the prices in place. Wrong data must not bring the instance down.

<details>
<summary>Hint</summary>


Tell JavaScript separately how many places there are.


</details>

<details>
<summary>Solution</summary>


`src/lib.rs`:

```rust
/// 256 pairs "name length, price" would be too much: the exercise keeps only prices.
static mut CELLS: [u32; 256] = [0; 256];

#[unsafe(no_mangle)]
pub extern "C" fn cells() -> *mut u32 {
    &raw mut CELLS as *mut u32
}

#[unsafe(no_mangle)]
pub extern "C" fn capacity() -> usize {
    256
}

/// Takes a discount off each price in place. Returns false instead of a trap.
#[unsafe(no_mangle)]
pub extern "C" fn apply(count: usize, percent: u32) -> bool {
    // SAFETY: one thread, JavaScript does not touch the memory during the call.
    let cells = unsafe { &mut *(&raw mut CELLS) };
    let Some(cells) = cells.get_mut(..count).filter(|_| percent <= 100) else { return false };
    for price in cells {
        *price -= *price * percent / 100;
    }
    true
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/ex01.wasm'))
const { cells, capacity, apply, memory } = instance.exports

function discount(prices, percent) {
  if (prices.length > capacity()) throw new RangeError('too many prices')
  const view = new Uint32Array(memory.buffer, cells(), prices.length)
  view.set(prices)
  if (!apply(prices.length, percent)) throw new RangeError('bad discount')
  return [...view] // a copy: the view would change at the next call
}

console.log(discount([450, 900, 300], 10))
try { discount([450], 101) } catch (e) { console.log(e.message) }
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
[ 405, 810, 270 ]
bad discount
```

The border is the place for checks: the length and the percent come from code that Rust does not control. `get_mut(..count)` returns `None` instead of a panic.


</details>

## 2. Whom to trust

**Task:** a partner sent `tax.wasm`. How to find out what it can do without running it? What cannot be found out?

<details>
<summary>Hint</summary>


Imports and exports are seen at once.


</details>

<details>
<summary>Solution</summary>

`WebAssembly.Module.imports(module)` or `wasm-tools print`. If there are no imports, the module has neither network nor page.

One cannot find out whether it stops: an endless loop takes the thread. So other people's code is run in a Web Worker or in a runtime with a time limit.

</details>

## 3. Read WAT

**Task:** what does the function compute?

```wat
(func (param $a i32) (param $b i32) (result i32)
  local.get $a
  local.get $b
  local.get $a
  local.get $b
  i32.gt_u
  select)
```

<details>
<summary>Hint</summary>


`select` takes a condition and two values: if the condition is not zero, the first.


</details>

<details>
<summary>Solution</summary>

The maximum of two unsigned numbers: `if a > b { a } else { b }`. There is no branch, so the processor has nothing to guess.

</details>
