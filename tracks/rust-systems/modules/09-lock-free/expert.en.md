---
title: "09 · Lock-free structures: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free structures: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## ABA

If nodes are not freed but used again, there is no access to dead memory. But `compare_exchange` can be deceived. The example runs in one thread so that the order is visible:

```rust
use std::sync::atomic::{AtomicU32, AtomicU64, Ordering::SeqCst};

const END: u32 = u32::MAX;

fn main() {
    // A list of free cells: 0 → 1 → 2. `next[i]` is the cell after the i-th.
    let next = [AtomicU32::new(1), AtomicU32::new(2), AtomicU32::new(END)];
    let head = AtomicU32::new(0);

    // Thread A begins to take a cell and falls asleep before compare_exchange.
    let seen = head.load(SeqCst); // 0
    let after = next[seen as usize].load(SeqCst); // 1

    // Thread B takes cells 0 and 1, then returns 0.
    head.store(2, SeqCst);
    next[0].store(2, SeqCst);
    head.store(0, SeqCst); // now it is 0 → 2, and cell 1 is busy

    // Thread A wakes up: the head is 0 again, as if nothing had happened.
    let ok = head.compare_exchange(seen, after, SeqCst, SeqCst).is_ok();
    println!("exchanged: {ok}, the head is now the busy cell {}", head.load(SeqCst));

    // The cure: a counter of changes next to the number.
    let pack = |index: u32, version: u32| u64::from(version) << 32 | u64::from(index);
    let head = AtomicU64::new(pack(0, 0));
    let seen = head.load(SeqCst);
    head.store(pack(2, 1), SeqCst);
    head.store(pack(0, 2), SeqCst);
    println!("with a version: {}", head.compare_exchange(seen, pack(1, 1), SeqCst, SeqCst).is_ok());
}
```

```text
exchanged: true, the head is now the busy cell 1
with a version: false
```

Thread A checked "is the head still 0?", yes, 0. But between the checks the list changed and came back to the former look: A → B → A. A comparison sees a number and not history.

The cure is a **version** next to the number: it only grows. The number and the version are changed in one operation, so cells are numbered with `u32`, and the pair fits into a `u64`. For pointers a 128-bit operation is needed.

ABA does not threaten epochs: an address is not used again while someone is inside.

## Guarantees of progress

| Name | What is promised |
|---|---|
| with a lock (blocking) | the owner fell asleep, everyone stands |
| obstruction-free | a thread finishes if nobody hinders |
| **lock-free** | someone certainly moves on |
| **wait-free** | everyone finishes in a limited number of steps |

The SPSC queue is wait-free: there are no loops in it. The stack is lock-free: a failure of one means a success of another, but the unlucky one may repeat for long. `fetch_add` on x86 is wait-free.

Lock-free **does not mean "faster"**. It means "you cannot stop everyone by stopping one". This matters to audio handlers, interrupts, memory shared between processes.

## Linearizability

An operation is **linearizable** if it looks as if it happened instantly at some moment between its beginning and end. For the stack it is a successful `compare_exchange`, for SPSC the `store` of a counter. Finding this moment is the first step of a proof. If there is none, the structure is most likely wrong.

## Checking

loom catches a mistake in an ordering on a small model:

```rust
use loom::{
    cell::UnsafeCell,
    sync::{Arc, atomic::{AtomicBool, Ordering::{Acquire, Relaxed}}},
    thread,
};

struct Mailbox { value: UnsafeCell<u32>, full: AtomicBool }
unsafe impl Sync for Mailbox {}

fn main() {
    loom::model(|| {
        let mailbox = Arc::new(Mailbox { value: UnsafeCell::new(0), full: AtomicBool::new(false) });
        let writer = mailbox.clone();
        thread::spawn(move || {
            writer.value.with_mut(|v| unsafe { *v = 1001 });
            writer.full.store(true, Relaxed); // must be Release
        });
        if mailbox.full.load(Acquire) {
            mailbox.value.with(|v| assert_eq!(unsafe { *v }, 1001));
        }
    });
}
```

```text
thread 'main' (584) panicked at ~/.cargo/registry/loom-0.7.3/src/rt/location.rs:115:9:
Causality violation: Concurrent read and write accesses.

note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

| Means | What it catches |
|---|---|
| loom | all orders with 2–3 threads and a few steps |
| Miri with `many-seeds` | UB, races, freed memory |
| ThreadSanitizer | races under a real load |
| a load test | losses and repetitions; no errors prove nothing |

## Gotchas

- **A panic inside `push`** must not leave a cell half taken: first write, then announce.
- **Indexes overflow**: the size is a power of two, otherwise `%` goes wrong when passing `usize::MAX`.
- **The destructor of a value** may enter the structure again: call it outside the loop.
- **An `Arc` is not a means** to save a node: between reading the pointer and increasing the counter it will already be freed.
- **One thread with a `Guard` fell asleep**, and memory grows without limit.

## Interview questions

<details>
<summary>What does lock-free mean?</summary>


At any moment at least one thread moves on.


</details>

<details>
<summary>Why does SPSC do without `compare_exchange`?</summary>


Each counter has one writer.


</details>

<details>
<summary>Why can a node taken off not be freed at once?</summary>


Another thread might have read the pointer earlier.


</details>

<details>
<summary>How do epochs work?</summary>


Readers make marks; garbage is freed when everyone who could see it has left.


</details>

<details>
<summary>What is ABA?</summary>


A value came back to the former one, and the comparison did not notice the change.


</details>

<details>
<summary>How to protect from it?</summary>


A version next to it, epochs, hazard pointers.


</details>

<details>
<summary>What is false sharing?</summary>


Different data in one cache line: cores hinder each other.


</details>

<details>
<summary>How is wait-free stricter?</summary>


The number of steps of every thread is limited.


</details>

<details>
<summary>What is faster: a shared atomic or counters of one's own?</summary>


One's own: the cache line does not move.


</details>

<details>
<summary>What to take for a price list that seldom changes?</summary>


`arc-swap` or `RwLock<Arc<T>>`.


</details>

## Code review checklist

- There is a measurement showing that `Mutex` hinders.
- A ready crate was considered and rejected with a reason.
- For every operation the moment when it "happened" is named.
- It is written who frees memory and when.
- There are loom and Miri tests.
- Counters of different threads are in different cache lines.

## Related materials

- [Atomics](../06-atomics/overview.en.md)
- [Performance](../10-simd-and-performance/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Synchronisation in an OS](../../../operating-systems/modules/04-synchronization/overview.en.md)

## Sources

- [Jon Gjengset: Crust of Rust, atomics and memory ordering](https://www.youtube.com/watch?v=rMGWeSjctlY)
- [loom](https://docs.rs/loom/latest/loom/)
- [crossbeam-epoch: Guard](https://docs.rs/crossbeam-epoch/latest/crossbeam_epoch/struct.Guard.html)
