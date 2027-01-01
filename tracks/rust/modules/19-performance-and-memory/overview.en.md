---
title: "19 · Performance and memory"
lang: en
track: rust
kind: module
doc: overview
slug: 19-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 19 · Performance and memory

🌐 [Русский](overview.ru.md) · **English**

> Rust gives predictable performance without a garbage collector, but does not make a program fast by itself: algorithm, allocations and build settings decide, and measurement tells.

## In short

Profiles, allocation counts, type layout and a simple measurement were checked by running Rust 1.100.1 on Windows x86-64.

## Key ideas

- Measure release builds only.
- Algorithm and data structure first, micro-optimizations later.
- Needless allocations are a common and easily fixed loss.
- An enum is as large as its biggest variant.
- `black_box` keeps the optimizer from discarding the work being measured.

## Minimal example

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

## When to use and when not

| Observation | What to do |
|---|---|
| Slow under `cargo run` | check `--release` |
| Many allocations | `with_capacity`, borrowing, reuse |
| Large elements in a collection | move the rare big variant into a `Box` |
| Slow builds | fewer generics and dependencies, `dev` settings |
| Measurements are fine | change nothing |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | build profiles, allocations |
| [2. Advanced theory](advanced.en.md) | type layout, measuring, build tuning |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 19-performance-and-memory level 5` |
| 6. Tests | not created yet — `/learn rust 19-performance-and-memory level 6` |

## Related materials

- [04 · Collections and strings](../../modules/04-collections-and-strings/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [18 · Unsafe and FFI](../../modules/18-unsafe-and-ffi/overview.en.md)
- [C# performance](../../../csharp/modules/19-performance/overview.en.md)
- [Go performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [11 · Diagnostics and performance (Rust async)](../../../rust-async/modules/11-diagnostics/overview.en.md)
- [12 · Performance and delivery (Rust web)](../../../rust-web/modules/12-delivery/overview.en.md)
- [10 · Performance of a tool (Rust CLI)](../../../rust-cli/modules/10-performance/overview.en.md)
- [10 · SIMD and performance (Rust systems)](../../../rust-systems/modules/10-simd-and-performance/overview.en.md)
