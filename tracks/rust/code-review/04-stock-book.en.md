---
title: "04 · A stock ledger"
lang: en
track: rust
kind: code-review
doc: task
slug: 04-stock-book
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 04 · A stock ledger 🟢

🌐 [Русский](04-stock-book.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Stock levels by SKU. Requirements:

- `receive` increases the level.
- `ship` removes goods; if there are none or not enough, it returns `false` and changes nothing.
- `stock` of an unknown SKU is 0.
- `report` returns `sku=qty` lines sorted by SKU.

## Code

`stock_book.rs`:

```rust
use std::collections::HashMap;

#[derive(Default)]
pub struct Ledger {
    items: HashMap<String, u32>,
}

impl Ledger {
    pub fn receive(&mut self, sku: &str, qty: u32) {
        self.items.insert(sku.to_string(), qty);
    }

    pub fn ship(&mut self, sku: &str, qty: u32) -> bool {
        let left = self.items.get_mut(sku).unwrap();
        *left -= qty;
        true
    }

    pub fn stock(&self, sku: &str) -> u32 {
        self.items[sku]
    }

    pub fn report(&self) -> Vec<String> {
        self.items
            .iter()
            .map(|(sku, qty)| format!("{sku}={qty}"))
            .collect()
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 4 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 5 · important · `HashMap` order is random**

The report must be sorted, while `HashMap` iteration order changes from run to run. Use a `BTreeMap` or sort before returning.

**PR comment:** "The report is unsorted: `BTreeMap`"

</details>

<details><summary>Problem 2</summary>

**Line 10 · blocker · a delivery replaces the stock level**

`insert` overwrites the value. Use `entry(..).or_default()` and add.

**PR comment:** "Blocker: the previous stock is lost"

</details>

<details><summary>Problem 3</summary>

**Line 14 · blocker · an unknown SKU crashes the program**

The requirement says `false`, and `unwrap` panics. Use `let Some(..) = .. else`.

**PR comment:** "Blocker: panics instead of `false`"

</details>

<details><summary>Problem 4</summary>

**Line 15 · blocker · the level is not checked**

When there is not enough, the `u32` subtraction panics in debug and yields about four billion in release. Use `checked_sub`.

**PR comment:** "Blocker: `checked_sub` and `false`"

</details>

<details><summary>Problem 5</summary>

**Line 20 · blocker · indexing a map panics**

`map[key]` panics when the key is missing. Use `get(..).copied().unwrap_or(0)`.

**PR comment:** "Blocker: an unknown SKU must give 0"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 10.** The key copy is needed: the map owns its strings and the function only gets a reference.

</details>

<details><summary>Comments that do not count</summary>

A `bool` does not say why shipping failed; `Result<(), ShipError>` would be more useful. `entry` needs a `String` even for an existing key.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/stock_book.rs](code/src/fixed/stock_book.rs), [code/tests/stock_book.rs](code/tests/stock_book.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test stock_book
```

</details>

<details><summary>Related materials</summary>

- [04 · Collections and strings](../modules/04-collections-and-strings/overview.en.md)

</details>

<details><summary>Sources</summary>

- [HashMap](https://doc.rust-lang.org/std/collections/struct.HashMap.html)
- [BTreeMap](https://doc.rust-lang.org/std/collections/struct.BTreeMap.html)
- [u32::checked_sub](https://doc.rust-lang.org/std/primitive.u32.html#method.checked_sub)

</details>
