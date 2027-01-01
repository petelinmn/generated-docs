---
title: "06 · Atomics: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Atomics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## When SeqCst is needed

`Release` and `Acquire` tie a write and a read of **one** atomic. But there is a task where each writes its own and reads the other's: "I raise a flag and look whether the other has raised theirs".

```rust
use std::{
    sync::{Barrier, atomic::{AtomicU32, Ordering::{self, Acquire, Release, SeqCst}}},
    thread,
};

/// Two threads: "raise my flag, then look at the flag of the other". Did both see nothing?
fn both_missed(write: Ordering, read: Ordering) -> u32 {
    let (a, b) = (AtomicU32::new(0), AtomicU32::new(0));
    let (ready, mut missed) = (Barrier::new(2), 0);
    for _ in 0..30_000 {
        a.store(0, SeqCst);
        b.store(0, SeqCst);
        let look = |mine: &AtomicU32, other: &AtomicU32| {
            ready.wait();
            mine.store(1, write);
            other.load(read)
        };
        let (x, y) = thread::scope(|s| {
            let first = s.spawn(|| look(&a, &b));
            (look(&b, &a), first.join().unwrap())
        });
        missed += u32::from(x == 0 && y == 0);
    }
    missed
}

fn main() {
    println!("Release + Acquire: it happens: {}", both_missed(Release, Acquire) > 0);
    println!("SeqCst: {}", both_missed(SeqCst, SeqCst));
}
```

```text
Release + Acquire: it happens: true
SeqCst: 0
```

With `Release` and `Acquire` both sometimes see a zero: the processor put the write aside into a buffer and read earlier. This happens on Intel too. `SeqCst` requires one order of all such operations, and at least one sees the other.

Such a scheme stands in algorithms "check whether the receiver fell asleep" and in epochs from [module 09](../09-lock-free/overview.en.md).

## What turns into what

| Operation | x86-64 | ARM64 |
|---|---|---|
| `load(Relaxed)` | `mov` | `ldr` |
| `load(Acquire)` | `mov` | `ldar` / `ldapr` |
| `store(Release)` | `mov` | `stlr` |
| `store(SeqCst)` | `xchg` | `stlr` |
| `fetch_add` | `lock xadd` | `ldadd` |

On x86 `Acquire` and `Release` are free: the processor itself hardly reorders. So a mistake in an ordering is not seen there, but the compiler reorders on any platform.

## Fences

`fence(Acquire)` ties all previous `Relaxed` reads with what follows. An example is a reference counter: `Release` at a decrease is enough for everyone, and only the last one needs `Acquire`. The full version is in the [exercise](exercises.en.md).

## loom: all orders

Miri tries random orders, **loom** goes through all that the model allows:

```rust
use loom::{
    sync::{Arc, atomic::{AtomicU32, Ordering::Relaxed}},
    thread,
};

fn main() {
    loom::model(|| { // runs the body for every possible order of steps
        let left = Arc::new(AtomicU32::new(1));
        let buyers: Vec<_> = (0..2)
            .map(|_| {
                let left = left.clone();
                thread::spawn(move || {
                    let seen = left.load(Relaxed);
                    if seen > 0 {
                        left.store(seen - 1, Relaxed); // someone may have been here in between
                        1
                    } else {
                        0
                    }
                })
            })
            .collect();
        let sold: u32 = buyers.into_iter().map(|b| b.join().unwrap()).sum();
        assert!(sold <= 1, "sold {sold} packs of 1");
    });
}
```

```text
thread 'main' (60491) panicked at src/main.rs:24:9:
sold 2 packs of 1
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

For a check a type is built on atomics from `loom` instead of `std` (through `cfg(loom)`). The search grows very quickly: two or three threads, a few operations, no spinning.

## Reference of orderings

| | What is guaranteed |
|---|---|
| `Relaxed` | indivisibility and one order of changes of **this** atomic |
| `Release` / `Acquire` | plus happens-before between a seen write and a read |
| `AcqRel` | both sides for a read-write operation |
| `SeqCst` | plus one order of all `SeqCst` operations |

A `load` cannot be `Release`, a `store` cannot be `Acquire`: there is a panic, and more often an error of a check at compile time.

## Gotchas

- **`Relaxed` is not "an old value":** read-write operations always see the latest.
- **An `Acquire` read does not "wait" for a write**, it only orders if it has seen it.
- **Mixing** an atomic and an ordinary access at the same time is a race even if the ordinary one is a read.
- **`compare_exchange_weak` without a loop** sometimes refuses for no reason.
- **`AtomicU128`** is not everywhere; two `AtomicU64` do not replace it.
- **The compiler does not throw a waiting loop away**, but with `while !flag {}` on an ordinary variable it has the right to.

## Interview questions

<details>
<summary>Why do `load` and `store` instead of `fetch_add` lose updates?</summary>


Another thread has time to write between them.


</details>

<details>
<summary>What does a pair `Release`/`Acquire` give?</summary>


Whoever has seen the write sees everything before it.


</details>

<details>
<summary>When is `Relaxed` enough?</summary>


When the number says nothing about any other data.


</details>

<details>
<summary>When is `SeqCst` needed?</summary>


When one order of operations on different atomics matters.


</details>

<details>
<summary>What is a data race?</summary>


Two unordered accesses, one is a write, at least one is not atomic. UB.


</details>

<details>
<summary>How does a data race differ from a race condition?</summary>


The second is a mistake in the logic of order, possible without UB.


</details>

<details>
<summary>Why `weak`?</summary>


It allows a false refusal, cheaper on ARM in a loop.


</details>

<details>
<summary>Why is a spin lock bad in an application?</summary>


Those waiting spend the processor, and the owner may be asleep.


</details>

<details>
<summary>Why is the increase in `Arc` `Relaxed`?</summary>


The one who clones already has a reference: the value is alive and seen.


</details>

<details>
<summary>How does loom differ from Miri?</summary>


It goes through orders completely, but its types are needed.


</details>

## Code review checklist

- Every ordering has an explanation of which operation it pairs with.
- A check and a change are one operation.
- Waiting does not spin longer than microseconds.
- `Sync` has a condition on `T`.
- There is a check in Miri, and loom for primitives of your own.
- `Mutex` did not fit by measurement and not by feeling.

## Related materials

- [Aliasing and Miri](../05-aliasing-and-miri/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Atomics in Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.en.md)

## Sources

- [Rust Atomics and Locks: Memory ordering](https://marabos.nl/atomics/memory-ordering.html)
- [C++ reference: std::memory_order](https://en.cppreference.com/w/cpp/atomic/memory_order)
- [loom](https://docs.rs/loom/latest/loom/)
