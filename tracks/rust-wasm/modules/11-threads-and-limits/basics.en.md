---
title: "11 · Threads and limits: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# 11 · Threads and limits: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Web APIs from Rust](../04-web-apis/overview.en.md) · **Time:** ~40 min

## What this module is about

Code builds, passes tests and panics on the site: there is no `Instant::now()`, a thread cannot be created. By the end of the module the reader can:

- name what a browser lacks and what replaces it;
- move long computing into a Worker;
- split work into parts if a Worker does not fit.

## Model: one cashier

A page has one cashier. They take clicks, draw and run your code. While they count the yearly report, the queue stands. A Web Worker is a bookkeeper in the next room: a task is passed as a note, and the answer comes as a note.

```mermaid
sequenceDiagram
  participant P as page
  participant W as Worker
  P->>W: postMessage({ from, limit })
  Note over P: draws frames
  Note over W: primes() in its own .wasm
  W->>P: postMessage({ answer })
```

## Preparation

`Cargo.toml`:

```toml
[package]
name = "work"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

## What is missing

The code is in the [overview](overview.en.md). `std` was built because the compiler does not know where the file will run. A refusal comes at the call.

| Missing | Replacement in a browser |
|---|---|
| files | `fetch`, `localStorage`, IndexedDB, OPFS |
| TCP | `fetch`, WebSocket |
| `thread::spawn` | a Web Worker |
| `Instant`, `SystemTime` | the crate `web-time` |
| `thread::sleep` | `setTimeout`, `gloo-timers` |
| random numbers in `rand` | `getrandom` with the feature `wasm_js` |

`Instant` is more dangerous than the others: it does not return an error but panics. Most often it is called by someone else's crate.

## Long work

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

/// Long work: how many numbers below `limit` are prime.
#[wasm_bindgen]
pub fn primes(from: u32, limit: u32) -> u32 {
    (from.max(2)..limit).filter(|n| (2..).take_while(|d| d * d <= *n).all(|d| n % d != 0)).count() as u32
}
```

A Worker loads **its own** instance of the same `.wasm`:

`worker.js`:

```js
import init, { primes } from './pkg/work.js'

const ready = init() // an instance of its own, with its own memory
onmessage = async ({ data: { id, from, limit } }) => {
  await ready
  postMessage({ id, answer: primes(from, limit) })
}
```

The page measures the longest pause between frames:

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  import init, { primes } from './pkg/work.js'
  await init()

  // The longest pause between two frames while `work` goes on.
  async function pause(work) {
    let last = performance.now(), longest = 0, going = true
    const frame = () => {
      longest = Math.max(longest, performance.now() - last)
      last = performance.now()
      if (going) requestAnimationFrame(frame)
    }
    requestAnimationFrame(frame)
    await new Promise((ok) => setTimeout(ok, 50))
    const answer = await work()
    await new Promise((ok) => setTimeout(ok, 50))
    going = false
    return [answer, longest]
  }

  const worker = new Worker('worker.js', { type: 'module' })
  const ask = (from, limit) => new Promise((ok) => {
    worker.onmessage = ({ data }) => ok(data.answer)
    worker.postMessage({ id: 1, from, limit })
  })

  const LIMIT = 3_000_000
  const [a, here] = await pause(() => primes(0, LIMIT))
  const [b, there] = await pause(() => ask(0, LIMIT))
  console.log(a, b)
  console.log('on the page: the pause is over 200 ms:', here > 200)
  console.log('in a worker: under 100 ms:', there < 100)
</script>
```

```text
216816 216816
on the page: the pause is over 200 ms: true
in a worker: under 100 ms: true
```

The answer is the same. But in the first case the page did not draw and did not answer clicks during the whole computing.

## When to use

| | on the page | a Worker | parts by frames | a server |
|---|---|---|---|---|
| the page lives | no | yes | yes | yes |
| access to the DOM | yes | no | yes | no |
| data | in place | copied | in place | over the network |
| when | up to 10 ms | long computing | the DOM is needed or there is no Worker | big data |

**Does not fit:** a Worker for a millisecond of computing: the start and messages cost more.

## Try it yourself

<details>
<summary>Call a function with `web_sys::window()` in a Worker.</summary>


It returns `None`: there is no window there.


</details>

<details>
<summary>Send two tasks to a Worker at once.</summary>


It does them in turn. `id` in the answer tells which belongs to what.


</details>

## Beginner mistakes

- ❌ An `async fn` "not to disturb the page" → ✅ computing without an `.await` takes the thread anyway.
- ❌ A new Worker for every click → ✅ one created in advance.
- ❌ Expecting a Worker to see the cart of the page → ✅ pass the data.
- ❌ `std::time::Instant` → ✅ `web_time::Instant`.

## Summary

- A build does not mean that a function exists.
- There is one thread per page, the rest is a Worker.
- A Worker means its own instance and messages.

**Next:** the roadmap is complete. The same Rust without an operating system is in the track [Rust for embedded systems](../../../rust-embedded/overview.en.md).

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Atomics](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [Using Web Workers](https://developer.mozilla.org/en-US/docs/Web/API/Web_Workers_API/Using_web_workers)
- [wasm32-unknown-unknown](https://doc.rust-lang.org/rustc/platform-support/wasm32-unknown-unknown.html)
- [web-time](https://docs.rs/web-time/latest/web_time/)
