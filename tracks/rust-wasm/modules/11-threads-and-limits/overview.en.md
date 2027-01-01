---
title: "11 · Threads and limits"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 11-threads-and-limits
part: 3
levels: [1, 2, 3, 4]
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# 11 · Threads and limits

🌐 [Русский](overview.ru.md) · **English**

> The page froze for half a second while Rust was computing. In a Web Worker the same work did not delay a single frame.

## In brief

The module gathers the limits of WebAssembly and shows how to live with them: work in a Worker, shared memory, a pool, parallel Rayon.

## Key ideas

- `std` builds whole, but files, network and threads answer `Unsupported`.
- Long work goes into a Web Worker.
- A Worker gets data by messages, each has memory of its own.
- Shared memory exists but requires headers of the site and a special Rust build.
- `usize` is 32-bit, memory is up to 4 GB.

## Minimal example

`src/lib.rs`:

```rust
use std::{fs, net::TcpStream, thread};
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
pub fn ask() -> Vec<String> {
    vec![
        format!("file: {:?}", fs::read("price.txt").map_err(|e| e.kind())),
        format!("network: {:?}", TcpStream::connect("127.0.0.1:80").map(|_| ()).map_err(|e| e.kind())),
        format!("thread: {:?}", thread::Builder::new().spawn(|| ()).map(|_| ()).map_err(|e| e.kind())),
        format!("usize: {} bits", usize::BITS),
    ]
}

#[wasm_bindgen]
pub fn clock() -> bool {
    std::time::Instant::now().elapsed().is_zero() // there is no clock: a panic
}

#[wasm_bindgen]
pub fn good_clock() -> bool {
    web_time::Instant::now().elapsed().as_secs() < 1 // asks performance.now()
}
```

`main.mjs`:

```js
import { ask, clock, good_clock } from './pkg/lack.js'

console.log(ask().join('\n'))
try { clock() } catch (e) { console.log('std::time::Instant:', e.message) }
console.log('web_time::Instant:', good_clock())
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/lack.wasm
node main.mjs
```

```text
file: Err(Unsupported)
network: Err(Unsupported)
thread: Err(Unsupported)
usize: 32 bits
std::time::Instant: unreachable
web_time::Instant: true
```

## When to use it and when not

| Case | Means |
|---|---|
| computing longer than 10–20 ms | a Web Worker |
| independent parts | a pool of Workers |
| many threads over the same data | shared memory, Rayon |
| short computing | right on the page |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what WASM lacks, long work and a Web Worker |
| [2. Advanced](advanced.en.md) | shared memory, atomics, a pool of workers |
| [3. Expert](expert.en.md) | isolation headers, WASI threads, the future, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 11-threads-and-limits level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 11-threads-and-limits level 6` |

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Atomics](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)
- [01 · A program without an operating system (Rust embedded)](../../../rust-embedded/modules/01-no-std/overview.en.md)
