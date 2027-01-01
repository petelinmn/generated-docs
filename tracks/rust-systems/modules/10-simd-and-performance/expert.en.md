---
title: "10 · SIMD and performance: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD and performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## std::arch: instructions directly

To count lines in a file is to compare every byte with `\n`. AVX2 compares 32 at once:

```rust
#[cfg(target_arch = "x86_64")]
use std::arch::x86_64::*;
use std::{hint::black_box, time::{Duration, Instant}};

/// Number of lines in the file of the store.
fn lines(text: &[u8]) -> usize {
    #[cfg(target_arch = "x86_64")]
    if is_x86_feature_detected!("avx2") {
        // SAFETY: the processor has just said that it knows AVX2.
        return unsafe { lines_avx2(text) };
    }
    lines_simple(text)
}

fn lines_simple(text: &[u8]) -> usize {
    let mut n = 0;
    for byte in text { if *byte == b'\n' { n += 1; } }
    n
}

#[cfg(target_arch = "x86_64")]
#[target_feature(enable = "avx2")]
fn lines_avx2(text: &[u8]) -> usize {
    let (blocks, rest) = text.as_chunks::<32>();
    let wanted = _mm256_set1_epi8(b'\n' as i8); // 32 copies of the letter
    let mut n = 0;
    for block in blocks {
        // SAFETY: the block has exactly 32 bytes; `loadu` needs no alignment.
        let bytes = unsafe { _mm256_loadu_si256(block.as_ptr().cast()) };
        let equal = _mm256_cmpeq_epi8(bytes, wanted); // 32 comparisons at once
        n += _mm256_movemask_epi8(equal).count_ones() as usize; // one bit from each
    }
    n + lines_simple(rest)
}

fn best(work: impl Fn() -> usize) -> Duration {
    (0..30).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let text = "sencha;450;5\n".repeat(100_000);
    let text = text.as_bytes();
    println!("{} {}", lines(text), lines_simple(text));
    let (fast, simple) = (best(|| lines(black_box(text))), best(|| lines_simple(black_box(text))));
    println!("faster than the plain loop: {}", fast < simple);
    println!("speed above 10 GB/s: {}", text.len() as f64 / fast.as_secs_f64() > 10e9);
}
```

```text
100000 100000
faster than the plain loop: true
speed above 10 GB/s: true
```

| Step | What comes out |
|---|---|
| `_mm256_set1_epi8` | 32 copies of the wanted byte |
| `_mm256_loadu_si256` | 32 bytes of text |
| `_mm256_cmpeq_epi8` | `FF` where it matched, `00` where not |
| `_mm256_movemask_epi8` | one bit from each byte, a `u32` |
| `count_ones` | the number of matches |

**A choice at run time.** `is_x86_feature_detected!` asks the processor and remembers the answer. `#[target_feature]` allows the instructions only in this function. Calling it without a check is UB, so a call from ordinary code requires `unsafe`. The check is done outside the loop: a function with another set of instructions is not inlined into the caller.

Since Rust 1.87 most `std::arch` instructions that do not work with pointers are safe inside a `#[target_feature]` function. So `unsafe` is left only at the load.

The ready one for this task is the crate `memchr`. Write your own when there is no ready one.

| Means | Portability |
|---|---|
| autovectorisation | any |
| the crate `wide` | stable, its own notation |
| `std::simd` | only nightly |
| `std::arch` | separate code for x86 and ARM |

## Find the hot place

| Means | What it shows |
|---|---|
| `perf record -g`, `samply`, `cargo flamegraph` | where time goes |
| `perf stat -d` | cache misses, wrong predictions, instructions per cycle |
| `cargo asm`, Compiler Explorer | what the code turned into |
| `valgrind --tool=cachegrind` | the number of instructions: does not depend on noise, suits CI |
| `heaptrack`, `dhat` | allocations |

Names in a profile need debug information: `[profile.release] debug = "line-tables-only"`.

How to read `perf stat`: less than one instruction per cycle with many misses means waiting for memory, the layout has to change. About three or four means computing at the limit, SIMD or less work will help.

## Amdahl's law

What took 20% of the time was made 8 times faster: 0.8 + 0.2 / 8 = 0.825 is left, so the program is 21% faster. Therefore the first question is what share this place takes.

## Gotchas

- **AVX-512 and frequency:** on some processors heavy instructions lowered the frequency of the whole core.
- **The tail** shorter than a block is forgotten or not covered by a test. Lengths 0, 1, 31, 32, 33 are a must.
- **Alignment:** `_mm256_load_si256` needs 32 bytes, `loadu` does not and is hardly slower on modern processors.
- **The placement of code** changes the result by a few percent: a difference of 2% is not discussed.
- **The same data** in a measurement train the predictor, in real life it is worse.
- **SIMD and `f32`** give another last digit: tests compare with a tolerance.

## Interview questions

<details>
<summary>Why is walking by columns slow?</summary>


Every cell is in a new cache line.


</details>

<details>
<summary>AoS against SoA?</summary>


A whole record against one field of all.


</details>

<details>
<summary>What does `black_box` do?</summary>


Keeps the compiler from throwing away or computing in advance.


</details>

<details>
<summary>Why is a sum of `f32` not vectorised?</summary>


The order of additions affects rounding.


</details>

<details>
<summary>How to allow it?</summary>


Several independent sums.


</details>

<details>
<summary>Why does sorting speed up a loop with an `if`?</summary>


The processor begins to guess the branch right.


</details>

<details>
<summary>What does `target-cpu=native` threaten?</summary>


The program crashes on a processor without these instructions.


</details>

<details>
<summary>Why `#[target_feature]`?</summary>


It allows instructions in one function; the call goes after a check.


</details>

<details>
<summary>What do few instructions per cycle mean?</summary>


The processor waits: memory or wrong predictions.


</details>

<details>
<summary>What to do first?</summary>


A profile: find a place with a big share.


</details>

## Code review checklist

- The gain is confirmed by numbers before and after on real data.
- There is a simple variant nearby, and a test compares both.
- Tails are checked.
- `unsafe` is needed by measurement and not by habit.
- The set of instructions is checked at run time.
- The data are laid out for the walk.

## Related materials

- [Data layout](../01-memory-layout/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)
- [SIMD and GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)

## Sources

- [std::arch](https://doc.rust-lang.org/std/arch/)
- [Intel Intrinsics Guide](https://www.intel.com/content/www/us/en/docs/intrinsics-guide/index.html)
- [Algorithms for Modern Hardware](https://en.algorithmica.org/hpc/)
