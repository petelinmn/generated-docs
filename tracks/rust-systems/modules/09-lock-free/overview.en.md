---
title: "09 · Lock-free structures"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 09-lock-free
part: 3
levels: [1, 2, 3, 4]
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free structures

🌐 [Русский](overview.ru.md) · **English**

> Removing a lock is easy. It is hard to know when one may free memory that someone is perhaps still reading.

## In brief

The module is about structures where threads do not wait for each other under a lock: a queue for two, a stack, replacing data as a whole.

## Key ideas

- **Lock-free** means that if one thread fell asleep, the others go on.
- A queue "one writes, one reads" is simple and very fast.
- In the general case the main trouble is freeing memory.
- **Epochs**: free when everyone who could see it has left.
- The fastest of all is not to share data at all.

## Minimal example

A queue between two threads:

```rust
use std::{
    cell::UnsafeCell,
    hint,
    mem::MaybeUninit,
    sync::{Arc, atomic::{AtomicUsize, Ordering::{Acquire, Relaxed, Release}}},
    thread,
};

/// A queue for one writer and one reader.
struct Ring<T, const N: usize> {
    cells: [UnsafeCell<MaybeUninit<T>>; N],
    written: AtomicUsize, // changed only by the writer
    read: AtomicUsize, // changed only by the reader
}

// SAFETY: cells read..written belong to the reader, the others to the writer.
unsafe impl<T: Send, const N: usize> Sync for Ring<T, N> {}

struct Writer<T, const N: usize>(Arc<Ring<T, N>>);
struct Reader<T, const N: usize>(Arc<Ring<T, N>>);

fn ring<T, const N: usize>() -> (Writer<T, N>, Reader<T, N>) {
    let ring = Arc::new(Ring {
        cells: [const { UnsafeCell::new(MaybeUninit::uninit()) }; N],
        written: AtomicUsize::new(0),
        read: AtomicUsize::new(0),
    });
    (Writer(ring.clone()), Reader(ring))
}

impl<T, const N: usize> Writer<T, N> {
    fn push(&mut self, value: T) -> Result<(), T> { // &mut: two threads cannot write
        let written = self.0.written.load(Relaxed); // our own number
        if written - self.0.read.load(Acquire) == N {
            return Err(value); // full
        }
        // SAFETY: the cell is free: the reader has finished with it.
        unsafe { (*self.0.cells[written % N].get()).write(value) };
        self.0.written.store(written + 1, Release); // give the cell to the reader
        Ok(())
    }
}

impl<T, const N: usize> Reader<T, N> {
    fn pop(&mut self) -> Option<T> {
        let read = self.0.read.load(Relaxed);
        if read == self.0.written.load(Acquire) {
            return None; // empty
        }
        // SAFETY: the writer filled the cell and does not touch it until `read` grows.
        let value = unsafe { (*self.0.cells[read % N].get()).assume_init_read() };
        self.0.read.store(read + 1, Release); // give the cell back
        Some(value)
    }
}

impl<T, const N: usize> Drop for Ring<T, N> {
    fn drop(&mut self) {
        for i in *self.read.get_mut()..*self.written.get_mut() {
            unsafe { self.cells[i % N].get_mut().assume_init_drop() } // SAFETY: written, not read
        }
    }
}

fn main() {
    let (mut writer, mut reader) = ring::<String, 4>();
    thread::spawn(move || {
        for number in 1001..=1020 {
            let mut order = format!("order {number}");
            while let Err(back) = writer.push(order) {
                order = back;
                hint::spin_loop();
            }
        }
    });
    let mut got = Vec::new();
    while got.len() < 20 {
        match reader.pop() {
            Some(order) => got.push(order),
            None => hint::spin_loop(),
        }
    }
    println!("{} … {}, in order: {}", got[0], got[19], got.is_sorted());
}
```

```text
order 1001 … order 1020, in order: true
```

## When to use it and when not

| Case | Means |
|---|---|
| an ordinary program | `Mutex`, channels |
| a handler that must not wait | a queue for two |
| read constantly, changed seldom | `arc-swap` |
| a queue of many threads | `crossbeam` |
| a structure of your own | only with loom, Miri and measuring |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a queue for two threads, a stack, why and when |
| [2. Advanced](advanced.en.md) | freeing memory: epochs, replacing as a whole |
| [3. Expert](expert.en.md) | the ABA problem, progress guarantees, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 09-lock-free level 5` |
| 6. Tests | not created yet — `/learn rust-systems 09-lock-free level 6` |

## Related materials

- [Atomics](../06-atomics/overview.en.md)
- [Performance](../10-simd-and-performance/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Synchronisation in an OS](../../../operating-systems/modules/04-synchronization/overview.en.md)
