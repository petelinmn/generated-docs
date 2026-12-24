---
title: "19 · Performance and memory: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 19 · Performance and memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Rust is often chosen for speed but speed does not come by itself: it depends on the build mode and the number of memory accesses. In [module 04](../04-collections-and-strings/basics.en.md) a vector and a string already grew dynamically and in [module 11](../11-smart-pointers/basics.en.md) values lay on the heap. By the end of the module the reader can:

- tell the `dev` and `release` profiles apart and know how they differ besides speed;
- count memory allocations and reduce them: `with_capacity`, buffer reuse, borrowing instead of cloning;
- measure code correctly: `release`, `black_box`;
- manage the capacity of a vector.

## The model: two cost items

A program has two main cost items: **processor work** and **memory accesses**. The first depends on the build profile: `dev` compiles quickly but optimizes almost nothing and includes overflow checks; `release` compiles slowly and optimizes. The second depends on the number of heap **allocations**: each allocation is an allocator call and growing a vector by doubling gives a series of reallocations. An analogy: moving house. If the number of boxes (the capacity) is known in advance one truck is enough; otherwise things have to be reloaded several times. The main rule of optimization: measure first, then change.

```mermaid
flowchart LR
  P["program"] --> B{"build profile"}
  B -->|"dev"| D["fast compile, slow code, overflow panics"]
  B -->|"release"| R["slow compile, fast code, overflow wraps"]
  P --> A["allocations"]
  A --> C["with_capacity / reuse / borrow"]
```

## dev and release

`src/main.rs`:

```rust
use std::hint::black_box;

fn main() {
    println!("debug assertions: {}", cfg!(debug_assertions));
    let value: u8 = black_box(255);
    println!("{}", value + 1);
}
```

```console
$ cargo run -q --release
debug assertions: false
0
$ cargo run -q
debug assertions: true

thread 'main' panicked at src\main.rs:6:20:
attempt to add with overflow
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

Speed is not the only difference: in `dev` integer overflow panics, in `release` the value wraps by default. If overflow is possible say so explicitly: `checked_add`, `wrapping_add`, `saturating_add`.

## Vector growth

These examples count allocator calls with their own wrapper around the system one; built with `opt-level=3`.

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

fn main() {
    count("push into Vec::new", || {
        let mut v = Vec::new();
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("with_capacity", || {
        let mut v = Vec::with_capacity(1000);
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("collect a range", || (0..1000u32).collect::<Vec<_>>());
}
```

```text
push into Vec::new: 9
with_capacity: 1
collect a range: 1
```

## Strings and cloning

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

use std::fmt::Write;

fn main() {
    let words: Vec<String> = (0..100).map(|i| format!("w{i}")).collect();

    count("clone every word", || words.clone());
    count("borrow every word", || {
        words.iter().map(String::as_str).collect::<Vec<&str>>()
    });
    count("format! then push_str", || {
        let mut out = String::with_capacity(1024);
        for word in &words {
            out.push_str(&format!("{word};"));
        }
        out
    });
    count("write! into one buffer", || {
        let mut out = String::with_capacity(1024);
        for word in &words {
            write!(out, "{word};").unwrap();
        }
        out
    });
}
```

```text
clone every word: 101
borrow every word: 1
format! then push_str: 101
write! into one buffer: 1
```

## Reusing a buffer

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

fn main() {
    let input = "alpha\nbeta\ngamma\ndelta\n".repeat(25);

    count("a new String per line", || {
        input
            .lines()
            .map(|line| line.to_uppercase().len())
            .sum::<usize>()
    });
    count("one reused buffer", || {
        let mut buffer = String::with_capacity(16);
        let mut total = 0;
        for line in input.lines() {
            buffer.clear(); // keeps the allocation
            buffer.push_str(line);
            buffer.make_ascii_uppercase();
            total += buffer.len();
        }
        total
    });
}
```

```text
a new String per line: 100
one reused buffer: 1
```

## Capacity

```rust
fn main() {
    let mut data: Vec<u8> = Vec::with_capacity(10_000);
    data.extend_from_slice(&[1, 2, 3]);
    data.clear();
    println!(
        "after clear: len {} capacity {}",
        data.len(),
        data.capacity()
    );
    data.shrink_to_fit();
    println!("after shrink: capacity {}", data.capacity());

    let mut queue = vec![1, 2, 3];
    let batch = std::mem::take(&mut queue); // moves the buffer out, no copy
    println!("{batch:?} {queue:?} {}", queue.capacity());
}
```

```text
after clear: len 0 capacity 10000
after shrink: capacity 0
[1, 2, 3] [] 0
```

## A scenario: measuring in dev and release

Two implementations of a sum of a million numbers: an index loop and an iterator. A measurement in the `dev` profile is misleading: there are no optimizations and the bounds checks and iterator abstractions show at full price. So measure only in `--release`. Absolute values depend on the machine; the ratios between lines matter.

```rust
use std::hint::black_box;
use std::time::Instant;

fn sum_loop(values: &[u64]) -> u64 {
    let mut total = 0;
    for i in 0..values.len() {
        total += values[i];
    }
    total
}

fn sum_iter(values: &[u64]) -> u64 {
    values.iter().sum()
}

fn time(label: &str, work: impl Fn() -> u64) {
    let start = Instant::now();
    let mut result = 0;
    for _ in 0..20 {
        result = black_box(work());
    }
    // Only the ratio between lines matters: absolute times depend on the machine.
    println!("{label}: result {result}, {:?}", start.elapsed());
}

fn main() {
    let values: Vec<u64> = (0..1_000_000).collect();
    time("index loop", || sum_loop(black_box(&values)));
    time("iterator  ", || sum_iter(black_box(&values)));
}
```

```console
$ cargo run -q
index loop: result 499999500000, 164.1544ms
iterator  : result 499999500000, 84.4928ms
$ cargo run -q --release
index loop: result 499999500000, 17.146ms
iterator  : result 499999500000, 16.4422ms
```

### Walkthrough

- The results (`result`) are the same in all runs: optimization does not change the meaning of the program.
- In `dev` the time is several times larger than in `release` (here about 10 and 5 times); the speed of solutions cannot be compared in `dev`.
- `black_box` keeps the compiler from replacing the work with a ready answer: without it the computation could vanish in `release` and the measurement would show zero.
- For serious measurements repetition and statistics (the `criterion` library) and a profiler are used; a single `Instant` is good for an order of magnitude.

## When to use what

| Situation | What to do |
|---|---|
| estimate speed | only `cargo run --release`, with `black_box` |
| the number of elements is known | `Vec::with_capacity(n)` |
| strings are built in a loop | `write!` into one buffer instead of `format!` at every step |
| a buffer is needed on every iteration | create it once and call `clear()` |
| data is needed only for reading | borrow `&str`/`&[T]` instead of `clone()` |
| code is slow and the cause is unknown | a profiler and not guesses |

Comparison with analogues: Similar materials: [C# performance](../../../csharp/modules/19-performance/overview.en.md), [Go profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md), [Python](../../../python/modules/18-performance/overview.en.md). Rust has no garbage collector so the price of memory is visible in code as explicit allocations and clones and not as pauses. The price is that one has to choose between a clone, a borrow and shared ownership. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why does a thousand `push` calls into `Vec::new()` give 9 allocations while `with_capacity(1000)` gives one?
2. What changes in the scenario if `black_box` is removed and the build is `--release`?
3. How does `buffer.clear()` differ from creating a new `String` on every iteration?

<details>
<summary>Answers</summary>

1. The vector grows by doubling (4, 8, 16, … 1024 elements): each growth allocates new memory and moves the data; `with_capacity(1000)` allocates the needed amount at once.
2. The compiler may see that the result is known in advance or unused and remove the computation: the measurement shows almost zero and says nothing about the code.
3. `clear()` resets the length but keeps the allocated memory; a new `String` calls the allocator every time (100 allocations against 1 in the example).

</details>

## Summary

- `dev` and `release` differ in speed and overflow behavior; measuring is meaningful only in `release`.
- Growth of a vector by doubling gives a series of allocations; `with_capacity` and `collect` reduce them to one.
- A clone of every string costs an allocation: borrowing and `write!` into one buffer avoid them.
- Buffer reuse (`clear()`) keeps the capacity; `shrink_to_fit` frees the excess.
- Measure first (`black_box`, repetitions, a profiler) and optimize after.

**Next:** how to put everything learned into idiomatic and maintainable code — in [module 20](../20-design-and-idioms/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Collections and strings](../../modules/04-collections-and-strings/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [18 · Unsafe and FFI](../../modules/18-unsafe-and-ffi/overview.en.md)
- [C# performance](../../../csharp/modules/19-performance/overview.en.md)
- [Go performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [std::hint::black_box](https://doc.rust-lang.org/std/hint/fn.black_box.html)
- [std::alloc::GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [rustc: codegen options](https://doc.rust-lang.org/rustc/codegen-options/index.html)
