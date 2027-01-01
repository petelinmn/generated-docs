---
title: "Exercises: 10 · Testing and debugging"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# Exercises: 10 · Testing and debugging

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The clock of a sale

**Task:** a function writes how much is left until the end of a sale. Check it without a browser and without waiting.

<details>
<summary>Hint</summary>


Where the time comes from is a parameter.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "ex10"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_namespace = Date, js_name = now)]
    fn date_now() -> f64;
}

/// Where the time comes from: a test gives its own.
pub trait Clock { fn now_ms(&self) -> f64; }

struct Browser;
impl Clock for Browser { fn now_ms(&self) -> f64 { date_now() } }

pub fn sale_ends_in(clock: &impl Clock, end_ms: f64) -> String {
    let left = ((end_ms - clock.now_ms()) / 1000.0).max(0.0) as u64;
    if left == 0 { return "the sale is over".into(); }
    format!("{}:{:02}:{:02}", left / 3600, left / 60 % 60, left % 60)
}

#[wasm_bindgen]
pub fn sale_timer(end_ms: f64) -> String { sale_ends_in(&Browser, end_ms) }

#[cfg(test)]
mod tests {
    use super::*;

    struct Stopped(f64);
    impl Clock for Stopped { fn now_ms(&self) -> f64 { self.0 } }

    #[test]
    fn counts_down_and_stops() {
        assert_eq!(sale_ends_in(&Stopped(0.0), 3_661_000.0), "1:01:01");
        assert_eq!(sale_ends_in(&Stopped(5_000.0), 5_000.0), "the sale is over");
        assert_eq!(sale_ends_in(&Stopped(9_000.0), 5_000.0), "the sale is over");
    }
}
```

```bash
cargo test -q
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 0 tests

test result: ok. 0 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`Date.now()` is called only in `Browser`. The test gives a stopped clock and also checks that the time does not go below zero.


</details>

## 2. Find the line

**Task:** a report came: `unreachable at shop_bg-3f2a.wasm:0x1a2b`. The site has a file after `wasm-opt`. Describe what has to be kept when building and which steps to take.

<details>
<summary>Hint</summary>


The address refers to exactly this file.


</details>

<details>
<summary>Solution</summary>

When building: `wasm-opt -Oz -g` makes a file with debug data, it is put into storage under the hash `3f2a`; then `wasm-tools strip` gives the file for the site.

Debug data lie in separate sections at the end, so the instructions of the code stay in the same places. Then `wasm-tools addr2line shop-3f2a.debug.wasm 0x1a2b`. Check once on a deliberate panic that the line is right.

</details>

## 3. Divide a function

**Task:** this function cannot be tested without a browser. Rewrite it.

```rust
#[wasm_bindgen]
pub fn checkout() -> Result<(), JsValue> {
    let count: u32 = find::<HtmlInputElement>("#count")?.value().parse().map_err(|_| "bad")?;
    let total = if count >= 10 { 450 * count * 85 / 100 } else { 450 * count };
    find::<HtmlElement>("#total")?.set_inner_text(&total.to_string());
    Ok(())
}
```

<details>
<summary>Hint</summary>


Three parts: read, compute, show.


</details>

<details>
<summary>Solution</summary>

```rust
pub fn total_for(text: &str) -> Result<u32, String> {
    let count: u32 = text.trim().parse().map_err(|_| format!("not a count: {text}"))?;
    price::total(450, count)
}

#[wasm_bindgen]
pub fn checkout() -> Result<(), JsValue> {
    let total = total_for(&find::<HtmlInputElement>("#count")?.value())?;
    find::<HtmlElement>("#total")?.set_inner_text(&total.to_string());
    Ok(())
}
```

An empty field, letters, overflow and the discount are checked by ordinary tests.

</details>
