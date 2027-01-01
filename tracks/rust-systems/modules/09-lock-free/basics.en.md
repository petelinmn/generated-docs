---
title: "09 · Lock-free structures: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free structures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [atomics](../06-atomics/overview.en.md), [safe abstractions](../03-safe-abstractions/overview.en.md) · **Time:** ~50 min

## What this module is about

The store accepts orders in one thread and writes to disk in another. A lock works, but once a thread fell asleep right under it, and everyone stopped. By the end of the module the reader can:

- arrange a queue without a lock for two threads;
- see why a naive stack crashes;
- decide whether all this is needed.

## Model: a window between the kitchen and the hall

A cook puts plates on a round shelf, a waiter takes them. Each has a counter: how many were put, how many were taken. The cook does not touch occupied places, the waiter does not touch empty ones. No lock is needed: a place belongs to exactly one of the two.

```mermaid
flowchart LR
  W["writer<br>written = 7"] --> C["cells 0 1 2 3"]
  C --> R["reader<br>read = 5"]
```

`written − read` are occupied. Equal means empty, a difference equal to the size means full.

## A queue for two

The code is in the [overview](overview.en.md). It is called **SPSC** (single producer, single consumer).

| Line | Why |
|---|---|
| `written.load(Relaxed)` of the writer | its own number, only it changes it |
| `read.load(Acquire)` | saw that a cell was returned, so the reader has finished with it |
| `written.store(…, Release)` | the cell is filled, it may be taken |
| `push(&mut self)` | nobody can become a second writer: `Writer` is not cloned |
| `push` returns `Err(value)` | the queue is full, the caller decides |

The rule "exactly one" rests on types and not on a promise in documentation.

## A stack of many threads

It seems just as simple: the head is an atomic pointer, change it with `compare_exchange`.

```rust
use std::{
    ptr,
    sync::atomic::{AtomicPtr, Ordering::{Acquire, Release}},
    thread,
};

struct Node { value: u32, next: *mut Node }

static HEAD: AtomicPtr<Node> = AtomicPtr::new(ptr::null_mut());

fn push(value: u32) {
    let node = Box::into_raw(Box::new(Node { value, next: ptr::null_mut() }));
    let mut head = HEAD.load(Acquire);
    loop {
        unsafe { (*node).next = head };
        match HEAD.compare_exchange_weak(head, node, Release, Acquire) {
            Ok(_) => return,
            Err(actual) => head = actual,
        }
    }
}

fn pop() -> Option<u32> {
    let mut head = HEAD.load(Acquire);
    while !head.is_null() {
        let next = unsafe { (*head).next }; // the node may have been freed already
        match HEAD.compare_exchange_weak(head, next, Acquire, Acquire) {
            Ok(_) => return Some(unsafe { Box::from_raw(head) }.value), // freed at once: WRONG
            Err(actual) => head = actual,
        }
    }
    None
}

fn main() {
    (0..10).for_each(push);
    thread::scope(|s| {
        for _ in 0..3 {
            s.spawn(|| while pop().is_some() {});
        }
    });
}
```

```text
error: Undefined Behavior: Data race detected between (1) non-atomic read on thread `unnamed-2` and (2) retag write of type `Node` on thread `unnamed-1` at alloc1
    --> /rustc/…/library/alloc/src/boxed.rs:1711:9
     |
1711 |         Box(unsafe { BoxRaw::new_unchecked(raw) }, alloc)
     |         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ (2) just happened here
help: and (1) occurred earlier here
    --> src/main.rs:26:29
     |
  26 |         let next = unsafe { (*head).next }; // the node may have been freed already
     |                             ^^^^^^^^^^^^
     = help: retags occur on all (re)borrows and as well as when references are copied or moved
     = help: retags permit optimizations that insert speculative reads or writes
     = help: therefore from the perspective of data races, a retag has the same implications as a read or write
```

What happened:

1. Thread A read `head` and was about to read `(*head).next`.
2. Thread B took this node off and **freed** it.
3. Thread A reads the freed.

An ordinary run may work for years. Miri with 32 orders of threads found the error at once. How to free correctly is in the [advanced theory](advanced.en.md).

## Is it needed

```rust
use crossbeam_utils::CachePadded;
use std::{sync::{Mutex, atomic::{AtomicU64, Ordering::Relaxed}}, thread, time::{Duration, Instant}};

const THREADS: usize = 8;
const TIMES: u64 = 2_000_000;

fn run(work: impl Fn(usize) + Sync) -> Duration {
    (0..3).map(|_| {
        let start = Instant::now();
        thread::scope(|s| for t in 0..THREADS { let work = &work; s.spawn(move || for _ in 0..TIMES { work(t) }); });
        start.elapsed()
    }).min().unwrap()
}

fn main() {
    let locked = Mutex::new(0_u64);
    let shared = AtomicU64::new(0);
    let own: [CachePadded<AtomicU64>; THREADS] = Default::default();

    let mutex = run(|_| *locked.lock().unwrap() += 1);
    let atomic = run(|_| { shared.fetch_add(1, Relaxed); });
    let split = run(|t| { own[t].fetch_add(1, Relaxed); });
    println!("one atomic is faster than a mutex: {}", atomic < mutex);
    println!("a counter of its own for each thread is at least 10 times faster than one atomic: {}", split * 10 < atomic);
    println!("the sum is right: {}", own.iter().map(|c| c.load(Relaxed)).sum::<u64>() == 3 * THREADS as u64 * TIMES);
}
```

```text
one atomic is faster than a mutex: true
a counter of its own for each thread is at least 10 times faster than one atomic: true
the sum is right: true
```

- One atomic is faster than a lock.
- But a separate counter for each thread is faster by an order of magnitude. Threads stop chasing one cache line between cores.

`CachePadded` puts counters into different cache lines: without it neighbours would hinder each other (**false sharing**).

Hence the order of decisions: do not share → share less often → a `Mutex` for a short time → a ready lock-free structure → your own.

## When to use

| | `Mutex` | SPSC | A general lock-free one |
|---|---|---|---|
| simplicity | high | medium | low |
| sleep of the owner | stops everyone | does not hinder | does not hinder |
| many writers | yes | no | yes |
| memory | at once | allocated in advance | freeing is hard |

**Does not fit:** "Mutex is slow". A free `Mutex` is two atomic actions, tens of nanoseconds. Waiting under it is slow, and that is cured by short work inside.

## Try it yourself

<details>
<summary>Change `Release` of `written` to `Relaxed` and run Miri.</summary>


A data race: the reader sees the counter but not the contents of the cell.


</details>

<details>
<summary>What if `N` of the queue is 1?</summary>


It works: the threads pass things one by one, in turn.


</details>

## Beginner mistakes

- ❌ Freeing a node right after taking it off → ✅ epochs or a ready crate.
- ❌ Cloning the writer of an SPSC → ✅ one owner.
- ❌ Lock-free "for speed" without measuring → ✅ it often loses.
- ❌ Counters of threads in neighbouring cells → ✅ `CachePadded`.

## Summary

- SPSC: two counters, each with one owner.
- In general structures one cannot free at once.
- Data of each thread's own are better than any shared structure.

**Next:** why a cache line matters so much and how to measure is in [module 10](../10-simd-and-performance/overview.en.md).

## Related materials

- [Atomics](../06-atomics/overview.en.md)
- [Performance](../10-simd-and-performance/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Synchronisation in an OS](../../../operating-systems/modules/04-synchronization/overview.en.md)

## Sources

- [crossbeam](https://docs.rs/crossbeam/latest/crossbeam/)
- [Rust Atomics and Locks](https://marabos.nl/atomics/)
- [CachePadded](https://docs.rs/crossbeam-utils/latest/crossbeam_utils/struct.CachePadded.html)
