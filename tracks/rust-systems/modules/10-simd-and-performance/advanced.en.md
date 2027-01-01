---
title: "10 · SIMD and performance: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD and performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Autovectorisation

An SSE2 register holds four `u32`, an AVX2 one holds eight. The compiler itself turns a loop "one by one" into a loop "by four" if it is sure the answer does not change. This is **autovectorisation**.

What hinders it:

| Obstacle | What to do |
|---|---|
| an exit from the middle (`break`, `?`) | compute in blocks, check after a block |
| a call of a function that was not inlined | `#[inline]`, code in the same crate |
| dependence on the previous step | independent accumulators |
| addition of `f32`, `f64` | see below |
| `HashMap`, pointers | other data |

## Fractional numbers

Addition of `f32` depends on the order: `(a + b) + c` and `a + (b + c)` are rounded differently. The compiler has no right to change the order, so a sum is computed strictly one by one. The programmer gives permission explicitly:

```rust
use std::{hint::black_box, time::{Duration, Instant}};

fn simple(values: &[f32]) -> f32 {
    values.iter().sum() // strictly one after another: the order changes the rounding
}

fn lanes(values: &[f32]) -> f32 {
    let (blocks, rest) = values.as_chunks::<8>();
    let mut sums = [0.0; 8]; // eight independent sums
    for block in blocks {
        for (sum, value) in sums.iter_mut().zip(block) { *sum += value; }
    }
    sums.iter().sum::<f32>() + rest.iter().sum::<f32>()
}

fn best<T>(mut work: impl FnMut() -> T) -> Duration {
    (0..50).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let values = vec![0.1_f32; 100_000];
    let (a, b) = (best(|| simple(black_box(&values))), best(|| lanes(black_box(&values))));
    println!("{} and {}", simple(&values), lanes(&values));
    println!("eight sums are at least 4 times faster: {}", a > b * 4);
}
```

```text
9998.557 and 9998.735
eight sums are at least 4 times faster: true
```

The answers differ, and the second is **more exact**: the right one is 10,000, and less error piles up in each of the eight sums.

## Bounds checks

It is often advised to remove indexes for the sake of speed. Measure first:

```rust
use std::{hint::black_box, time::{Duration, Instant}};

fn by_index(prices: &[u32], counts: &[u32], out: &mut [u32]) {
    for i in 0..prices.len() {
        out[i] = prices[i].wrapping_mul(counts[i]); // in theory two checks at every step
    }
}

fn by_zip(prices: &[u32], counts: &[u32], out: &mut [u32]) {
    for ((out, price), count) in out.iter_mut().zip(prices).zip(counts) {
        *out = price.wrapping_mul(*count); // nothing to check
    }
}

fn best(work: fn(&[u32], &[u32], &mut [u32])) -> Duration {
    let (prices, counts, mut out) = (vec![450; 20_000], vec![2; 20_000], vec![0; 20_000]);
    (0..300).map(|_| {
        let t = Instant::now();
        work(black_box(&prices), black_box(&counts), black_box(&mut out));
        t.elapsed()
    }).min().unwrap()
}

fn main() {
    let (index, zip) = (best(by_index), best(by_zip));
    println!("the difference is under 30%: {}", index * 10 < zip * 13 && zip * 10 < index * 13);
}
```

```text
the difference is under 30%: false
```

There is no difference here: the compiler took the check out of the loop itself. Iterators are better anyway: they are clearer and do not depend on its wit. If a check has remained:

- take a slice of the needed length before the loop: `let counts = &counts[..prices.len()];`
- `as_chunks`, `windows`, `zip` instead of indexes;
- `get_unchecked` last of all and with a proof.

## Unpredictable branches

```rust
use std::{hint::black_box, time::{Duration, Instant}};

#[inline(never)]
fn with_if(values: &[u32], total: &mut [u64; 2]) {
    for v in values {
        if *v < 500 { total[0] += black_box(1); } else { total[1] = total[1].wrapping_mul(3) + 1; }
    }
}

fn best(mut work: impl FnMut()) -> Duration {
    (0..20).map(|_| { let t = Instant::now(); work(); t.elapsed() }).min().unwrap()
}

fn main() {
    let mut state = 1_u32;
    let mut values: Vec<u32> = (0..200_000).map(|_| {
        state ^= state << 13; state ^= state >> 17; state ^= state << 5; // a simple random generator
        state % 1000
    }).collect();
    let random = best(|| with_if(black_box(&values), black_box(&mut [0; 2])));
    values.sort();
    let sorted = best(|| with_if(black_box(&values), black_box(&mut [0; 2])));
    println!("sorted data are at least 2 times faster: {}", random > sorted * 2);
}
```

```text
sorted data are at least 2 times faster: true
```

The processor guesses the outcome of an `if` and works ahead. On random data it is wrong in half of the cases and throws away 15–20 cycles of work each time. The loop is the same, the data are the same, the order differs.

Techniques: sort in advance, compute without a branch (`n += (v < 500) as u64`), divide the data into two parts. The compiler often removes a branch itself, so again: measure.

## Build settings

```toml
[profile.release]
lto = "fat"         # optimise all crates together
codegen-units = 1   # slower build, faster program
panic = "abort"     # smaller code, catch_unwind stops working
```

`-C target-cpu=native` allows all instructions of this machine. On another one the program may crash with "illegal instruction".

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| one measurement | noise is bigger than the difference | many runs |
| `black_box` at every step of a loop | it breaks vectorisation itself | at the input and the output |
| `#[inline(always)]` everywhere | code grows, the instruction cache is small | only by measurement |
| `target-cpu=native` for distribution | a crash for others | a choice at run time |

## Related materials

- [Data layout](../01-memory-layout/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)
- [SIMD and GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)

## Sources

- [slice::as_chunks](https://doc.rust-lang.org/std/primitive.slice.html#method.as_chunks)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Compiler Explorer](https://godbolt.org/)
