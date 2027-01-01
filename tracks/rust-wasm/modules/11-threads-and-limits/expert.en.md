---
title: "11 · Threads and limits: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# 11 · Threads and limits: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Rayon in a browser

Rust threads on top of Workers and shared memory. Nightly is needed: the standard library is rebuilt with atomics.

`Cargo.toml`:

```toml
[package]
name = "report"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
rayon = "1"
wasm-bindgen = "0.2.132"
wasm-bindgen-rayon = { version = "1.3", features = ["no-bundler"] }
```

`.cargo/config.toml`:

```toml
[build]
target = "wasm32-unknown-unknown"

[target.wasm32-unknown-unknown]
rustflags = [
  "-C", "target-feature=+atomics",
  "-C", "link-arg=--shared-memory",
  "-C", "link-arg=--max-memory=1073741824",
  "-C", "link-arg=--import-memory",
  "-C", "link-arg=--export=__wasm_init_tls",
  "-C", "link-arg=--export=__tls_size",
  "-C", "link-arg=--export=__tls_align",
  "-C", "link-arg=--export=__tls_base",
]

[unstable]
build-std = ["std", "panic_abort"] # std is compiled again, with atomics
```

`src/lib.rs`:

```rust
use rayon::prelude::*;
use wasm_bindgen::prelude::*;

pub use wasm_bindgen_rayon::init_thread_pool; // starts Web Workers with shared memory

fn is_prime(n: u32) -> bool {
    n > 1 && (2..).take_while(|d| d * d <= n).all(|d| n % d != 0)
}

#[wasm_bindgen]
pub fn one_thread(limit: u32) -> usize { (0..limit).filter(|n| is_prime(*n)).count() }

#[wasm_bindgen]
pub fn all_threads(limit: u32) -> usize { (0..limit).into_par_iter().filter(|n| is_prime(*n)).count() }
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  import init, { initThreadPool, one_thread, all_threads } from './pkg/report.js'
  await init()
  await initThreadPool(4)
  const time = (work) => { const s = performance.now(); const a = work(); return [a, performance.now() - s] }
  time(() => all_threads(100_000)) // warm up
  const [a, one] = time(() => one_thread(3_000_000))
  const [b, four] = time(() => all_threads(3_000_000))
  console.log(a === b, 'four threads are at least 2 times faster:', one > four * 2)
</script>
```

The build is `cargo +nightly build --release`, then `wasm-bindgen --target web`. On an isolated page:

```text
true four threads are at least 2 times faster: true
```

`initThreadPool` starts Workers, each loads the same module with the same memory and a stack of its own. The versions of `wasm-bindgen`, `wasm-bindgen-rayon` and nightly are tied closely: pin all three.

A long `into_par_iter` on a page still takes its thread. The whole computing is started from a Worker.

## Threads in WASI

The target `wasm32-wasip1-threads` builds, but there is nothing left to run the file with:

`src/main.rs`:

```rust
use std::{sync::atomic::{AtomicU64, Ordering::Relaxed}, thread};

fn main() {
    let prices: Vec<u64> = (1..=1000).collect();
    let total = AtomicU64::new(0);
    thread::scope(|s| {
        for part in prices.chunks(250) {
            let total = &total;
            s.spawn(move || total.fetch_add(part.iter().sum(), Relaxed));
        }
    });
    println!("{}", total.into_inner());
}
```

```bash
cargo build -q --release --target wasm32-wasip1-threads
wasmtime run -W threads,shared-memory -S threads target/wasm32-wasip1-threads/release/threads.wasm
```

```text
Error: the `-Sthreads` flag is no longer supported
```

The experiment `wasi-threads` is closed: threads inside WebAssembly itself (shared-everything threads) are being developed instead. On a server parallelism comes from several instances.

## Limits

| What | Value |
|---|---|
| address | 32 bits, up to 4 GB |
| memory page | 64 KB |
| `memory64` | is in the standard 3.0, Rust: the target `wasm64-unknown-unknown`, without a ready `std` |
| stack of Rust | 1 MB by default, `-C link-arg=-zstack-size=…` |
| returning memory to the system | none |
| dynamic code (a JIT inside) | only through a new module |

## What is coming

| Feature | What it gives |
|---|---|
| exception handling | `catch_unwind` and destructors at a panic |
| JSPI | waiting for a `Promise` from synchronous code |
| garbage collector (WasmGC) | small files for Kotlin, Dart; Rust does not need it |
| tail calls | fast interpreters |
| asynchronous components | parallel input and output in WASI |

## Gotchas

- **Stack overflow** in Rust goes to the beginning of memory and does not always become a neat trap: enlarge the stack for deep recursion.
- **`usize` in saved data**: 4 bytes here, 8 on a server. Write `u32` or `u64`.
- **A `Mutex` on a page** tries to wait when threads argue and throws an exception.
- **The number of cores** `hardwareConcurrency` on a phone is deceptive: half of them are slow.
- **`static mut` and shared memory** are the same races as everywhere.
- **A hidden tab** slows timers and frames down, a Worker goes on working.

## Interview questions

<details>
<summary>Does WebAssembly have threads?</summary>


It has shared memory and atomics; the threads are created by the host, in a browser they are Workers.


</details>

<details>
<summary>Why does a page freeze?</summary>


Computing takes the only thread.


</details>

<details>
<summary>Does `async` help?</summary>


No if there is no waiting inside.


</details>

<details>
<summary>Why COOP and COEP?</summary>


They isolate a page so that shared memory does not help timing attacks.


</details>

<details>
<summary>Why does `Instant::now()` panic?</summary>


The target has no system that would give a clock.


</details>

<details>
<summary>Why is `usize` 32-bit?</summary>


An address of linear memory is 32 bits.


</details>

<details>
<summary>How to pass a big array without a copy?</summary>


By transferring the ownership of an `ArrayBuffer` or with shared memory.


</details>

<details>
<summary>When is Rayon needed and not a pool of Workers?</summary>


When parts work on common data.


</details>

<details>
<summary>Can memory be returned to the system?</summary>


Only by finishing the instance.


</details>

<details>
<summary>How to do long work without a Worker?</summary>


In parts of a few milliseconds between frames.


</details>

## Code review checklist

- Computing longer than 10 ms does not go on the page.
- A Worker has its error handled and is terminated.
- There is no `std::time` and `thread` in code for a browser.
- Saved formats do not depend on `usize`.
- Isolation of the page was checked with external widgets.
- The versions of nightly and `wasm-bindgen-rayon` are pinned.

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Atomics](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [wasm-bindgen-rayon](https://github.com/RReverser/wasm-bindgen-rayon)
- [Parallel raytracing, wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/examples/raytrace.html)
- [WebAssembly proposals](https://github.com/WebAssembly/proposals)
