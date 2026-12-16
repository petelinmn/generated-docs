---
title: "02 · Order lines"
lang: en
track: rust
kind: code-review
doc: task
slug: 02-order-lines
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 02 · Order lines 🟢

🌐 [Русский](02-order-lines.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An order total is computed from `name;price_cents;qty` lines of an uploaded file. Requirements:

- The price and the quantity are non-negative integers.
- Any malformed line is an error carrying the line number; the service must not panic.
- A sum that does not fit into `u64` is an error.

## Code

`order_lines.rs`:

```rust
pub fn total(input: &str) -> Result<u64, String> {
    let mut sum = 0u64;
    for line in input.lines() {
        let parts: Vec<&str> = line.split(';').collect();
        let price: u64 = parts[1].parse().unwrap();
        let qty: i64 = parts[2].parse().unwrap();
        sum += price * qty as u64;
    }
    Ok(sum)
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 5 · blocker · indexing and `unwrap` on user data**

A line without `;` or with a non-numeric price panics although the function promises a `Result`. Destructure with `let [_, price, qty] = parts[..] else` and convert errors with `map_err`.

**PR comment:** "Blocker: panics instead of `Err`"

</details>

<details><summary>Problem 2</summary>

**Line 7 · blocker · `as` turns a negative into a huge number**

`-1i64 as u64` is `u64::MAX`, with no error at all. Parse the quantity straight into `u64` so `parse` rejects the minus.

**PR comment:** "Blocker: `-1` gives a gigantic total"

</details>

<details><summary>Problem 3</summary>

**Line 7 · important · overflow is not handled**

In a debug build overflow panics, in release it silently wraps around. Use `checked_mul` and `checked_add`.

**PR comment:** "`checked_mul`/`checked_add`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** `lines()` handles both `\n` and `\r\n`, and empty input simply gives a total of 0. There is no need to strip `\r` separately.

</details>

<details><summary>Comments that do not count</summary>

`Result<u64, String>`: a library is better off with its own error type holding the line number and the cause. The product name is not checked.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/order_lines.rs](code/src/fixed/order_lines.rs), [code/tests/order_lines.rs](code/tests/order_lines.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test order_lines
```

</details>

<details><summary>Related materials</summary>

- [05 · Error handling](../modules/05-error-handling/overview.en.md)

</details>

<details><summary>Sources</summary>

- [u64::checked_mul](https://doc.rust-lang.org/std/primitive.u64.html#method.checked_mul)
- [Type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)

</details>
