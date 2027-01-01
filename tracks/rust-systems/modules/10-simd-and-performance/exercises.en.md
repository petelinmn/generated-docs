---
title: "Exercises: 10 · SIMD and performance"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# Exercises: 10 · SIMD and performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The highest price

**Task:** find the maximum so that the loop is vectorised. Compare with a variant that stops at a special value.

<details>
<summary>Hint</summary>


An accumulator and `max` without an exit from the middle.


</details>

<details>
<summary>Solution</summary>


```rust
use std::{hint::black_box, time::{Duration, Instant}};

/// The biggest price. `max` of u32 is a whole operation of the processor, so the loop is vectorised.
fn biggest(prices: &[u32]) -> Option<u32> {
    let (first, rest) = prices.split_first()?;
    Some(rest.iter().fold(*first, |max, p| max.max(*p)))
}

/// The same with a way out in the middle: no vectorisation.
fn biggest_until(prices: &[u32], stop: u32) -> Option<u32> {
    let mut max = *prices.first()?;
    for p in prices {
        if *p == stop { break; }
        max = max.max(*p);
    }
    Some(max)
}

fn best<T>(work: impl Fn() -> T) -> Duration {
    (0..100).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let prices: Vec<u32> = (1..50_000).collect();
    println!("{:?} {:?} {:?}", biggest(&prices), biggest_until(&prices, 0), biggest(&[]));
    let (a, b) = (best(|| biggest(black_box(&prices))), best(|| biggest_until(black_box(&prices), 0)));
    println!("the exit costs at least 2 times: {}", b > a * 2);
}
```

```text
Some(49999) Some(49999) None
the exit costs at least 2 times: true
```

If an exit is needed, compute in blocks of 64: no checks inside a block, and after a block look whether there is a special value.


</details>

## 2. Lay data out

**Task:** a particle of a game: a position (3 × `f32`), a speed (3 × `f32`), a name `String`, creation time, a colour. Positions are updated every frame, a name is printed once a second. How to lay it out?

<details>
<summary>Hint</summary>


What is read together in the hot loop?


</details>

<details>
<summary>Solution</summary>

The position and the speed are hot: a separate `Vec<Motion>` of 24 bytes or six arrays of `f32`. The cold, the name, time and colour, go to another `Vec` with the same index.

All 24 bytes are read, so the difference between an AoS of `Motion` and a full SoA is small: a full SoA is easier to vectorise. Measuring decides.

</details>

## 3. Trust a number

**Task:** a colleague shows: "the new variant is 40% faster": one run of `cargo run`, 100 elements, first the old, then the new. What is wrong?

<details>
<summary>Hint</summary>


At least four remarks.


</details>

<details>
<summary>Solution</summary>

1. No `--release`.
2. One run: the spread is unknown.
3. 100 elements fit into L1, real data do not.
4. The second variant got a warm cache and allocator.
5. No `black_box`: a part of the work might have disappeared.
6. It is not said what share of the whole program this takes.

</details>
