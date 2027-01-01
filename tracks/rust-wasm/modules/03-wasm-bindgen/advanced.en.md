---
title: "03 · wasm-bindgen: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## JavaScript functions in Rust and whole objects

Making a bill: an order comes as an object, the tax rate from a JavaScript function, the answer is an object again.

`Cargo.toml`:

```toml
[package]
name = "rules"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
js-sys = "0.3.109"
serde = { version = "1", features = ["derive"] }
serde-wasm-bindgen = "0.6.5"
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use serde::{Deserialize, Serialize};
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_namespace = console)]
    fn log(text: &str);
}

#[wasm_bindgen(module = "/js/tax.js")]
extern "C" {
    #[wasm_bindgen(catch)] // the function may throw: get a Result
    fn tax(country: &str) -> Result<f64, JsValue>;
}

#[derive(Deserialize)]
#[serde(rename_all = "camelCase")]
struct Order {
    country: String,
    price_list: Vec<u32>,
    coupon: Option<String>,
}

#[derive(Serialize)]
#[serde(rename_all = "camelCase")]
struct Bill {
    goods: u32,
    with_tax: f64,
}

/// Takes an ordinary JavaScript object and returns one.
#[wasm_bindgen]
pub fn bill(order: JsValue) -> Result<JsValue, JsValue> {
    let order: Order = serde_wasm_bindgen::from_value(order)?;
    let mut goods: u32 = order.price_list.iter().sum();
    if order.coupon.as_deref() == Some("TEA") {
        goods -= goods / 10;
    }
    let rate = tax(&order.country)?;
    log(&format!("{}: {goods} + {rate}%", order.country));
    Ok(serde_wasm_bindgen::to_value(&Bill { goods, with_tax: f64::from(goods) * (1.0 + rate / 100.0) })?)
}

/// Calls a JavaScript function for each price.
#[wasm_bindgen]
pub fn change(prices: &mut [u32], rule: &js_sys::Function) -> Result<(), JsValue> {
    for price in prices {
        let new = rule.call1(&JsValue::NULL, &JsValue::from(*price))?;
        *price = new.as_f64().ok_or("the rule must return a number")? as u32;
    }
    Ok(())
}
```

`js/tax.js`:

```js
const rates = { DE: 19, FR: 20 }

export function tax(country) {
  if (!(country in rates)) throw new Error(`no tax for ${country}`)
  return rates[country]
}
```

`main.mjs`:

```js
import { bill, change } from './pkg/rules.js'

console.log(bill({ country: 'DE', priceList: [450, 900], coupon: 'TEA' }))

for (const bad of [{ country: 'XX', priceList: [1] }, { country: 'DE', priceList: 'free' }]) {
  try { bill(bad) } catch (e) { console.log(e.message) }
}

const prices = new Uint32Array([450, 900])
change(prices, (p) => p * 2)
console.log(prices) // the array was copied in and back
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/rules.wasm
node main.mjs
```

```text
DE: 1215 + 19%
{ goods: 1215, withTax: 1445.85 }
no tax for XX
Reflect.get called on non-object
Uint32Array(2) [ 900, 1800 ]
```

**Imports.** An `extern "C"` block describes foreign functions: `js_namespace` is an object, `module` is a file (a path from the root of the crate, the file gets into the package). `catch` is needed if a function may throw: without it the exception goes through Rust without running destructors.

**Objects.** `serde-wasm-bindgen` reads fields right from the object, without JSON. `rename_all = "camelCase"` translates names. The message about a wrong type is not very clear: check important things yourself.

**Arrays.** `&mut [u32]` is copied in and back. `Vec<u32>` is copied only in, for good.

**Functions.** `&js_sys::Function` is called with `call1`. The answer is a `JsValue`, it gets checked.

## Who frees

`free.mjs`:

```js
import { Cart } from './pkg/cart.js'

const cart = new Cart()
cart.add('sencha', 45000, 1)
cart.free() // the memory of Rust is returned
try {
  cart.total
} catch (e) {
  console.log('after free:', e.message)
}
{
  using short = new Cart() // freed at the end of the block
  short.add('oolong', 90000, 1)
  console.log(short.total)
}
```

```bash
node free.mjs
```

```text
after free: null pointer passed to rust
90000
```

`wasm-bindgen` asks the garbage collector to free a forgotten object (`FinalizationRegistry`), but it is unknown when this happens and whether it does at all. For big data use `free()` or `using`.

## Build targets

| `--target` | For what |
|---|---|
| `web` | a page without a bundler, `init()` is needed |
| `bundler` | Vite, webpack with WASM support |
| `nodejs` | CommonJS for Node.js |
| `deno` | Deno |
| `no-modules` | an old `<script>`, a Worker without modules |

## Asynchrony

An `async fn` with the mark returns a `Promise`, and `JsFuture` waits for someone else's `Promise`. Examples are in [module 04](../04-web-apis/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| an import without `catch` | an exception through Rust | `Result<_, JsValue>` |
| `u64` at the border | a `BigInt`, does not add up with a number | `f64` or `u32` |
| `JsValue` everywhere in the logic | cannot be tested | translate at the border |
| a field `pub name: String` | does not build: no `Copy` | a `getter` or `getter_with_clone` |
| a structure through `serde` with millions of records | slow | arrays of numbers |

## Related materials

- [The first module in a browser](../02-first-module/overview.en.md)
- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [JavaScript interop in Blazor](../../../blazor/modules/11-js-interop/overview.en.md)

## Sources

- [Importing functions from JS](https://wasm-bindgen.github.io/wasm-bindgen/reference/attributes/on-js-imports/index.html)
- [serde-wasm-bindgen](https://docs.rs/serde-wasm-bindgen/latest/serde_wasm_bindgen/)
- [JS snippets](https://wasm-bindgen.github.io/wasm-bindgen/reference/js-snippets.html)
