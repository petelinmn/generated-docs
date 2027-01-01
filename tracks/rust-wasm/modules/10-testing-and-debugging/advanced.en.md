---
title: "10 · Testing and debugging: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Testing and debugging: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A panic that can be read

`Cargo.toml`:

```toml
[package]
name = "panics"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
console_error_panic_hook = "0.1.7"
wasm-bindgen = "0.2.132"

[profile.release]
debug = "line-tables-only" # line numbers in the file
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen(start)]
fn start() {
    console_error_panic_hook::set_once();
}

#[wasm_bindgen]
pub fn price_of(name: &str) -> u32 {
    find_price(name)
}

#[inline(never)]
fn find_price(name: &str) -> u32 {
    [("sencha", 450), ("oolong", 900)].iter().find(|(n, _)| *n == name).expect("the name is in the list").1
}
```

`main.mjs`:

```js
import { price_of } from './pkg/panics.js'

console.error = (text) => console.log(text.split('\n\nStack')[0]) // only the message
console.log(price_of('sencha'))
try {
  price_of('milk')
} catch (e) {
  console.log(e.name + ':', e.message)
  const frames = e.stack.split('\n').filter((l) => l.includes('wasm'))
  console.log(frames.slice(0, 20).find((l) => /find_price/.test(l))?.trim().replace(/wasm:\S+wasm-function/, 'wasm-function'))
}
console.log(price_of('oolong')) // works, but is the state still right?
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/panics.wasm
node main.mjs
```

```text
450
panicked at src/lib.rs:15:73:
the name is in the list
RuntimeError: unreachable
at panics.wasm.panics[31e8cebd890bd9ee]::find_price (wasm-function[37]:0x3f11)
900
```

- Without `set_once()` only the line `RuntimeError: unreachable` would be left.
- With it the file, the line and the text of `expect` come to `console.error`.
- The name `find_price` is seen in the trace: `wasm-bindgen` kept the section `name`.

The last line is a trap. After a panic functions still work, but destructors did not run: locks are taken, changes are half done. Show a message and load the module again.

## A log

| Crate | What it gives |
|---|---|
| `web_sys::console::log_1` | one record |
| `console_log` + `log` | levels and the place in the code |
| `tracing-wasm`, `tracing-web` | spans on the Performance tab |

Print a `JsValue` whole: the console shows an object that can be opened.

## Errors of buyers

A panic handler of your own sends a report to the server:

```rust
std::panic::set_hook(Box::new(|info| {
    console_error_panic_hook::hook(info);
    send_report(&info.to_string()); // navigator.sendBeacon
}));
```

Names of functions are usually removed on a site for the sake of size. Keep a file with debug data next to the build: a line is found by an offset from a report, how is shown at the [expert level](expert.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `unwrap` on data of a page | the whole application is broken | `Result` at the border |
| continuing after a panic | a spoiled state | a restart |
| `strip` without keeping a copy | unreadable reports | keep a file with names |
| `sleep` in a test | random failures | wait for an event or a `Promise` |

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.en.md)

## Sources

- [console_error_panic_hook](https://docs.rs/console_error_panic_hook/latest/console_error_panic_hook/)
- [Debugging, wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/reference/cli.html)
- [Chrome: debugging WebAssembly](https://developer.chrome.com/docs/devtools/wasm)
