---
title: "Exercises: 04 · Web APIs"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · Web APIs

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A subscription that cleans up after itself

**Task:** write `Watcher`: it counts changes of a field, and after `free()` the handler is removed. Without `forget`.

<details>
<summary>Hint</summary>


Put the element, the name of the event and the `Closure` into one structure with `Drop`.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "ex04"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
web-sys = { version = "0.3.109", features = ["EventTarget", "HtmlInputElement"] }
```

`src/lib.rs`:

```rust
use std::{cell::Cell, rc::Rc};
use wasm_bindgen::prelude::*;
use web_sys::{EventTarget, HtmlInputElement};

/// A subscription: leaves together with the value, no `forget`.
struct Listener {
    target: EventTarget,
    name: &'static str,
    work: Closure<dyn FnMut()>,
}

impl Listener {
    fn new(target: &EventTarget, name: &'static str, work: impl FnMut() + 'static) -> Result<Self, JsValue> {
        let work = Closure::new(work);
        target.add_event_listener_with_callback(name, work.as_ref().unchecked_ref())?;
        Ok(Self { target: target.clone(), name, work })
    }
}

impl Drop for Listener {
    fn drop(&mut self) {
        let _ = self.target.remove_event_listener_with_callback(self.name, self.work.as_ref().unchecked_ref());
    }
}

/// Counts changes of the field until JavaScript calls `free()`.
#[wasm_bindgen]
pub struct Watcher { changes: Rc<Cell<u32>>, _listener: Listener }

#[wasm_bindgen]
impl Watcher {
    #[wasm_bindgen(constructor)]
    pub fn new(field: HtmlInputElement) -> Result<Watcher, JsValue> {
        let changes = Rc::new(Cell::new(0));
        let inner = changes.clone();
        let listener = Listener::new(&field, "input", move || inner.set(inner.get() + 1))?;
        Ok(Self { changes, _listener: listener })
    }

    #[wasm_bindgen(getter)]
    pub fn changes(&self) -> u32 { self.changes.get() }
}
```

`index.html`:

```html
<!doctype html>
<input id="field">
<script type="module">
  import init, { Watcher } from './pkg/ex04.js'
  await init()
  const field = document.querySelector('#field')
  const type = (text) => { field.value = text; field.dispatchEvent(new Event('input')) }

  const watcher = new Watcher(field)
  type('s'); type('se')
  console.log('changes:', watcher.changes)
  watcher.free()
  type('sen') // the handler is gone: no error, no work
  console.log('quiet after free')
</script>
```

```text
changes: 2
quiet after free
```

The field `_listener` begins with an underscore: nobody reads it, but it holds the subscription. `gloo-events` has such a type ready: `EventListener`.


</details>

## 2. Search while typing

**Task:** a request goes for every letter, and the answer to "se" sometimes comes after the answer to "sencha". How to fix it?

<details>
<summary>Hint</summary>


Two troubles: needless requests and the order of answers.


</details>

<details>
<summary>Solution</summary>

Needless requests: a pause. At every event cancel the former timer and start a new one for 200 ms (`gloo_timers::callback::Timeout` is cancelled in `Drop`).

The order: a number of the request. Increase a counter before sending and compare after the answer. If it does not match, the answer is outdated, throw it away. Better still, stop the request itself with an `AbortController`.

</details>

## 3. Find the leak

**Task:** a window with goods is opened and closed a hundred times, and memory grows. Where is the mistake?

```rust
pub fn open_dialog() {
    let close = Closure::<dyn FnMut()>::new(|| hide());
    button().add_event_listener_with_callback("click", close.as_ref().unchecked_ref()).unwrap();
    close.forget();
}
```

<details>
<summary>Hint</summary>


How many handlers does the button have after the third opening?


</details>

<details>
<summary>Solution</summary>

Every opening leaves a closure forever, and the button calls them all. Either attach it once at the start or keep the `Closure` in the structure of the window and remove it in `Drop`.

</details>
