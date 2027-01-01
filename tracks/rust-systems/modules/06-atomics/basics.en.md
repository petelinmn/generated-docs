---
title: "06 · Atomics: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Atomics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [threads in Rust](../../../rust/modules/12-concurrency/overview.en.md), [aliasing](../05-aliasing-and-miri/overview.en.md) · **Time:** ~50 min

## What this module is about

The store counts sold packs in four threads. Each added a million, and the sum came out less than four. By the end of the module the reader can:

- explain where the sales went;
- choose an indivisible operation;
- pass data to another thread with a flag.

## Model: a board at the warehouse

The amount left is written on a board in chalk. A storekeeper looks at "10", goes to the desk, computes "9", returns and writes. During this time a second one did the same. Two packs were sold, and the board says 9. An **indivisible operation** is holding the chalk until you have written.

The second thing: the board hangs in the corridor, and the goods lie in a room. The word "ready" has to appear **after** the goods are put. Storekeepers follow this, but a processor and a compiler reorder actions unless asked.

## Lost updates

The example is in the [overview](overview.en.md). In the first case `load` and `store` are indivisible each but not together. `fetch_add` does everything at once.

| Operation | What it does |
|---|---|
| `load`, `store` | read, write |
| `fetch_add`, `fetch_sub`, `fetch_max`, `fetch_or` | change and return the former |
| `swap` | put the new, take the old |
| `compare_exchange(a, b)` | if there is `a`, write `b` |

There are atomics for `bool`, integers and pointers.

## Passing data

One thread puts a price and raises a flag, another waits for the flag and reads the price:

```rust
use std::{
    cell::UnsafeCell,
    hint,
    sync::atomic::{AtomicBool, Ordering::{Acquire, Release}},
    thread,
};

struct Slot {
    price: UnsafeCell<u64>,
    ready: AtomicBool,
}

// SAFETY: `price` is written before `ready` becomes true and only read after that.
unsafe impl Sync for Slot {}

static SLOT: Slot = Slot { price: UnsafeCell::new(0), ready: AtomicBool::new(false) };

fn main() {
    thread::spawn(|| {
        unsafe { *SLOT.price.get() = 450 }; // 1. the data
        SLOT.ready.store(true, Release); // 2. the flag: everything above is visible…
    });
    while !SLOT.ready.load(Acquire) { // 3. …to the one who saw the flag
        hint::spin_loop();
    }
    println!("{}", unsafe { *SLOT.price.get() });
}
```

```text
450
```

- **`Release`** on a write: everything I did **before** it must be seen.
- **`Acquire`** on a read: once I saw the flag, I see everything that was before it.

```mermaid
sequenceDiagram
  participant A as thread A
  participant F as flag
  participant B as thread B
  A->>A: price = 450
  A->>F: store(true, Release)
  F->>B: load(Acquire) → true
  B->>B: reads 450
```

This tie is called **happens-before**. It arises only if the reader has really seen what was written.

## What happens without it

```rust
use std::{
    cell::UnsafeCell,
    hint,
    sync::atomic::{AtomicBool, Ordering::Relaxed},
    thread,
};

struct Slot {
    price: UnsafeCell<u64>,
    ready: AtomicBool,
}

unsafe impl Sync for Slot {}

static SLOT: Slot = Slot { price: UnsafeCell::new(0), ready: AtomicBool::new(false) };

fn main() {
    thread::spawn(|| {
        unsafe { *SLOT.price.get() = 450 };
        SLOT.ready.store(true, Relaxed); // says nothing about the data
    });
    while !SLOT.ready.load(Relaxed) {
        hint::spin_loop();
    }
    println!("{}", unsafe { *SLOT.price.get() });
}
```

```text
error: Undefined Behavior: Data race detected between (1) non-atomic write on thread `unnamed-1` and (2) non-atomic read on thread `main` at alloc1
  --> src/main.rs:25:29
   |
25 |     println!("{}", unsafe { *SLOT.price.get() });
   |                             ^^^^^^^^^^^^^^^^^ (2) just happened here
help: and (1) occurred earlier here
  --> src/main.rs:19:18
   |
19 |         unsafe { *SLOT.price.get() = 450 };
   |                  ^^^^^^^^^^^^^^^^^^^^^^^
```

Miri found a **data race**: an ordinary write and an ordinary read are not ordered. This is UB. On Intel such code most likely works, on ARM it prints 0 sooner or later.

## Which ordering to take

| Ordering | When |
|---|---|
| `Relaxed` | a counter that is simply read at the end |
| `Release` on a write, `Acquire` on a read | a flag that opens data |
| `AcqRel` | `swap`, `fetch_*` that both accept and give |
| `SeqCst` | one order for several atomics is needed |

The counter from the overview is right with `Relaxed`: it is read after the threads have ended, and this is ordered already.

## When to use

| | An atomic | `Mutex` | A channel |
|---|---|---|---|
| protects | one number | any data | passing |
| waiting | none or spinning | the thread sleeps | the thread sleeps |
| making a mistake | easy | hard | hard |

**Does not fit:** two related atomics ("amount left" and "sum"): a half is seen between the writes. A `Mutex` is needed.

## Try it yourself

<details>
<summary>Remove `hint::spin_loop()`.</summary>


The answer is the same. The hint saves energy and yields to the neighbouring thread of the core.


</details>

<details>
<summary>Why can one not do with `static mut` and `Relaxed` in `publish`, "since it works on my computer"?</summary>


The compiler has the right to reorder two writes before it even comes to the processor.


</details>

## Beginner mistakes

- ❌ `load` + `store` instead of `fetch_add` → ✅ one operation.
- ❌ `SeqCst` everywhere "for reliability" → ✅ it does not repair logic.
- ❌ Waiting for a flag in an empty loop for seconds → ✅ `Condvar`, `park`, a channel.
- ❌ `Relaxed` for a flag with data → ✅ `Release` and `Acquire`.

## Summary

- Indivisibility saves the number, ordering saves everything else.
- `Release` gives, `Acquire` accepts.
- A data race is UB, Miri sees it.

**Next:** where memory comes from when `Box` asks for it is in [module 07](../07-allocators/overview.en.md).

## Related materials

- [Aliasing and Miri](../05-aliasing-and-miri/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Atomics in Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.en.md)

## Sources

- [std::sync::atomic](https://doc.rust-lang.org/std/sync/atomic/)
- [Mara Bos: Rust Atomics and Locks](https://marabos.nl/atomics/)
- [Rustonomicon: Atomics](https://doc.rust-lang.org/nomicon/atomics.html)
