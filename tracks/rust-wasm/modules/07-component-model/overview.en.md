---
title: "07 · The component model"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 07-component-model
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · The component model

🌐 [Русский](overview.ru.md) · **English**

> A plugin in Rust, an application in JavaScript, a check in Python, and ordinary strings, records and errors between them.

## In brief

A component is a WebAssembly file with a description of types. The module shows how to describe an interface in the WIT language, write a component and join it with another.

## Key ideas

- WIT describes functions and types without knowing the language.
- `wit-bindgen` turns the description into Rust types.
- A component is understood from outside without documentation: the description is inside.
- `wac` joins components into one file.
- Each has its own memory, data are copied.

## Minimal example

`wit/shop.wit`:

```wit
package shop:pricing@1.0.0;

/// Counts the price of an order.
interface rules {
  enum kind { green, black }

  record line {
    name: string,
    kind: kind,
    price: u32,
    count: u32,
  }

  variant refusal {
    empty,
    too-many(u32),
  }

  total: func(lines: list<line>) -> result<u32, refusal>;
}

world plugin {
  export rules;
}
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "plugin" }); // reads the folder wit/

use exports::shop::pricing::rules::{Guest, Kind, Line, Refusal};

struct Discount;

impl Guest for Discount {
    fn total(lines: Vec<Line>) -> Result<u32, Refusal> {
        if lines.is_empty() {
            return Err(Refusal::Empty);
        }
        if let Some(line) = lines.iter().find(|l| l.count > 100) {
            return Err(Refusal::TooMany(line.count));
        }
        Ok(lines.iter().map(|l| {
            let full = l.price * l.count;
            if l.kind == Kind::Green && l.count >= 10 { full - full * 15 / 100 } else { full }
        }).sum())
    }
}

export!(Discount);
```

```bash
wasmtime run --invoke 'total([{name: "sencha", kind: green, price: 450, count: 10}])' discount.wasm
wasmtime run --invoke 'total([])' discount.wasm
wasmtime run --invoke 'total([{name: "puer", kind: black, price: 300, count: 500}])' discount.wasm
```

```text
ok(3825)
err(empty)
err(too-many(500))
```

## When to use it and when not

| Case | Means |
|---|---|
| plugins in different languages | components |
| the second generation of WASI | components |
| only a browser and JavaScript | [`wasm-bindgen`](../03-wasm-bindgen/overview.en.md) |
| one program in Rust | an ordinary crate |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | WIT, a component of your own, a call |
| [2. Advanced](advanced.en.md) | imports, linking components, other languages |
| [3. Expert](expert.en.md) | resources, the canonical ABI, versions, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 07-component-model level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 07-component-model level 6` |

## Related materials

- [WASI](../06-wasi/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [FFI in Rust](../../../rust-systems/modules/04-ffi/overview.en.md)
