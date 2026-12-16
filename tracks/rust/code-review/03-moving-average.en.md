---
title: "03 · A moving average"
lang: en
track: rust
kind: code-review
doc: task
slug: 03-moving-average
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 03 · A moving average 🟢

🌐 [Русский](03-moving-average.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A dashboard smooths metrics. Requirements:

- `averages(values, window)` returns the averages of all windows of length `window`, with the fraction.
- A window larger than the data, or equal to zero, gives an empty result.
- The values are arbitrary `u32`.

## Code

`moving_average.rs`:

```rust
pub fn averages(values: Vec<u32>, window: usize) -> Vec<f64> {
    let mut result = Vec::new();
    for start in 0..values.len() - window {
        let mut sum = 0u32;
        for value in &values[start..start + window] {
            sum += value;
        }
        result.push((sum / window as u32) as f64);
    }
    result
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers, 1 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · minor · the function takes ownership of the vector**

The data is only read. Accept `&[u32]` so the caller need not clone.

**PR comment:** "nit: `&[u32]` instead of `Vec<u32>`"

</details>

<details><summary>Problem 2</summary>

**Line 3 · blocker · off by one and an unsigned underflow**

There are `len - window + 1` windows and the loop makes one fewer: the last value is lost. With `window > len` the `usize` subtraction panics in debug and gives a huge bound in release. `slice::windows` handles both.

**PR comment:** "Blocker: the last window is lost, a large window panics"

</details>

<details><summary>Problem 3</summary>

**Line 6 · important · the sum overflows `u32`**

The values are arbitrary `u32`, so two large ones already overflow. Add them up in `u64`.

**PR comment:** "Sum in `u64`"

</details>

<details><summary>Problem 4</summary>

**Line 8 · blocker · integer division before conversion, zero unchecked**

The fraction is gone before `as f64`; convert both sides first and divide afterwards. With `window == 0` this divides by zero and panics. `windows(0)` panics too, so an explicit check is needed.

**PR comment:** "Blocker: the average is truncated, `window = 0` crashes"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 2.** The missing `Vec::with_capacity` is not worth a comment: correctness comes first. The compiler infers the element type from `push`.

</details>

<details><summary>Comments that do not count</summary>

Each window is summed afresh, O(n·window); a running sum would give O(n). Worth changing only if it shows in a profile.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/moving_average.rs](code/src/fixed/moving_average.rs), [code/tests/moving_average.rs](code/tests/moving_average.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test moving_average
```

</details>

<details><summary>Related materials</summary>

- [02 · Ownership and borrowing](../modules/02-ownership-and-borrowing/overview.en.md)
- [10 · Closures and iterators](../modules/10-closures-and-iterators/overview.en.md)

</details>

<details><summary>Sources</summary>

- [slice::windows](https://doc.rust-lang.org/std/primitive.slice.html#method.windows)
- [Integer overflow](https://doc.rust-lang.org/reference/expressions/operator-expr.html#overflow)

</details>
