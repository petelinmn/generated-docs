---
title: "Exercises: 02 · The first module in a browser"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# Exercises: 02 · The first module in a browser

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Without packing into a number

**Task:** a function finds the longest name in a list separated by commas. Return a string without packing an address and a length into a `u64` and without making JavaScript free memory.

<details>
<summary>Hint</summary>


Let the answer live inside the module until the next call.


</details>

<details>
<summary>Solution</summary>


`src/lib.rs`:

```rust
/// Two functions instead of a packed number: the answer is kept inside until the next call.
use std::cell::RefCell;

thread_local! {
    static INPUT: RefCell<Vec<u8>> = RefCell::default();
    static ANSWER: RefCell<String> = RefCell::default();
}

#[unsafe(no_mangle)]
pub extern "C" fn input(size: usize) -> *mut u8 {
    INPUT.with_borrow_mut(|input| {
        input.clear();
        input.resize(size, 0);
        input.as_mut_ptr()
    })
}

/// How many names there are in a list separated by commas; the longest one is the answer.
#[unsafe(no_mangle)]
pub extern "C" fn longest() -> usize {
    let text = INPUT.with_borrow(|input| String::from_utf8_lossy(input).into_owned());
    let name = text.split(',').map(str::trim).max_by_key(|n| n.chars().count()).unwrap_or("");
    ANSWER.set(name.to_owned());
    name.len()
}

#[unsafe(no_mangle)]
pub extern "C" fn answer() -> *const u8 {
    ANSWER.with_borrow(|answer| answer.as_ptr())
}
```

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('target/wasm32-unknown-unknown/release/ex02.wasm'))
const wasm = instance.exports

function longest(names) {
  const bytes = new TextEncoder().encode(names)
  const place = wasm.input(bytes.length) // before memory.buffer: the memory may grow
  new Uint8Array(wasm.memory.buffer, place, bytes.length).set(bytes)
  const size = wasm.longest()
  return new TextDecoder().decode(new Uint8Array(wasm.memory.buffer, wasm.answer(), size))
}

console.log(longest('улун, сенча, пуэр'))
console.log(longest(''))
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
node call.mjs
```

```text
сенча
```

The buffers are used again, there cannot be a leak. The price: the answer has to be read before the next call, and only one is alive at a time.


</details>

## 2. Why it does not work

**Task:** the file is on the server, but the console says `Incorrect response MIME type. Expected 'application/wasm'`. Name two solutions and the better one.

<details>
<summary>Hint</summary>


One is on the server, the other in the code.


</details>

<details>
<summary>Solution</summary>

The better one is to set the server up: in nginx `application/wasm wasm;` in `mime.types`. Then streaming compilation and the code cache work.

The spare one is `const bytes = await (await fetch(url)).arrayBuffer(); await WebAssembly.instantiate(bytes)`: the type does not matter, but compilation begins after the download.

</details>

## 3. Find the leak

**Task:** the tab grows with every call. Where is the mistake?

```js
const place = wasm.take(bytes.length)
new Uint8Array(wasm.memory.buffer, place, bytes.length).set(bytes)
const ok = wasm.check(place, bytes.length) // extern "C" fn check(place: *const u8, size: usize) -> bool
return ok
```

<details>
<summary>Hint</summary>


Look at the type of the first argument of `check`.


</details>

<details>
<summary>Solution</summary>

`check` takes a `*const u8` and reads through `slice::from_raw_parts`: it does not take ownership. So JavaScript has to return the place: `wasm.give(place, bytes.length)` after the call, better in `finally`.

A useful rule for names: functions that take a buffer and functions that read it should be told apart by name.

</details>
