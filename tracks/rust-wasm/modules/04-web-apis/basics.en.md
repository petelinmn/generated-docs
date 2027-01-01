---
title: "04 · Web APIs: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# 04 · Web APIs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [wasm-bindgen](../03-wasm-bindgen/overview.en.md), [the DOM](../../../web-platform/modules/01-how-a-page-works/overview.en.md) · **Time:** ~40 min

## What this module is about

So far the page called Rust. Now the other way round: Rust itself watches the field and writes the price. By the end of the module the reader can:

- find an element and check its type;
- attach a handler that does not disappear;
- turn on in `Cargo.toml` exactly what is needed.

## Model: a control panel with labelled buttons

A browser is a big control panel. `web-sys` is stickers on its buttons: each has a name and types. Pressing still goes through JavaScript, WASM has no access to the page of its own.

```mermaid
flowchart LR
  R["Rust"] --> W["web-sys: types"] --> J["a call of JavaScript"] --> D["DOM"]
  D -->|"event"| C["Closure"] --> R
```

## Preparation

`Cargo.toml`:

```toml
[package]
name = "page"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
js-sys = "0.3.109"
serde = { version = "1", features = ["derive"] }
serde_json = "1"
wasm-bindgen = "0.2.132"
wasm-bindgen-futures = "0.4.82"

[dependencies.web-sys]
version = "0.3.109"
features = [ # only what is listed here gets into the crate
  "console", "Document", "Element", "Event", "HtmlElement", "HtmlInputElement",
  "Node", "Response", "Storage", "Window",
]
```

The list of `features` is long because the API of a browser is huge. If you forgot a type, the compiler says it does not exist, and in the documentation of `web-sys` every function says what to turn on.

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target web --out-dir pkg target/wasm32-unknown-unknown/release/page.wasm
```

## Explanation

The code is in the [overview](overview.en.md); the `mod` lines belong to the next examples of the module.

1. `#[wasm_bindgen(start)]` is a function that `init()` calls itself.
2. `find::<HtmlInputElement>` searches by a selector. `query_selector` returns `Result<Option<Element>>`: the selector might be wrong, and the element might be missing.
3. `dyn_into` checks that it is really an input field. This is how `instanceof` looks in Rust.
4. `count.clone()` copies a reference to the element and not the element.
5. `Closure::new` wraps a Rust closure into a JavaScript function.
6. `forget()` leaves it to live forever.

The last one is the most important. Without `forget` the variable `listener` would disappear at the end of `start`, and the page would hold a function with nothing behind it.

## If a closure was dropped

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_name = setTimeout)]
    fn set_timeout(work: &Closure<dyn FnMut()>, ms: u32);
    #[wasm_bindgen(js_namespace = console)]
    fn log(text: &str);
}

#[wasm_bindgen]
pub fn lost() {
    let work = Closure::new(|| log("never printed"));
    set_timeout(&work, 10);
} // `work` is dropped here, and the timer fires later

#[wasm_bindgen]
pub fn kept() {
    set_timeout(&Closure::once(|| log("kept")), 10); // also dropped too early
    let work = Closure::once_into_js(|| log("printed")); // frees itself after the call
    later(&work, 10);
}

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_name = setTimeout)]
    fn later(work: &JsValue, ms: u32);
}
```

`main.mjs`:

```js
import { lost, kept } from './pkg/dropped.js'

process.on('uncaughtException', (e) => console.log('Error:', e.message))
lost()
setTimeout(kept, 50)
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/dropped.wasm
node main.mjs
```

```text
Error: closure invoked recursively or after being dropped
Error: closure invoked recursively or after being dropped
printed
```

`once_into_js` fits one-time things: it frees itself after the call.

| A handler is needed | How |
|---|---|
| for the whole life of the page | `forget()` |
| while an object is alive | keep the `Closure` in its field |
| once | `Closure::once_into_js` |

## When to use

| | `web-sys` | JavaScript | Leptos and others |
|---|---|---|---|
| amount of code | big | small | small |
| types | checked | TypeScript | checked |
| weight | depends on `features` | zero | hundreds of KB |

**Does not fit:** rewriting a ready page. Every access to the DOM goes through JavaScript anyway, it does not become faster.

## Try it yourself

<details>
<summary>Remove the element `#total` from the HTML.</summary>


`find` returns an error, `init()` rejects the `Promise`, the console says "no element #total".


</details>

<details>
<summary>Replace `HtmlInputElement` with `HtmlElement`.</summary>


It does not build: `HtmlElement` has no `value_as_number`.


</details>

## Beginner mistakes

- ❌ `unwrap()` at every step → ✅ `?` and a clear error.
- ❌ Forgetting `forget` → ✅ decide who owns the `Closure`.
- ❌ `set_inner_html` with user data → ✅ `set_text_content`.
- ❌ `unchecked_into` at random → ✅ `dyn_into`.

## Summary

- `web-sys` repeats the API of a browser and is turned on in parts.
- Types of elements are checked with `dyn_into`.
- A handler lives while its `Closure` is alive.

**Next:** the same interface without manual work with elements is in [module 05](../05-frameworks/overview.en.md).

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [UI frameworks](../05-frameworks/overview.en.md)
- [Rendering in a browser](../../../web-platform/modules/09-browser-rendering/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)

## Sources

- [web-sys](https://docs.rs/web-sys/latest/web_sys/)
- [Guide: web-sys](https://wasm-bindgen.github.io/wasm-bindgen/web-sys/index.html)
- [Closure](https://docs.rs/wasm-bindgen/latest/wasm_bindgen/closure/type.Closure.html)
