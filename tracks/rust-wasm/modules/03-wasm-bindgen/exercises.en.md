---
title: "Exercises: 03 · wasm-bindgen"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · wasm-bindgen

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Search in a catalogue

**Task:** the text of a catalogue is given once, then one searches by a part of a name and a kind of tea. A wrong line is an exception with its text.

<details>
<summary>Hint</summary>


The catalogue is a structure, a kind of tea is an enum.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "ex03"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
#[derive(Clone, Copy, PartialEq)]
pub enum Tea { Green, Black }

/// A search index: the text is given once, then only short queries cross the border.
#[wasm_bindgen]
pub struct Catalog { goods: Vec<(String, Tea)> }

#[wasm_bindgen]
impl Catalog {
    #[wasm_bindgen(constructor)]
    pub fn new(text: &str) -> Result<Catalog, JsError> {
        let goods = text.lines().map(|line| {
            let (name, kind) = line.split_once(';').ok_or_else(|| JsError::new(&format!("bad line: {line}")))?;
            let kind = match kind {
                "green" => Tea::Green,
                "black" => Tea::Black,
                _ => return Err(JsError::new(&format!("unknown kind: {kind}"))),
            };
            Ok((name.to_lowercase(), kind))
        }).collect::<Result<_, JsError>>()?;
        Ok(Self { goods })
    }

    pub fn search(&self, part: &str, kind: Option<Tea>) -> Vec<String> {
        let part = part.to_lowercase();
        self.goods.iter()
            .filter(|(name, k)| name.contains(&part) && kind.is_none_or(|kind| kind == *k))
            .map(|(name, _)| name.clone())
            .collect()
    }
}
```

`main.mjs`:

```js
import { Catalog, Tea } from './pkg/ex03.js'

const catalog = new Catalog('Sencha;green\nGyokuro;green\nAssam;black')
console.log(catalog.search('S'), catalog.search('s', Tea.Green), catalog.search('', Tea.Black))
try { new Catalog('Milk') } catch (e) { console.log(e.message) }
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/ex03.wasm
node main.mjs
```

```text
[ 'sencha', 'assam' ] [ 'sencha' ] [ 'assam' ]
bad line: Milk
```

An enum without data became an object with numbers. Only short queries and what was found cross the border, the catalogue stays inside.


</details>

## 2. Make the border smaller

**Task:** an interface calls `cart.price(i)` and `cart.name(i)` for each of a thousand lines. Why is it slow, and what to do?

<details>
<summary>Hint</summary>


How many strings are recoded in one update?


</details>

<details>
<summary>Solution</summary>

Two thousand calls and a thousand recoded strings at every update. Give the ready thing with one call: `rows(): Vec<Row>` is a thousand tickets, also dear; better an object through `serde-wasm-bindgen` or the prices as one `Vec<u32>`, and the names, which do not change, once at loading.

</details>

## 3. Find the mistake

**Task:** after one network error the cart stops answering: "recursive use of an object". Why?

```rust
#[wasm_bindgen]
extern "C" { fn refresh_price(name: &str) -> u32; } // may throw

pub fn refresh(&mut self) {
    for (name, price, _) in &mut self.lines { *price = refresh_price(name); }
}
```

<details>
<summary>Hint</summary>


Who removes the mark "busy" if the function was stopped?


</details>

<details>
<summary>Solution</summary>

The exception went through `refresh`, and the code that removes the mark of `&mut` did not run. The cart is busy forever.

The fix: `#[wasm_bindgen(catch)]` and `-> Result<u32, JsValue>`, and `refresh` returns a `Result` through `?`.

</details>
