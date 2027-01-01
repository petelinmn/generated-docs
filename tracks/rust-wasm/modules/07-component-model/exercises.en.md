---
title: "Exercises: 07 · The component model"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Exercises: 07 · The component model

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A page address from a title

**Task:** a component turns "Green Tea 100 g" into `green-tea-100-g`, with an optional length limit, and refuses if there are no letters.

<details>
<summary>Hint</summary>


`option<u32>` and `result<string, string>`.


</details>

<details>
<summary>Solution</summary>


`wit/text.wit`:

```wit
package shop:text@1.0.0;

world slugs {
  /// "Green Tea 100 g" -> "green-tea-100-g"
  export slug: func(title: string, max-length: option<u32>) -> result<string, string>;
}
```

`Cargo.toml`:

```toml
[package]
name = "slugs"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wit-bindgen = "0.64.1"
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "slugs" });

struct Slugs;

impl Guest for Slugs {
    fn slug(title: String, max_length: Option<u32>) -> Result<String, String> {
        let words: Vec<_> = title
            .split(|c: char| !c.is_alphanumeric())
            .filter(|w| !w.is_empty())
            .map(str::to_lowercase)
            .collect();
        if words.is_empty() {
            return Err(format!("no letters in {title:?}"));
        }
        let limit = max_length.map_or(usize::MAX, |n| n as usize);
        let mut slug = String::new();
        for word in words {
            if !slug.is_empty() && slug.chars().count() + 1 + word.chars().count() > limit { break; }
            if !slug.is_empty() { slug.push('-'); }
            slug += &word;
        }
        Ok(slug)
    }
}

export!(Slugs);
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/slugs.wasm .
wasmtime run --invoke 'slug("Green Tea 100 g", none)' slugs.wasm
wasmtime run --invoke 'slug("Green Tea 100 g", some(10))' slugs.wasm
wasmtime run --invoke 'slug("...", none)' slugs.wasm
```

```text
ok("green-tea-100-g")
ok("green-tea")
err("no letters in \"...\"")
```

Words are not cut in the middle. `is_alphanumeric` understands Cyrillic, so Russian titles work too.


</details>

## 2. Design an interface

**Task:** a delivery plugin counts a price by an address and a weight. The answer is several ways, each with a price and a time; a city may not be served. Write the WIT.

<details>
<summary>Hint</summary>


A list of offers and a `variant` for a refusal.


</details>

<details>
<summary>Solution</summary>

```wit
package shop:delivery@1.0.0;

interface quotes {
  record parcel { city: string, postcode: string, grams: u32 }
  record offer { id: string, title: string, price: u32, days: u32 }
  variant refusal { unknown-city, too-heavy(u32) }

  quote: func(parcel: parcel) -> result<list<offer>, refusal>;
}

world delivery { export quotes; }
```

`too-heavy` carries the limit so that the shop can show it. The price is a whole number in roubles, as in the whole example.

</details>

## 3. A copy or a resource

**Task:** a search plugin gets a catalogue of 50 000 goods at every request, and an answer takes seconds. How to change the interface?

<details>
<summary>Hint</summary>


The catalogue changes rarely.


</details>

<details>
<summary>Solution</summary>

Make `resource index { constructor(goods: list<item>); search: func(query: string) -> list<u32>; }`. The catalogue is copied once, requests pass a short string and get numbers. When the catalogue changes, a new index is created and the old one is freed.

</details>
