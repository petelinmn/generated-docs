---
title: "02 · The first module in a browser: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · The first module in a browser: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A string there and back

A string in JavaScript is UTF-16 in the browser's memory, in Rust it is UTF-8 in linear memory. It is recoded and copied:

`src/lib.rs`:

```rust
use std::alloc::{Layout, alloc, dealloc};

/// JavaScript asks for a place where it will write its bytes.
#[unsafe(no_mangle)]
pub extern "C" fn take(size: usize) -> *mut u8 {
    let Ok(layout) = Layout::array::<u8>(size.max(1)) else { return std::ptr::null_mut() };
    unsafe { alloc(layout) } // SAFETY: the size is not zero
}

/// # Safety
/// `place` came from `take(size)` and is given back once.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn give(place: *mut u8, size: usize) {
    unsafe { dealloc(place, Layout::array::<u8>(size.max(1)).unwrap()) }
}

/// Takes ownership of the text. Returns the address and the length packed into one number.
///
/// # Safety
/// `place` came from `take(size)`, all `size` bytes are written.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn label(place: *mut u8, size: usize, price: u32) -> u64 {
    let bytes = unsafe { Vec::from_raw_parts(place, size, size.max(1)) };
    let name = String::from_utf8_lossy(&bytes);
    let answer = format!("{}: {}.{:02}", name.to_uppercase(), price / 100, price % 100).into_boxed_str();
    let size = answer.len() as u64;
    let place = Box::into_raw(answer) as *mut u8 as u64; // JavaScript frees it with `give`
    place << 32 | size
}
```

`label.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/text.wasm'))
const wasm = instance.exports

export function label(name, price) {
  const bytes = new TextEncoder().encode(name) // UTF-8, as in Rust
  const place = wasm.take(bytes.length)
  new Uint8Array(wasm.memory.buffer, place, bytes.length).set(bytes)

  const packed = wasm.label(place, bytes.length, price) // the name now belongs to Rust
  const [at, size] = [Number(packed >> 32n), Number(packed & 0xffffffffn)]
  const answer = new TextDecoder().decode(new Uint8Array(wasm.memory.buffer, at, size))
  wasm.give(at, size) // the answer belongs to us: give it back
  return answer
}

console.log(label('сенча', 45000))
const before = wasm.memory.buffer.byteLength
for (let i = 0; i < 100_000; i++) label('oolong', i)
console.log('the memory has not grown:', wasm.memory.buffer.byteLength === before)
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node label.mjs
```

```text
СЕНЧА: 450.00
the memory has not grown: true
```

Step by step:

1. JavaScript asks for a place: `take(10)`.
2. It puts the bytes. `TextEncoder` gives UTF-8.
3. `label` takes this place into ownership: `Vec::from_raw_parts`. Rust frees it.
4. The answer is a new string. It is given away through `Box::into_raw`: now it is nobody's.
5. JavaScript reads it and returns the place through `give`.

The contract about ownership is written nowhere in types, only in comments. A mistake is a leak or a double free **inside** the module. The check with a hundred thousand calls shows that there is no leak.

`from_utf8_lossy` instead of `unchecked`: the bytes came from outside.

This is exactly the code that `wasm-bindgen` writes for you.

## Two answers at once

A function with `extern "C"` returns one number. Here an address and a length are packed into a `u64`. Other ways: leave the answer inside and give it with two functions (see the [exercise](exercises.en.md)) or write the pair at an address given by JavaScript.

## A panic message

`RuntimeError: unreachable` says nothing. The text of the panic exists, but there is nowhere to print it. We give a function:

`src/lib.rs`:

```rust
use std::panic;

#[link(wasm_import_module = "env")]
unsafe extern "C" {
    fn report(text: *const u8, size: usize);
}

#[unsafe(no_mangle)]
pub extern "C" fn start() {
    panic::set_hook(Box::new(|info| {
        let text = info.to_string();
        unsafe { report(text.as_ptr(), text.len()) } // SAFETY: the text lives during the call
    }));
}

#[unsafe(no_mangle)]
pub extern "C" fn price(index: usize) -> u32 {
    [450, 900, 300][index]
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

let memory
const env = {
  report: (at, size) => console.log('Rust says:', new TextDecoder().decode(new Uint8Array(memory.buffer, at, size))),
}
const { instance } = await WebAssembly.instantiate(
  await readFile('target/wasm32-unknown-unknown/release/shop.wasm'), { env })
memory = instance.exports.memory
instance.exports.start()

try {
  instance.exports.price(7)
} catch (e) {
  console.log(e.name + ':', e.message)
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
Rust says: panicked at src/lib.rs:18:5:
index out of bounds: the len is 3 but the index is 7
RuntimeError: unreachable
```

The import gets into the object before the memory is known, so `memory` is filled after the instance is created.

## Size

`Cargo.toml`:

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[profile.release]
opt-level = "z"     # smaller, even if slower
lto = true
codegen-units = 1
panic = "abort"
```

```bash
cargo build -q --target wasm32-unknown-unknown
cargo build -q --release --target wasm32-unknown-unknown
wc -c target/wasm32-unknown-unknown/{debug,release}/shop.wasm | head -2
wasm-opt -Oz --strip-debug --strip-producers --strip-target-features target/wasm32-unknown-unknown/release/shop.wasm -o shop.wasm && wc -c shop.wasm
```

```text
1665787 target/wasm32-unknown-unknown/debug/shop.wasm
    352 target/wasm32-unknown-unknown/release/shop.wasm
79 shop.wasm
```

- A debug build carries `std`, names and information for a debugger.
- In `release` almost nothing is left of a function with numbers: there is no panic in it, and the handler is thrown away.
- As soon as `format!` or indexes appear, tens of kilobytes are added. Details are in [module 09](../09-size-and-performance/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `name.length` instead of the length in bytes | cut Cyrillic | `bytes.length` |
| `memory.buffer` before `take` | a detached buffer | after |
| `dealloc` with another size | a spoiled heap | the same size |
| `CString` for passing | a zero inside the text | an address and a length |

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [HTTP cache](../../../web-platform/modules/16-caching-and-service-workers/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [MDN: TextEncoder](https://developer.mozilla.org/en-US/docs/Web/API/TextEncoder)
- [std::panic::set_hook](https://doc.rust-lang.org/std/panic/fn.set_hook.html)
- [Binaryen: wasm-opt](https://github.com/WebAssembly/binaryen)
