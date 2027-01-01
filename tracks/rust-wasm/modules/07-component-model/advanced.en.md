---
title: "07 · The component model: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · The component model: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A component that needs another

The checkout does not count the discount itself but asks anyone who can:

`wit/shop.wit`:

```wit
package shop:app@1.0.0;

world checkout {
  import shop:pricing/rules@1.0.0;
  export pay: func(count: u32) -> string;
}
```

The foreign description lies in `wit/deps/`:

`wit/deps/pricing/shop.wit`:

```wit
package shop:pricing@1.0.0;

interface rules {
  enum kind { green, black }
  record line { name: string, kind: kind, price: u32, count: u32 }
  variant refusal { empty, too-many(u32) }
  total: func(lines: list<line>) -> result<u32, refusal>;
}
```

`Cargo.toml`:

```toml
[package]
name = "checkout"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wit-bindgen = "0.64.1"
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "checkout", generate_all });

use shop::pricing::rules::{self, Kind, Line, Refusal};

struct Checkout;

impl Guest for Checkout {
    fn pay(count: u32) -> String {
        let line = Line { name: "sencha".into(), kind: Kind::Green, price: 450, count };
        match rules::total(&[line]) { // a call into another component
            Ok(sum) => format!("to pay: {sum}"),
            Err(Refusal::Empty) => "the cart is empty".into(),
            Err(Refusal::TooMany(n)) => format!("{n} packs is too many"),
        }
    }
}

export!(Checkout);
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/checkout.wasm .
wasm-tools component wit checkout.wasm | grep "shop:"
wac plug checkout.wasm --plug discount.wasm -o shop.wasm
wasm-tools component wit shop.wasm | grep -c "shop:" || true
wasmtime run --invoke 'pay(10)' shop.wasm
```

```text
what checkout needs:
  import shop:pricing/rules@1.0.0;
package shop:pricing@1.0.0 {
after linking:
0
"to pay: 3825"
```

`wac plug` put one component into another. The ready file has no import `shop:` any more. Without a plugin the checkout does not start:

```bash
wasmtime run --invoke 'pay(10)' checkout.wasm
```

```text
Error: failed to run main module `checkout.wasm`

Caused by:
    0: component imports instance `shop:pricing/rules@1.0.0`, but a matching implementation was not found in the linker
    1: instance export `total` has the wrong type
    2: function implementation is missing
```

This is seen right at the start and not at the first purchase.

## From JavaScript

`jco` translates a component into a JavaScript module:

```bash
npx jco transpile discount.wasm -o js --quiet
ls js
```

```text
discount.core.wasm
discount.d.ts
discount.js
interfaces
```

`main.mjs`:

```js
import { rules } from './js/discount.js'

console.log(rules.total([{ name: 'sencha', kind: 'green', price: 450, count: 10 }]))
try {
  rules.total([{ name: 'puer', kind: 'black', price: 300, count: 500 }])
} catch (e) {
  console.log(e.payload) // Err became an exception
}
```

```bash
node main.mjs
```

```text
3825
{ tag: 'too-many', val: 500 }
```

A record became an object, an `enum` a string, an `Err` an exception with a field `payload`. A browser works the same way.

## A plugin in JavaScript

The same contract, another language:

`rules.js`:

```js
// The same contract, another language.
export const rules = {
  total(lines) {
    if (lines.length === 0) throw { tag: 'empty' }
    return lines.reduce((sum, l) => sum + l.price * l.count, 0) // no discounts
  },
}
```

```bash
npx jco componentize rules.js --wit ../disc07/wit --world-name plugin --disable all -o rules.wasm
wac plug checkout.wasm --plug rules.wasm -o shop.wasm
wasmtime run --invoke 'pay(10)' shop.wasm
```

```text
OK Successfully written rules.wasm.
"to pay: 4500"
79441 ../disc07/discount.wasm
11310314 rules.wasm
```

The checkout did not notice the difference, but the file is over a hundred times bigger: a whole JavaScript engine lies inside.

## Changing an interface

- Adding a new function in a new `interface` is safe.
- Changing a field of a `record` is incompatible: raise the major version `shop:pricing@2.0.0`.
- A component can give both versions at once.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a call for every line of an order | copying | one call with a list |
| a package without a version | unclear refusals | `package shop:pricing@1.0.0` |
| `wit` copied into five projects | they drift apart | a common package through `wkg` |
| `std::process::exit` in a component | stops everyone | return an error |

## Related materials

- [WASI](../06-wasi/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [FFI in Rust](../../../rust-systems/modules/04-ffi/overview.en.md)

## Sources

- [wac](https://github.com/bytecodealliance/wac)
- [jco](https://github.com/bytecodealliance/jco)
- [Composing components](https://component-model.bytecodealliance.org/composing-and-distributing/composing.html)
