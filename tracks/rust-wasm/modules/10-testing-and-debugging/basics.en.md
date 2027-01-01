---
title: "10 · Testing and debugging: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Testing and debugging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [wasm-bindgen](../03-wasm-bindgen/overview.en.md), [tests in Rust](../../../rust/modules/07-testing/overview.en.md) · **Time:** ~35 min

## What this module is about

The cart has grown, and checking it with clicks in a browser takes long. And `cargo test` cannot run a `.wasm`. By the end of the module the reader can:

- divide code so that almost everything is checked without a browser;
- run a test in Node.js;
- run a test in a real browser.

## Model: a core and a shell

The core computes and knows nothing about a browser. The shell is thin: it translates types and calls the core. The core is checked quickly and a lot, the shell with a few tests.

```mermaid
flowchart TB
  A["the core: price::total<br>cargo test, milliseconds"] --- B["the shell: #[wasm_bindgen]<br>Node.js, seconds"] --- C["the DOM<br>a browser, seconds"] --- D["the whole page<br>Playwright, longer"]
```

## Preparation

`Cargo.toml`:

```toml
[package]
name = "check"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"] # rlib: for the tests in tests/

[dependencies]
js-sys = "0.3.109"
wasm-bindgen = "0.2.132"

[dev-dependencies]
wasm-bindgen-futures = "0.4.82"
wasm-bindgen-test = "0.3.82"
```

`rlib` is needed for the tests in the folder `tests/` to see the crate. The program `wasm-bindgen-test-runner` comes together with `wasm-bindgen-cli`.

`.cargo/config.toml`:

```toml
[target.wasm32-unknown-unknown]
runner = "wasm-bindgen-test-runner"
```

Now Cargo knows what to run tests for this target with.

## The core

The code is in the [overview](overview.en.md). The test `a_discount_begins_with_ten` runs on your computer, without WebAssembly: the module `price` does not use a single JavaScript type.

## The border

`tests/web.rs`:

```rust
use wasm_bindgen::prelude::*;
use wasm_bindgen_test::*;

#[wasm_bindgen_test]
fn an_error_becomes_an_exception() {
    let error: JsValue = check::total(u32::MAX, 2).unwrap_err().into();
    assert_eq!(error.dyn_into::<js_sys::Error>().unwrap().message(), "too much");
}

#[wasm_bindgen_test]
fn objects_without_a_name_are_skipped() {
    let goods = js_sys::JSON::parse(r#"[{"name": "sencha"}, {"price": 1}, {"name": "puer"}]"#).unwrap();
    assert_eq!(check::names(goods.unchecked_ref()), ["sencha", "puer"]);
}

#[wasm_bindgen_test]
async fn promises_too() {
    let promise = js_sys::Promise::resolve(&JsValue::from(450));
    let value = wasm_bindgen_futures::JsFuture::from(promise).await.unwrap();
    assert_eq!(value, 450);
}
```

```bash
cargo test --target wasm32-unknown-unknown --test web
```

```text
running 3 tests
test promises_too ... ok
test objects_without_a_name_are_skipped ... ok
test an_error_becomes_an_exception ... ok

test result: ok. 3 passed; 0 failed; 0 ignored; 0 filtered out; finished in 0.01s
```

- The first test checks that a Rust error became an exception with the same text.
- The second gives a real JavaScript array where one of the goods has no name.
- The third is `async`: the test itself waits for a `Promise`.

An ordinary `#[test]` would not work here: `js_sys` panics outside WebAssembly.

## A browser

`Cargo.toml`:

```toml
[package]
name = "dom"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"]

[dependencies]
wasm-bindgen = "0.2.132"
web-sys = { version = "0.3.109", features = ["Document", "Element", "Node", "Window"] }

[dev-dependencies]
wasm-bindgen-test = "0.3.82"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;
use web_sys::Element;

/// A badge with a price. The text goes in as text, never as HTML.
#[wasm_bindgen]
pub fn badge(name: &str, price: u32) -> Result<Element, JsValue> {
    let document = web_sys::window().ok_or("no window")?.document().ok_or("no document")?;
    let badge = document.create_element("span")?;
    badge.set_class_name(if price == 0 { "badge free" } else { "badge" });
    badge.set_text_content(Some(&format!("{name}: {price}")));
    Ok(badge)
}
```

`tests/dom.rs`:

```rust
use wasm_bindgen_test::*;

wasm_bindgen_test_configure!(run_in_browser); // there is no `document` in Node

#[wasm_bindgen_test]
fn a_name_cannot_bring_html() {
    let badge = dom::badge("<img src=x>", 0).unwrap();
    assert_eq!(badge.child_element_count(), 0);
    assert_eq!(badge.class_name(), "badge free");
}
```

The line `run_in_browser` sends the tests to a browser. Running:

```bash
# headless, needs a webdriver: chromedriver, msedgedriver or geckodriver
cargo test --target wasm32-unknown-unknown --test dom

# or open the address in any browser by hand
NO_HEADLESS=1 cargo test --target wasm32-unknown-unknown --test dom
```

The page shows:

```text
Loading Wasm module...
running 1 test
test a_name_cannot_bring_html ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 filtered out; finished in 0.01s
```

The test checked an important thing: a name with markup did not create a single element.

## When to use

| | `cargo test` | a test in Node.js | a test in a browser | Playwright |
|---|---|---|---|---|
| speed | milliseconds | seconds | seconds | tens of seconds |
| sees mistakes of type translation | no | yes | yes | yes |
| sees the DOM | no | no | yes | yes |
| fragility | none | small | medium | high |

**Does not fit:** checking all discounts through the page. One check on the page, the others in the core.

## Try it yourself

<details>
<summary>Run `cargo test` for `tests/web.rs` without `--target`.</summary>


Tests with `#[wasm_bindgen_test]` on an ordinary system do not do the work of JavaScript: a call of `js_sys` panics.


</details>

<details>
<summary>Remove `run_in_browser` from the test with the DOM.</summary>


The test goes to Node.js, and `window()` returns `None`.


</details>

## Beginner mistakes

- ❌ The whole logic inside `#[wasm_bindgen]` → ✅ an ordinary function and a thin wrapper.
- ❌ `JsError` in the core → ✅ an error type of your own; `JsError` at the border.
- ❌ Different versions of `wasm-bindgen` and the program → ✅ equal ones.
- ❌ Only `crate-type = ["cdylib"]` → ✅ add `"rlib"`.

## Summary

- The less there is at the border, the easier it is to test.
- One attribute, and a test goes to Node.js or a browser.
- Every layer checks its own things.

**Next:** what WebAssembly lacks altogether and how to live without threads is in [module 11](../11-threads-and-limits/overview.en.md).

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.en.md)

## Sources

- [Testing with wasm-bindgen-test](https://wasm-bindgen.github.io/wasm-bindgen/wasm-bindgen-test/index.html)
- [Testing in headless browsers](https://wasm-bindgen.github.io/wasm-bindgen/wasm-bindgen-test/browsers.html)
- [Crate wasm-bindgen-test](https://docs.rs/wasm-bindgen-test/latest/wasm_bindgen_test/)
