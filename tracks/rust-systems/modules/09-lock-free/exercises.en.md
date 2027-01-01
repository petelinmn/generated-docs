---
title: "Exercises: 09 · Lock-free structures"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Lock-free structures

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A mailbox

**Task:** a box for one letter: a new one replaces the unread, two readers never get the same one. Without locks. Why are epochs not needed here?

<details>
<summary>Hint</summary>


One operation `swap` is enough for both sending and reading.


</details>

<details>
<summary>Solution</summary>


```rust
use std::{
    ptr,
    sync::atomic::{AtomicPtr, Ordering::{AcqRel, Acquire}},
    thread,
};

/// A place for one letter; a new one replaces the one that was not read.
struct Mailbox<T>(AtomicPtr<T>);

// SAFETY: the value moves from thread to thread as a whole.
unsafe impl<T: Send> Sync for Mailbox<T> {}

impl<T> Mailbox<T> {
    fn put(&self, value: T) -> Option<T> {
        Self::open(self.0.swap(Box::into_raw(Box::new(value)), AcqRel))
    }
    fn take(&self) -> Option<T> {
        Self::open(self.0.swap(ptr::null_mut(), Acquire))
    }
    fn open(letter: *mut T) -> Option<T> {
        // SAFETY: swap gave this pointer only to us, and it came from a Box.
        (!letter.is_null()).then(|| *unsafe { Box::from_raw(letter) })
    }
}

impl<T> Drop for Mailbox<T> {
    fn drop(&mut self) {
        self.take();
    }
}

fn main() {
    let price = Mailbox(AtomicPtr::new(ptr::null_mut()));
    println!("{:?} {:?}", price.put(450), price.put(500));
    println!("{:?} {:?}", price.take(), price.take());
    let taken = thread::scope(|s| {
        price.put(600);
        let both = [s.spawn(|| price.take()), s.spawn(|| price.take())];
        both.into_iter().filter_map(|t| t.join().unwrap()).count()
    });
    println!("two readers, one letter: {taken}");
}
```

```text
None Some(450)
Some(500) None
two readers, one letter: 1
```

`swap` gives the pointer to exactly one thread, and nobody reads the contents "from afar". So the owner may free at once. In the stack the trouble was in reading `next` of someone else's node.


</details>

## 2. Speed the queue up

**Task:** in SPSC every `push` reads `read`, someone else's cache line. How to read it less often?

<details>
<summary>Hint</summary>


The other's counter only grows.


</details>

<details>
<summary>Solution</summary>

The writer keeps a **remembered** value of `read`. While there is room by it, the other's atomic is not touched: the real counter could only have grown, so there is no less room. If it is "full" by the remembered one, read the real one and remember it.

Besides, `written` and `read` are put into different lines with `CachePadded`. This is how `rtrb` is built.

</details>

## 3. Choose the means

**Task:** a) an audio handler takes commands from an interface; b) eight threads count words; c) ten threads read a table of routes, it changes once a minute; d) a cache of a hundred thousand keys with frequent writes.

<details>
<summary>Hint</summary>


Begin with the question "can we avoid sharing".


</details>

<details>
<summary>Solution</summary>

- a) SPSC: the handler has no right to wait for a lock;
- b) tables of the threads' own, a merge at the end;
- c) `arc-swap`;
- d) `dashmap` or several `Mutex<HashMap>` by the hash of a key.

</details>
