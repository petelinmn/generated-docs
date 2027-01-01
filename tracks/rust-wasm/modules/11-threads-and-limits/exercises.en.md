---
title: "Exercises: 11 · Threads and limits"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Threads and limits

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Work in pieces

**Task:** without a Worker count prime numbers up to two million, showing a progress bar. No more than 8 ms per frame.

<details>
<summary>Hint</summary>


The state is in a structure, the function returns a percent.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "slices"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
web-time = "1"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;
use web_time::{Duration, Instant};

/// Long work that can be stopped and continued: the state lives between calls.
#[wasm_bindgen]
pub struct Job { next: u32, limit: u32, found: u32 }

#[wasm_bindgen]
impl Job {
    #[wasm_bindgen(constructor)]
    pub fn new(limit: u32) -> Self { Self { next: 2, limit, found: 0 } }

    /// Works no longer than `ms` and returns the percent done.
    pub fn work(&mut self, ms: u32) -> u32 {
        let end = Instant::now() + Duration::from_millis(ms.into());
        while self.next < self.limit {
            // The clock is a call into JavaScript: look at it once in 256 steps.
            if self.next % 256 == 0 && Instant::now() >= end { break; }
            let n = self.next;
            self.found += u32::from((2..).take_while(|d| d * d <= n).all(|d| n % d != 0));
            self.next += 1;
        }
        (u64::from(self.next) * 100 / u64::from(self.limit.max(1))) as u32
    }

    #[wasm_bindgen(getter)]
    pub fn found(&self) -> u32 { self.found }
}
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<progress max="100" value="0"></progress>
<script type="module">
  import init, { Job } from './pkg/slices.js'
  await init()
  const job = new Job(2_000_000)
  const bar = document.querySelector('progress')
  let frames = 0
  const step = () => {
    bar.value = job.work(8) // at most 8 ms, then the page lives
    frames++
    if (bar.value < 100) requestAnimationFrame(step)
    else console.log(job.found, 'found, more than 10 frames:', frames > 10)
  }
  step()
</script>
```

```text
148933 found, more than 10 frames: true
```

The clock is asked once in 256 steps: it is a call into JavaScript. The same technique lets one add a "Cancel" button.


</details>

## 2. Choose the way

**Task:** for every case choose the page, a Worker, a pool or Rayon: a) a discount while typing; b) search over 50 000 goods; c) shrinking 200 photos; d) computing a route on one graph of 1 GB.

<details>
<summary>Hint</summary>


Time, the number of parts, whether the data are common.


</details>

<details>
<summary>Solution</summary>

a) The page: microseconds. b) One Worker with an index that lives in it. c) A pool: photos are independent, buffers are passed without a copy. d) Shared memory: a copy of the graph for every Worker does not fit into 4 GB per instance and the memory of a phone. But first ask whether its place is on a server.

</details>

## 3. Find the reason

**Task:** in the pool the whole loading hangs after one bad photo. Why, and how to fix it?

<details>
<summary>Hint</summary>


What returns a worker into the list of free ones?


</details>

<details>
<summary>Solution</summary>

A panic in a Worker does not send a message: `onmessage` was not called, the worker did not return to `#free`, and the `Promise` is not finished.

The fix: `worker.onerror` rejects the task with the saved `id`, finishes this Worker with `terminate()` and starts a new one, because after a panic an instance cannot be trusted. Expected errors ("not a picture") are returned with an ordinary message with a field `error`.

</details>
