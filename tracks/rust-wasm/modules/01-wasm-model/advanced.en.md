---
title: "01 · The WebAssembly model: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · The WebAssembly model: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Imports

A module cannot find out the time, send a request or read a file. It can only declare which functions it needs:

`src/lib.rs`:

```rust
// Functions that the one who loads the module must give.
#[link(wasm_import_module = "shop")]
unsafe extern "C" {
    safe fn discount(count: u32) -> u32; // percent
    safe fn now() -> f64;
}

#[unsafe(no_mangle)]
pub extern "C" fn total(price: u64, count: u32) -> u64 {
    let full = price * u64::from(count);
    full - full * u64::from(discount(count)) / 100
}

#[unsafe(no_mangle)]
pub extern "C" fn hour() -> u32 {
    (now() / 3_600_000.0) as u32 % 24
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const bytes = await readFile('target/wasm32-unknown-unknown/release/journal.wasm')
const module = await WebAssembly.compile(bytes)
console.log(WebAssembly.Module.imports(module))

const shop = { discount: (count) => (count >= 10 ? 15 : 0), now: () => 15 * 3_600_000 }
const { exports } = await WebAssembly.instantiate(module, { shop })
console.log(exports.total(450n, 2), exports.total(450n, 10), exports.hour()) // u64 is a BigInt

try {
  await WebAssembly.instantiate(module, { shop: { now: shop.now } })
} catch (e) {
  console.log(e.name + ': ' + e.message)
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
[
  { module: 'shop', name: 'now', kind: 'function' },
  { module: 'shop', name: 'discount', kind: 'function' }
]
900n 3825n 15
LinkError: WebAssembly.instantiate(): Import #1 "shop" "discount": function import requires a callable
```

- The list of what is needed is seen **before** the start: `Module.imports`. Someone else's module can be checked without running anything.
- If something was not given, no instance is created.
- A `u64` comes to JavaScript as a `BigInt`.
- `safe fn` inside `unsafe extern` is a promise that the call is harmless with any arguments.

## Numbers at the border

`traps.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('price.wasm'))
const { total, sum } = instance.exports

console.log(total('450', 2.9)) // JavaScript converts arguments to i32
console.log(total(3_000_000_000, 1)) // u32 comes back as a signed number
console.log(total(3_000_000_000, 1) >>> 0) // the cure

try {
  sum(101) // out of the array: a panic in Rust
} catch (e) {
  console.log(e.name + ': ' + e.message)
}
console.log(total(450, 3)) // the instance is still alive
```

```bash
node traps.mjs
```

```text
900
-1294967296
3000000000
RuntimeError: unreachable
1350
```

| Rust | WASM | JavaScript |
|---|---|---|
| `i32`, `u32`, `bool`, `char`, a pointer, `usize` | `i32` | a **signed** number |
| `i64`, `u64` | `i64` | `BigInt` |
| `f32`, `f64` | `f32`, `f64` | a number |
| a structure, `&str`, `Vec` | an address and a length | — |

- The fraction `2.9` silently became two.
- A `u32` above 2³¹ came back negative. `>>> 0` turns it into an unsigned one. `wasm-bindgen` does this itself.

## Traps

A panic in Rust ends with the instruction `unreachable`, and this is a **trap**. Other traps: leaving memory, division by zero, stack overflow.

After a trap the instance is **alive**: the last line shows this. But the function was stopped in the middle, and data might have been left half changed. Destructors did not run. The reliable way is to create a new instance.

## Memory grows

`src/lib.rs`:

```rust
use std::{cell::RefCell, collections::HashMap};

thread_local! { // the module has one thread: an ordinary way to keep a state
    static ORDERS: RefCell<HashMap<u32, Vec<u8>>> = RefCell::default();
}

/// Takes `size` bytes of memory for an order.
#[unsafe(no_mangle)]
pub extern "C" fn keep(id: u32, size: usize) -> *mut u8 {
    ORDERS.with_borrow_mut(|orders| {
        let note = orders.entry(id).or_default();
        note.resize(size, b'.');
        note.as_mut_ptr()
    })
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/grow.wasm'))
const { keep, memory } = instance.exports

const pages = () => memory.buffer.byteLength / 65536
const address = keep(1, 10) // first the call, then `memory.buffer`
const view = new Uint8Array(memory.buffer, address, 10)
console.log(pages(), 'pages, the view has', view.length, 'bytes')

keep(2, 10_000_000) // the memory has to grow
console.log(pages() > 150, 'the old view has', view.length, 'bytes')
console.log(new TextDecoder().decode(new Uint8Array(memory.buffer, address, 10))) // a new view
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
18 pages, the view has 10 bytes
true the old view has 0 bytes
..........
```

Memory grows in pages of 64 KB and does not shrink back. When it grows, the former `ArrayBuffer` is **detached**: the length of old views becomes zero.

Hence the order: first the call that may ask for memory, then `memory.buffer`. Written in one line, `new Uint8Array(memory.buffer, keep(1, 10), 10)` crashes: `memory.buffer` was read before the memory grew.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| keeping a view between calls | zero length | create it again |
| reading a `u32` as it is | a negative number | `>>> 0` |
| using an instance after a trap | a spoiled state | a new instance |
| trusting a length from the other side | reading other data of the module | check with a slice |

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [The border with another language](../../../rust-systems/modules/04-ffi/overview.en.md)
- [WebAssembly in Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)

## Sources

- [MDN: WebAssembly.Memory](https://developer.mozilla.org/en-US/docs/WebAssembly/Reference/JavaScript_interface/Memory)
- [MDN: exported functions](https://developer.mozilla.org/en-US/docs/WebAssembly/Guides/Exported_functions)
- [Reference: link attribute, wasm_import_module](https://doc.rust-lang.org/reference/items/external-blocks.html#the-wasm_import_module-key)
