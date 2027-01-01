---
title: "10 · Testing and debugging"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 10-testing-and-debugging
part: 3
levels: [1, 2, 3, 4]
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# 10 · Testing and debugging

🌐 [Русский](overview.ru.md) · **English**

> "RuntimeError: unreachable" is all a panic says without preparation. With one line of setup it names the file, the line and the reason.

## In brief

The module shows how to test code for WebAssembly with ordinary tests, tests in Node.js and in a browser, and how to understand an error by its trace.

## Key ideas

- The logic is in ordinary Rust and checked by `cargo test`.
- The border with JavaScript is checked by `#[wasm_bindgen_test]` in Node.js.
- The DOM is checked by the same tests in a browser.
- `console_error_panic_hook` prints the text of a panic.
- Names and lines live in the debug data of the file.

## Minimal example

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

pub mod price {
    /// Plain Rust: knows nothing about a browser.
    pub fn total(price: u32, count: u32) -> Result<u32, String> {
        let full = price.checked_mul(count).ok_or("too much")?;
        Ok(if count >= 10 { full - full * 15 / 100 } else { full })
    }

    #[cfg(test)]
    mod tests {
        #[test]
        fn a_discount_begins_with_ten() {
            assert_eq!(super::total(450, 9), Ok(4050));
            assert_eq!(super::total(450, 10), Ok(3825));
            assert!(super::total(u32::MAX, 2).is_err());
        }
    }
}

/// A thin layer: only turns types.
#[wasm_bindgen]
pub fn total(price: u32, count: u32) -> Result<u32, JsError> {
    price::total(price, count).map_err(|text| JsError::new(&text))
}

#[wasm_bindgen]
pub fn names(goods: &js_sys::Array) -> Vec<String> {
    goods.iter().filter_map(|g| js_sys::Reflect::get(&g, &"name".into()).ok()?.as_string()).collect()
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

## When to use it and when not

| Case | Means |
|---|---|
| computing and checks | ordinary tests |
| translation of types, `Promise` | `wasm-bindgen-test` in Node.js |
| elements, storage | `wasm-bindgen-test` in a browser |
| the whole path of a buyer | Playwright |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | logic apart, tests in Node and a browser |
| [2. Advanced](advanced.en.md) | panic messages, function names, a log |
| [3. Expert](expert.en.md) | DWARF, checking a file, CI, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 10-testing-and-debugging level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 10-testing-and-debugging level 6` |

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [Size and speed](../09-size-and-performance/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Miri](../../../rust-systems/modules/05-aliasing-and-miri/overview.en.md)
