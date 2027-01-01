---
title: "04 · Web APIs"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 04-web-apis
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# 04 · Web APIs

🌐 [Русский](overview.ru.md) · **English**

> `web-sys` is the whole browser as Rust functions: elements, events, requests, storage.

## In brief

The module shows how to find elements, listen to events and wait for `fetch` from Rust without losing a closure on the way.

## Key ideas

- `web-sys` is the API of a browser, `js-sys` is JavaScript itself (`Date`, `Promise`, `Array`).
- Every `web-sys` type is turned on in `features`.
- `dyn_into` checks the type of an element.
- A handler is a `Closure`; it must not be dropped while needed.
- `JsFuture` turns a `Promise` into `.await`.

## Minimal example

`src/lib.rs`:

```rust
mod cart;
mod frames;
mod load;

use wasm_bindgen::prelude::*;
use web_sys::{Document, HtmlElement, HtmlInputElement};

fn document() -> Document {
    web_sys::window().and_then(|w| w.document()).expect("the code runs in a page")
}

/// Finds an element and checks its type.
fn find<T: JsCast>(selector: &str) -> Result<T, JsValue> {
    let element = document().query_selector(selector)?
        .ok_or_else(|| JsValue::from(format!("no element {selector}")))?;
    element.dyn_into::<T>().map_err(|_| format!("{selector} has another type").into())
}

#[wasm_bindgen(start)] // called by init()
fn start() -> Result<(), JsValue> {
    let count: HtmlInputElement = find("#count")?;
    let total: HtmlElement = find("#total")?;

    let show = {
        let count = count.clone(); // one more reference to the same element
        move || total.set_inner_text(&format!("{} ₽", 450 * count.value_as_number() as u32))
    };
    show();

    let listener = Closure::<dyn FnMut()>::new(show);
    count.add_event_listener_with_callback("input", listener.as_ref().unchecked_ref())?;
    listener.forget(); // the page needs it until it is closed
    web_sys::console::log_1(&"ready".into());
    Ok(())
}
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<input id="count" type="number" value="3"> <output id="total"></output>
<ul id="cart"></ul>
<button id="load">Load</button> <p id="state"></p>
<script type="module">
  import init from './pkg/page.js'
  await init()
</script>
```

```text
ready
1350 ₽
4500 ₽
```

## When to use it and when not

| Case | Means |
|---|---|
| a few actions next to computing | `web-sys` |
| a whole interface | a [framework](../../overview.en.md#roadmap) |
| the page is already in JavaScript | give only data from Rust |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | web-sys and js-sys, page elements, events |
| [2. Advanced](advanced.en.md) | fetch and promises, storage, timers |
| [3. Expert](expert.en.md) | the life of closures, frames, the cost of calls, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 04-web-apis level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 04-web-apis level 6` |

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [UI frameworks](../05-frameworks/overview.en.md)
- [Rendering in a browser](../../../web-platform/modules/09-browser-rendering/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
