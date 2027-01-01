---
title: "10 · SIMD and performance"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 10-simd-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD and performance

🌐 [Русский](overview.ru.md) · **English**

> A processor computes faster than it receives data. So first think where the data lie and only then how to compute them.

## In brief

The module teaches to measure honestly, lay data out for the cache and handle several numbers with one instruction (**SIMD**).

## Key ideas

- Without a measurement there is nothing to speed up.
- A cache miss is dearer than a hundred additions.
- Data read together have to lie together.
- The compiler uses SIMD itself if a loop is simple.
- `std::arch` is for places where it did not manage.

## Minimal example

```rust
use std::{hint::black_box, time::{Duration, Instant}};

/// The best of several runs: everything that interferes only adds time.
fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..20).map(|_| {
        let start = Instant::now();
        black_box(work()); // the result is "used": the work will not be thrown away
        start.elapsed()
    }).min().unwrap()
}

fn main() {
    let prices: Vec<u32> = (0..1_000_000).collect();
    let thrown_away = (0..20).map(|_| {
        let start = Instant::now();
        let _ = prices.iter().map(|p| u64::from(*p)).sum::<u64>();
        start.elapsed()
    }).min().unwrap();
    let honest = best(|| black_box(&prices).iter().map(|p| u64::from(*p)).sum::<u64>());
    println!("without black_box under a microsecond: {}", thrown_away < Duration::from_micros(1));
    println!("with it: more than 20 microseconds: {}", honest > Duration::from_micros(20));
}
```

```text
without black_box under a microsecond: true
with it: more than 20 microseconds: true
```

The compiler threw the first computation away: nobody needs the result. `black_box` says "needed".

## When to use it and when not

| Case | What to do |
|---|---|
| slow, the reason is unknown | a profiler |
| a slow database query | repair the query |
| a hot loop over big data | this module |
| code runs once a minute | leave it clear |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | how to measure, the cache, laying data out |
| [2. Advanced](advanced.en.md) | autovectorisation, bounds checks, floating-point numbers |
| [3. Expert](expert.en.md) | std::arch, choosing at run time, profiling, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 10-simd-and-performance level 5` |
| 6. Tests | not created yet — `/learn rust-systems 10-simd-and-performance level 6` |

## Related materials

- [Data layout](../01-memory-layout/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)
- [SIMD and GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
