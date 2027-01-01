---
title: "04 · Web APIs: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# 04 · Web APIs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A closure that calls itself

An animation asks the browser for the next frame from inside a frame. The closure has to hold itself and then be able to let itself go:

`src/frames.rs`:

```rust
use std::{cell::RefCell, rc::Rc};
use wasm_bindgen::prelude::*;

/// Calls `step` before every frame until it returns false.
pub fn every_frame(mut step: impl FnMut(f64) -> bool + 'static) -> Result<(), JsValue> {
    // The closure has to hold itself to ask for the next frame.
    let holder = Rc::new(RefCell::new(None::<Closure<dyn FnMut(f64)>>));
    let inner = holder.clone();
    *holder.borrow_mut() = Some(Closure::new(move |time| {
        if step(time) {
            request(inner.borrow().as_ref().unwrap());
        } else {
            drop(inner.borrow_mut().take()); // breaks the circle: the memory is freed
        }
    }));
    request(holder.borrow().as_ref().unwrap());
    Ok(())
}

fn request(closure: &Closure<dyn FnMut(f64)>) {
    web_sys::window().unwrap().request_animation_frame(closure.as_ref().unchecked_ref()).unwrap();
}

struct Noisy;
impl Drop for Noisy {
    fn drop(&mut self) { web_sys::console::log_1(&"the closure is freed".into()); }
}

#[wasm_bindgen]
pub fn count_frames(limit: u32) -> Result<(), JsValue> {
    let (mut frames, noisy) = (0, Noisy);
    every_frame(move |_| {
        let _ = &noisy;
        frames += 1;
        if frames == limit { web_sys::console::log_1(&format!("{frames} frames").into()); }
        frames < limit
    })
}
```

```text
ready
10 frames
the closure is freed
```

- `Rc<RefCell<Option<Closure>>>` is a ring: the closure keeps a reference to the cell in which it lies.
- While the ring is closed, the memory is not freed. `take()` breaks it, and the destructor ran.
- The time of a frame comes as an argument. Draw by it and not by the number of frames: screens have different frequencies.

## The price of an access to the DOM

Every `web-sys` call is a passage into JavaScript and back, and a string is recoded as well. The passage itself costs nanoseconds, strings and relayout of the page are noticeable.

| Technique | What it saves |
|---|---|
| build a `DocumentFragment`, insert once | relayouts |
| compare with the old text before writing | a needless write |
| `wasm_bindgen::intern("class")` | recoding of frequent strings |
| read sizes before writing | a forced layout |
| `ImageData` from `&[u8]` for a canvas | thousands of drawing calls |

## The hierarchy of types

`HtmlInputElement` turns into `HtmlElement`, `Element`, `Node`, `EventTarget`, `Object`, `JsValue` through `Deref` and `AsRef`. Downwards: `dyn_into` (with a check), `dyn_ref` (by reference), `unchecked_into` (without a check).

`instanceof` deceives for elements from an `iframe`: it has classes of its own.

## What web-sys lacks

New and unstable APIs are turned on with the flag `--cfg=web_sys_unstable_apis` in `RUSTFLAGS`. If there is no function at all, it is described by yourself through `#[wasm_bindgen] extern "C"`.

## Gotchas

- **`removeEventListener`** needs the very same function: the same `Closure`.
- **An `FnMut` cannot be entered twice**: an event caused from inside a handler (`click()`, `focus()`) gives "closure invoked recursively".
- **A panic in a handler** does not stop the page: the next events come to a spoiled state.
- **`window()` in a Web Worker** is `None`: there is a `WorkerGlobalScope`.
- **`set_onclick`** replaces the former handler, `add_event_listener` adds.
- **`value_as_number` of an empty field** is NaN, and `NaN as u32` is 0.

## Interview questions

<details>
<summary>How does `web-sys` differ from `js-sys`?</summary>


The API of a browser against the language itself.


</details>

<details>
<summary>Why so many `features`?</summary>


Not to compile thousands of types.


</details>

<details>
<summary>Does WASM have direct access to the DOM?</summary>


No, through JavaScript functions.


</details>

<details>
<summary>What happens if a `Closure` was dropped?</summary>


A call throws an exception.


</details>

<details>
<summary>When is `forget()` appropriate?</summary>


For one handler for the whole life of a page.


</details>

<details>
<summary>How to turn a `Promise` into a future?</summary>


`JsFuture::from(promise).await`.


</details>

<details>
<summary>Why is `block_on` impossible?</summary>


The only thread would wait for itself.


</details>

<details>
<summary>How is `dyn_into` better than `unchecked_into`?</summary>


It checks the type at run time.


</details>

<details>
<summary>How to handle clicks on a thousand buttons?</summary>


One handler on the parent.


</details>

<details>
<summary>Why `spawn_local`?</summary>


To start asynchronous work without waiting.


</details>

## Code review checklist

- The owner of every `Closure` is clear.
- User data go through `set_text_content`.
- The status of an answer is checked.
- A `RefCell` is not busy across an `.await` and during foreign calls.
- Accesses to the DOM are gathered together.
- There is nothing extra in `features`.

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [UI frameworks](../05-frameworks/overview.en.md)
- [Rendering in a browser](../../../web-platform/modules/09-browser-rendering/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)

## Sources

- [Guide: requestAnimationFrame](https://wasm-bindgen.github.io/wasm-bindgen/examples/request-animation-frame.html)
- [JsCast](https://docs.rs/wasm-bindgen/latest/wasm_bindgen/trait.JsCast.html)
- [Unstable APIs](https://wasm-bindgen.github.io/wasm-bindgen/web-sys/unstable-apis.html)
