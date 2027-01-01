---
title: "Exercises: 06 · Atomics"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# Exercises: 06 · Atomics

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Your own Arc

**Task:** write `Shared<T>` with a counter of owners. Explain the ordering of every operation.

<details>
<summary>Hint</summary>


An increase, a decrease, the last owner.


</details>

<details>
<summary>Solution</summary>


```rust
use std::{
    ops::Deref,
    ptr::NonNull,
    sync::atomic::{AtomicUsize, Ordering::{Acquire, Relaxed, Release}, fence},
    thread,
};

struct Inner<T> { owners: AtomicUsize, value: T }
struct Shared<T>(NonNull<Inner<T>>);

// SAFETY: like Arc: the value is seen from several threads and dropped in any of them.
unsafe impl<T: Send + Sync> Send for Shared<T> {}
unsafe impl<T: Send + Sync> Sync for Shared<T> {}

impl<T> Shared<T> {
    fn new(value: T) -> Self {
        Self(Box::into_non_null(Box::new(Inner { owners: AtomicUsize::new(1), value })))
    }
}
impl<T> Deref for Shared<T> {
    type Target = T;
    fn deref(&self) -> &T {
        unsafe { &self.0.as_ref().value } // SAFETY: alive while there is an owner
    }
}
impl<T> Clone for Shared<T> {
    fn clone(&self) -> Self {
        // Relaxed: we already own one, so the value cannot disappear.
        let before = unsafe { self.0.as_ref() }.owners.fetch_add(1, Relaxed);
        assert!(before < usize::MAX / 2, "too many owners");
        Self(self.0)
    }
}
impl<T> Drop for Shared<T> {
    fn drop(&mut self) {
        // Release: our work with the value is finished before the counter goes down.
        if unsafe { self.0.as_ref() }.owners.fetch_sub(1, Release) == 1 {
            fence(Acquire); // the last one sees the finished work of everyone
            drop(unsafe { Box::from_non_null(self.0) }); // SAFETY: there are no more owners
        }
    }
}

fn main() {
    let prices = Shared::new(vec![450, 900]);
    let other = prices.clone();
    let sum = thread::spawn(move || other.iter().sum::<u32>());
    println!("{} {}", prices.len(), sum.join().unwrap());
}
```

```text
2 1350
```

The check for a huge number of owners is needed: `mem::forget(clone)` in a loop would overflow the counter and lead to an early free. In `std` the process stops in this case.


</details>

## 2. Stopping workers

**Task:** ten threads handle orders. By a flag they have to finish the current one and leave. Which ordering does the flag have, and is it needed at all?

<details>
<summary>Hint</summary>


Does a thread read any data after it has seen the flag?


</details>

<details>
<summary>Solution</summary>

The flag opens nothing: `Relaxed` is enough, `join` orders the rest. But if the main thread wrote the reason of the stop before the flag and the workers read it, `Release` and `Acquire` are needed.

A thread that waits in a channel does not see the flag: close the channel, receiving returns an error, and the flag is not needed.

</details>

## 3. Find the mistake

**Task:** what is wrong?

```rust
static READY: AtomicBool = AtomicBool::new(false);
static PRICE: AtomicU64 = AtomicU64::new(0);

fn publish(p: u64) { READY.store(true, Release); PRICE.store(p, Relaxed); }
fn read() -> Option<u64> { READY.load(Acquire).then(|| PRICE.load(Relaxed)) }
```

<details>
<summary>Hint</summary>


In which order are they written?


</details>

<details>
<summary>Solution</summary>

The flag is raised **before** the price: a reader sees `true` and a zero. There is no UB, all is atomic, but the logic is wrong. First the price, then the flag.

Simpler: an `AtomicU64` with zero meaning "not yet", one atomic and no pairs.

</details>
