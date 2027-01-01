---
title: "06 · Atomics: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# 06 · Atomics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## compare_exchange: an indivisible operation of your own

Take a pack only if there is one. There is no ready operation, but there is "write if nothing has changed":

```rust
use std::{
    sync::atomic::{AtomicU32, Ordering::Relaxed},
    thread,
};

/// Takes `count` packs if there are enough.
fn reserve(left: &AtomicU32, count: u32) -> bool {
    let mut seen = left.load(Relaxed);
    loop {
        let Some(new) = seen.checked_sub(count) else { return false };
        // "write `new` if there is still `seen`"
        match left.compare_exchange_weak(seen, new, Relaxed, Relaxed) {
            Ok(_) => return true,
            Err(actual) => seen = actual, // someone was faster: count again
        }
    }
}

fn main() {
    let left = AtomicU32::new(10);
    let sold: usize = thread::scope(|s| {
        let buyers: Vec<_> = (0..8).map(|_| s.spawn(|| (0..3).filter(|_| reserve(&left, 1)).count())).collect();
        buyers.into_iter().map(|b| b.join().unwrap()).sum()
    });
    println!("sold {sold}, left {}", left.into_inner());
}
```

```text
sold 10, left 0
```

A circle: read, compute the new one, try to write. If it failed, someone was faster, and their value has already come back in `Err`. The word `weak` allows a false refusal: on ARM it is cheaper, and the circle repeats anyway.

## A lock of your own

```rust
use std::{
    cell::UnsafeCell,
    hint,
    ops::{Deref, DerefMut},
    sync::atomic::{AtomicBool, Ordering::{Acquire, Relaxed, Release}},
    thread,
};

struct SpinLock<T> {
    locked: AtomicBool,
    value: UnsafeCell<T>,
}

// SAFETY: the lock gives the value to one thread at a time; the value itself moves between threads.
unsafe impl<T: Send> Sync for SpinLock<T> {}

struct Guard<'a, T>(&'a SpinLock<T>);

impl<T> SpinLock<T> {
    const fn new(value: T) -> Self {
        Self { locked: AtomicBool::new(false), value: UnsafeCell::new(value) }
    }
    fn lock(&self) -> Guard<'_, T> {
        while self.locked.swap(true, Acquire) { // see everything done under the lock before us
            while self.locked.load(Relaxed) { // wait by reading: do not disturb the others
                hint::spin_loop();
            }
        }
        Guard(self)
    }
}

impl<T> Deref for Guard<'_, T> {
    type Target = T;
    fn deref(&self) -> &T {
        unsafe { &*self.0.value.get() } // SAFETY: the guard exists, so the lock is ours
    }
}
impl<T> DerefMut for Guard<'_, T> {
    fn deref_mut(&mut self) -> &mut T {
        unsafe { &mut *self.0.value.get() } // SAFETY: the same
    }
}
impl<T> Drop for Guard<'_, T> {
    fn drop(&mut self) {
        self.0.locked.store(false, Release); // show what we did to the next one
    }
}

fn main() {
    let orders = SpinLock::new(Vec::new());
    thread::scope(|s| {
        for shop in 0..3 {
            let orders = &orders;
            s.spawn(move || for n in 0..10 { orders.lock().push(shop * 100 + n) });
        }
    });
    println!("{} orders", orders.lock().len());
}
```

```text
30 orders
```

- Taking is `swap(true, Acquire)`: if `false` came back, the lock was free and now it is ours.
- Releasing is `store(false, Release)`: the next one sees everything that was done.
- Waiting is done by **reading**: a `swap` in a loop would chase the cache line between cores.
- The guard gives a `&mut` and opens the lock in `Drop`, even on a panic.

In an ordinary program such a lock is worse than `std::sync::Mutex`: if the system put the owner to sleep, the others burn the processor in vain. It is needed where sleeping is impossible: a kernel, a controller.

## A channel for one value

```rust
use std::{
    cell::UnsafeCell,
    mem::MaybeUninit,
    sync::{Arc, atomic::{AtomicBool, Ordering::{Acquire, Relaxed, Release}}},
    thread::{self, Thread},
};

struct Shared<T> {
    value: UnsafeCell<MaybeUninit<T>>,
    ready: AtomicBool,
}

// SAFETY: one sender writes before `ready`, one receiver reads after it.
unsafe impl<T: Send> Sync for Shared<T> {}

struct Sender<T> { shared: Arc<Shared<T>>, receiver: Thread }
struct Receiver<T> { shared: Arc<Shared<T>> }

/// A channel for one value. The receiver must stay in the thread that made the channel.
fn oneshot<T>() -> (Sender<T>, Receiver<T>) {
    let shared = Arc::new(Shared { value: UnsafeCell::new(MaybeUninit::uninit()), ready: AtomicBool::new(false) });
    (Sender { shared: shared.clone(), receiver: thread::current() }, Receiver { shared })
}

impl<T> Sender<T> {
    fn send(self, value: T) { // takes self: a second send will not compile
        unsafe { (*self.shared.value.get()).write(value) }; // SAFETY: the only sender, before `ready`
        self.shared.ready.store(true, Release);
        self.receiver.unpark();
    }
}

impl<T> Receiver<T> {
    fn receive(self) -> T {
        while !self.shared.ready.swap(false, Acquire) { // false again: Drop will not touch the value
            thread::park(); // may wake up for no reason, hence the loop
        }
        unsafe { (*self.shared.value.get()).assume_init_read() } // SAFETY: written before `ready`
    }
}

impl<T> Drop for Shared<T> {
    fn drop(&mut self) {
        if self.ready.load(Relaxed) { // sent but not received
            unsafe { self.value.get_mut().assume_init_drop() } // SAFETY: ready means written
        }
    }
}

fn main() {
    let (sender, receiver) = oneshot();
    thread::spawn(move || sender.send(String::from("paid")));
    println!("{}", receiver.receive());

    let (sender, _receiver) = oneshot();
    sender.send(String::from("nobody will read this"));
}
```

```text
paid
```

Mistakes that are excluded here by types and ordering:

| Mistake | What excludes it |
|---|---|
| sending twice | `send(self)` |
| reading before the write | `Acquire` on `ready` |
| reading twice | `receive(self)` |
| not freeing the unreceived | `Drop` looks at `ready` |
| missing a wake-up | an `unpark` before `park` is remembered |

If the sender disappears without sending, the receiver waits forever. A real channel reports this too.

## How to wait

| Means | When |
|---|---|
| `spin_loop` | nanoseconds |
| `thread::park` / `unpark` | the thread is known |
| `Condvar` with a `Mutex` | a condition on data |
| the crate `atomic-wait` (futex) | a primitive of your own |

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `if x.load() == 0 { x.store(1) }` | someone gets in between | `compare_exchange` |
| `park` without a loop | a false wake-up | check the condition again |
| `unsafe impl Sync` without a condition | `T: Send` is not checked | a condition on `T` |
| `fetch_sub` below zero | wraps into a huge number | `compare_exchange` with a check |
| atomics next to each other | false sharing | `CachePadded` |

## Related materials

- [Aliasing and Miri](../05-aliasing-and-miri/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Atomics in Go](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.en.md)

## Sources

- [Atomic::compare_exchange_weak](https://doc.rust-lang.org/std/sync/atomic/struct.Atomic.html#method.compare_exchange_weak)
- [Rust Atomics and Locks: Building our own spin lock](https://marabos.nl/atomics/building-spinlock.html)
- [std::thread::park](https://doc.rust-lang.org/std/thread/fn.park.html)
