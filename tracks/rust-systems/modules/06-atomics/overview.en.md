---
title: "06 · Atomics"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 06-atomics
part: 2
levels: [1, 2, 3, 4]
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Atomics

🌐 [Русский](overview.ru.md) · **English**

> An atomic is a number that several threads change without a lock. The difficulty is not in the number but in what is seen around it.

## In brief

The module is about indivisible operations, about passing data to another thread with one flag, and about a lock and a channel of your own.

## Key ideas

- "Read, add, write" is three actions, someone gets in between.
- `fetch_add`, `swap`, `compare_exchange` are indivisible.
- `Release` when writing a flag and `Acquire` when reading it pass the data.
- `Relaxed` is only about the number itself.
- `Mutex` first, atomics when it was measured.

## Minimal example

```rust
use std::{
    sync::atomic::{AtomicU64, Ordering::Relaxed},
    thread,
};

fn run(add: fn(&AtomicU64)) -> u64 {
    let sold = AtomicU64::new(0);
    thread::scope(|s| {
        for _ in 0..4 {
            s.spawn(|| for _ in 0..1_000_000 { add(&sold); });
        }
    });
    sold.into_inner()
}

fn main() {
    let separate = run(|n| n.store(n.load(Relaxed) + 1, Relaxed)); // read, then write
    let together = run(|n| { n.fetch_add(1, Relaxed); }); // one indivisible action
    println!("lost some: {}", separate < 4_000_000);
    println!("fetch_add: {together}");
}
```

```text
lost some: true
fetch_add: 4000000
```

## When to use it and when not

| Task | With what |
|---|---|
| a counter, a stop flag | an atomic |
| several related fields | `Mutex` |
| pass a task | a channel |
| fill once | `OnceLock` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a counter, a race, publishing data |
| [2. Advanced](advanced.en.md) | compare_exchange, your own lock and channel |
| [3. Expert](expert.en.md) | orderings, SeqCst, loom, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 06-atomics level 5` |
| 6. Tests | not created yet — `/learn rust-systems 06-atomics level 6` |

## Related materials

- [Aliasing and Miri](../05-aliasing-and-miri/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Atomics in Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.en.md)
- [11 · Threads and limits (Rust Wasm)](../../../rust-wasm/modules/11-threads-and-limits/overview.en.md)
- [05 · Interrupts (Rust embedded)](../../../rust-embedded/modules/05-interrupts/overview.en.md)
