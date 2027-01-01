---
title: "10 · SIMD and performance: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD and performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [layout](../01-memory-layout/overview.en.md), [allocators](../07-allocators/overview.en.md) · **Time:** ~45 min

## What this module is about

A report on half a million orders takes long though there is one multiplication inside. The multiplication is not to blame. By the end of the module the reader can:

- measure so that the number can be trusted;
- explain when the cache helps;
- lay data out differently and get several times the speed.

## Model: a desk, a cupboard, a cellar

A paper on the desk is at hand (the cache). In the cupboard: one has to stand up. In the cellar (memory): a minute's walk. But from the cellar not a sheet is brought but a folder: a **cache line**, 64 bytes. If the next sheet needed is in the same folder, it is already on the desk.

```mermaid
flowchart LR
  A["registers<br>at once"] --- B["L1<br>~1 ns"] --- C["L2, L3<br>~4–20 ns"] --- D["memory<br>~100 ns"]
```

## How much the cellar costs

We walk along a chain where each address is known only from the previous cell:

```rust
use std::{hint::black_box, time::Instant};

/// Time of one step through a chain of cells scattered over `bytes` of memory.
fn step(bytes: usize) -> f64 {
    let n = bytes / 64; // one cell per cache line
    let mut next = vec![[0_u32; 16]; n];
    let (mut order, mut state): (Vec<u32>, u64) = ((0..n as u32).collect(), 1);
    for i in (1..n).rev() {
        state = state.wrapping_mul(6364136223846793005).wrapping_add(1442695040888963407);
        order.swap(i, (state >> 33) as usize % (i + 1));
    }
    for i in 0..n { next[order[i] as usize][0] = order[(i + 1) % n]; }
    let (mut at, steps) = (0, 2_000_000);
    for _ in 0..n.min(steps) { at = next[at as usize][0]; }
    let start = Instant::now();
    for _ in 0..steps { at = next[at as usize][0]; }
    black_box(at);
    start.elapsed().as_nanos() as f64 / steps as f64
}

fn main() {
    let (near, far) = (step(16 << 10), step(256 << 20));
    println!("16 KB: about a nanosecond or two: {}", near < 3.0);
    println!("256 MB: at least 20 times slower: {}", far > near * 20.0);
}
```

```text
16 KB: about a nanosecond or two: true
256 MB: at least 20 times slower: true
```

The instructions are the same, the difference is only in where the data are.

## Measuring honestly

The example is in the [overview](overview.en.md). The rules:

1. `--release`. A debug build is tens of times slower and in a different way.
2. `black_box` at the input and at the result.
3. Many runs. Take the **best** or the median: interference only adds time.
4. Data of the real size: with 100 lines everything fits into L1.
5. Compare in one process and on one machine.

For constant measuring take `criterion` or `divan`: they do this for you and show the spread.

## The order of walking

```rust
use std::{hint::black_box, time::{Duration, Instant}};

const SIDE: usize = 4096;

fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..5).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let table = vec![1_u32; SIDE * SIDE]; // 64 MB, row after row
    let rows = best(|| {
        let mut sum = 0_u32;
        for y in 0..SIDE { for x in 0..SIDE { sum = sum.wrapping_add(black_box(&table)[y * SIDE + x]); } }
        sum
    });
    let columns = best(|| {
        let mut sum = 0_u32;
        for x in 0..SIDE { for y in 0..SIDE { sum = sum.wrapping_add(black_box(&table)[y * SIDE + x]); } }
        sum
    });
    println!("by columns is at least 3 times slower: {}", columns > rows * 3);
}
```

```text
by columns is at least 3 times slower: true
```

The sum is the same. By rows the next cell has already come in the same folder, and the processor has noticed the movement forward and brings the next ones in advance (**prefetch**). By columns every cell is a new folder from which 4 bytes of 64 were taken.

## What lies with what

An order takes 128 bytes, and the sum needs 8:

```rust
use std::{hint::black_box, time::{Duration, Instant}};

#[derive(Clone)]
struct Order { price: u32, count: u32, note: [u8; 120] }

/// The same data, but each field has an array of its own.
struct Orders { prices: Vec<u32>, counts: Vec<u32>, notes: Vec<[u8; 120]> }

fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..10).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    const N: usize = 500_000;
    let together = vec![Order { price: 450, count: 2, note: [0; 120] }; N];
    let apart = Orders { prices: vec![450; N], counts: vec![2; N], notes: vec![[0; 120]; N] };

    let a = best(|| black_box(&together).iter().map(|o| u64::from(o.price) * u64::from(o.count)).sum::<u64>());
    let b = best(|| {
        let orders = black_box(&apart);
        orders.prices.iter().zip(&orders.counts).map(|(p, c)| u64::from(*p) * u64::from(*c)).sum::<u64>()
    });
    println!("one order: {} bytes, the sum needs 8 of them", size_of::<Order>());
    println!("separate arrays are at least 5 times faster: {}", a > b * 5);
    let _ = (together[0].note, apart.notes.len());
}
```

```text
one order: 128 bytes, the sum needs 8 of them
separate arrays are at least 5 times faster: true
```

| | AoS: an array of structures | SoA: a structure of arrays |
|---|---|---|
| one whole record | fast | gather by pieces |
| one field of all | 120 extra bytes for each | in a row, and SIMD works |
| code | familiar | longer |

The middle way is to divide fields into **hot** and **cold**: `price` and `count` together, the note apart. Often this is enough.

## When to use

- There are more data than fit into L2 (hundreds of kilobytes), and they are walked in a row.
- One or two fields of a big structure.

**Does not fit:** a hundred records, code with input and output. One trip to a database is millions of cycles.

The best structure for small data is `Vec`. A search in a row among 30 elements is often faster than `HashMap`.

## Try it yourself

<details>
<summary>Reduce `SIDE` to 64 in `stride`.</summary>


The difference almost disappears: 16 KB lie in L1 as a whole.


</details>

<details>
<summary>Why do both ways in `soa` return `u64` and not `u32`?</summary>


The sum 500,000 × 900 = 450 million still fits into `u32`, but with ten times more data it overflows.


</details>

## Beginner mistakes

- ❌ Speeding up what seems slow → ✅ a profiler.
- ❌ Measuring `cargo run` → ✅ `--release`.
- ❌ `Vec<Vec<T>>` for a table → ✅ one `Vec` and the index `y * w + x`.
- ❌ `LinkedList` → ✅ `Vec`, `VecDeque`.

## Summary

- Memory is tens of times slower than the cache.
- A cache line is 64 bytes: use all of it.
- The order of walking and the layout give more than clever instructions.

**Next:** a program that does not even have `std` is in [module 11](../11-no-std-and-runtime/overview.en.md).

## Related materials

- [Data layout](../01-memory-layout/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)
- [SIMD and GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)

## Sources

- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [std::hint::black_box](https://doc.rust-lang.org/std/hint/fn.black_box.html)
- [criterion](https://docs.rs/criterion/latest/criterion/)
