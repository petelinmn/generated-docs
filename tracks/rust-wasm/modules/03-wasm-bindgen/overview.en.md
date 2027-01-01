---
title: "03 · wasm-bindgen"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 03-wasm-bindgen
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen

🌐 [Русский](overview.ru.md) · **English**

> You write `fn add(&mut self, name: &str)`, and an ordinary class with a method `add` appears in JavaScript. The translator between them is `wasm-bindgen`.

## In brief

`wasm-bindgen` creates code on both sides of the border: strings, structures, errors and callbacks pass through it by themselves.

## Key ideas

- `#[wasm_bindgen]` marks what is seen from outside.
- Next to the `.wasm` a `.js` and a description of types `.d.ts` appear.
- A structure stays in Rust, JavaScript holds its number.
- A `Result` turns into an exception.
- The version of the program `wasm-bindgen` has to match the version of the crate.

## Minimal example

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

/// The cart of the shop: it lives in the memory of Rust, JavaScript holds a handle.
#[wasm_bindgen]
#[derive(Default)]
pub struct Cart {
    lines: Vec<(String, u32, u32)>,
}

#[wasm_bindgen]
impl Cart {
    #[wasm_bindgen(constructor)]
    pub fn new() -> Self {
        Self::default()
    }

    /// Adds packs of tea; the price is in kopecks.
    pub fn add(&mut self, name: &str, price: u32, count: u32) -> Result<(), JsError> {
        if count == 0 {
            return Err(JsError::new(&format!("{name}: the count is zero")));
        }
        self.lines.push((name.to_owned(), price, count));
        Ok(())
    }

    #[wasm_bindgen(getter)]
    pub fn total(&self) -> u32 {
        self.lines.iter().map(|(_, price, count)| price * count).sum()
    }

    pub fn names(&self) -> Vec<String> {
        self.lines.iter().map(|(name, ..)| name.clone()).collect()
    }

    pub fn find(&self, name: &str) -> Option<u32> {
        self.lines.iter().find(|(n, ..)| n == name).map(|(_, _, count)| *count)
    }
}
```

`main.mjs`:

```js
import { Cart } from './pkg/cart.js'

const cart = new Cart()
cart.add('сенча', 45000, 3)
cart.add('улун', 90000, 1)
console.log(cart.names(), cart.total)
console.log(cart.find('улун'), cart.find('пуэр'))

try {
  cart.add('пуэр', 30000, 0)
} catch (e) {
  console.log(e instanceof Error, e.message)
}
```

```bash
node main.mjs
```

```text
[ 'сенча', 'улун' ] 225000
1 undefined
true пуэр: the count is zero
```

## When to use it and when not

| Case | Means |
|---|---|
| Rust for a browser or Node.js | `wasm-bindgen` |
| one function with numbers | possible without it |
| a server, plugins, other languages | the component model |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what it does, strings, structures, errors |
| [2. Advanced](advanced.en.md) | closures, serde, building for a browser and Node |
| [3. Expert](expert.en.md) | what is inside, memory of objects, TypeScript, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 03-wasm-bindgen level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 03-wasm-bindgen level 6` |

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [JavaScript interop in Blazor](../../../blazor/modules/11-js-interop/overview.en.md)
