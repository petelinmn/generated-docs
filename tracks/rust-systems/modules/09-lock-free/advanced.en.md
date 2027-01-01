---
title: "09 · Lock-free structures: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# 09 · Lock-free structures: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Epochs

A reader makes a mark: "I have entered" (`pin`). A node taken off is not freed but put aside. When everyone who was inside at the moment of taking off has left, there is nobody to see the node, and it may be freed.

```mermaid
flowchart LR
  A["take a node off"] --> B["put aside<br>defer_destroy"]
  B --> C{"has everyone who was<br>inside left?"}
  C -->|no| C
  C -->|yes| D["free"]
```

```rust
use crossbeam_epoch::{self as epoch, Atomic, Guard, Owned};
use std::{mem::ManuallyDrop, sync::atomic::Ordering::{Acquire, Relaxed, Release}, thread};

struct Stack<T> { head: Atomic<Node<T>> }
struct Node<T> { value: ManuallyDrop<T>, next: Atomic<Node<T>> }

impl<T: Send + 'static> Stack<T> {
    fn push(&self, value: T) {
        let guard = epoch::pin();
        let mut node = Owned::new(Node { value: ManuallyDrop::new(value), next: Atomic::null() });
        loop {
            let head = self.head.load(Relaxed, &guard);
            node.next.store(head, Relaxed);
            match self.head.compare_exchange_weak(head, node, Release, Relaxed, &guard) {
                Ok(_) => return,
                Err(failed) => node = failed.new, // the node comes back
            }
        }
    }

    fn pop(&self, guard: &Guard) -> Option<T> { // while the guard lives, nothing we see is freed
        loop {
            let head = self.head.load(Acquire, guard);
            let node = unsafe { head.as_ref() }?; // SAFETY: protected by the guard
            let next = node.next.load(Relaxed, guard);
            if self.head.compare_exchange_weak(head, next, Acquire, Relaxed, guard).is_ok() {
                // SAFETY: we took the node out: nobody else will read the value, and new
                // threads cannot find the node. It is freed when the old ones leave.
                unsafe {
                    guard.defer_destroy(head);
                    return Some(ManuallyDrop::into_inner(std::ptr::read(&node.value)));
                }
            }
        }
    }
}

impl<T> Drop for Stack<T> {
    fn drop(&mut self) {
        // SAFETY: &mut self: there are no other threads.
        unsafe {
            let guard = epoch::unprotected();
            let mut node = self.head.load(Relaxed, guard);
            while let Some(current) = node.as_ref() {
                let next = current.next.load(Relaxed, guard);
                let mut owned = node.into_owned();
                ManuallyDrop::drop(&mut owned.value);
                node = next;
            }
        }
    }
}

fn main() {
    let stack = Stack { head: Atomic::null() };
    let sum: u64 = thread::scope(|s| {
        for part in 0..4_u64 {
            let stack = &stack;
            s.spawn(move || for n in 0..10_000 { stack.push(Box::new(part * 10_000 + n)) });
        }
        let readers: Vec<_> = (0..4).map(|_| s.spawn(|| {
            let (mut sum, mut left) = (0, 10_000);
            while left > 0 {
                if let Some(value) = stack.pop(&epoch::pin()) { sum += *value; left -= 1; }
            }
            sum
        })).collect();
        readers.into_iter().map(|r| r.join().unwrap()).sum()
    });
    println!("nothing lost, nothing twice: {}", sum == (0..40_000).sum());
}
```

```text
nothing lost, nothing twice: true
```

- `Guard` is the mark "I am inside". All `Shared` pointers live no longer than it, and the compiler checks this.
- The value is taken out at once and the node is freed later, hence `ManuallyDrop`: otherwise the value would be dropped twice.
- Whoever holds a `Guard` for long piles up the garbage of others. Inside one does not wait or read from disk.

## Replacing as a whole

Most often something else is needed: settings or a price list are read thousands of times a second and changed once an hour.

```rust
use crossbeam_epoch::{self as epoch, Atomic, Owned};
use std::{collections::HashMap, sync::atomic::Ordering::{Acquire, AcqRel}, thread};

type Prices = HashMap<&'static str, u32>;

/// Many read, one sometimes replaces everything.
struct Shared(Atomic<Prices>);

impl Shared {
    fn read<R>(&self, look: impl FnOnce(&Prices) -> R) -> R {
        let guard = epoch::pin();
        let prices = self.0.load(Acquire, &guard);
        look(unsafe { prices.deref() }) // SAFETY: never null; lives while the guard lives
    }
    fn replace(&self, new: Prices) {
        let guard = epoch::pin();
        let old = self.0.swap(Owned::new(new), AcqRel, &guard);
        unsafe { guard.defer_destroy(old) }; // SAFETY: nobody can find it any more
    }
}

fn main() {
    let prices = Shared(Atomic::new(HashMap::from([("sencha", 450), ("oolong", 900)])));
    thread::scope(|s| {
        for _ in 0..3 {
            s.spawn(|| for _ in 0..10_000 {
                let (a, b) = prices.read(|p| (p["sencha"], p["oolong"]));
                assert_eq!(a * 2, b, "a half of the old, a half of the new");
            });
        }
        s.spawn(|| for n in 0..1000 { prices.replace(HashMap::from([("sencha", n), ("oolong", n * 2)])) });
    });
    println!("{:?}", prices.read(|p| p["oolong"]));
    drop(unsafe { prices.0.into_owned() }); // SAFETY: the threads are finished
}
```

```text
1998
```

A reader sees either everything old or everything new: the check `a * 2 == b` never failed. Nobody waits for anybody.

The ready crate is **`arc-swap`**: the same without `unsafe` and with an `Arc` reference that may be held for long. If reading is not the hottest place, `RwLock<Arc<T>>` is enough: take the lock, clone the `Arc`, release.

## Comparison of ways to free

| Way | For | Against |
|---|---|---|
| epochs | fast reads | one stuck thread delays everything |
| hazard pointers | garbage is limited | every read is dearer |
| a reference counter | simple | the counter is a bottleneck |
| do not free, take from a pool | no trouble with memory | ABA appears, see the [expert theory](expert.en.md) |

## Ready ones

| Needed | Crate |
|---|---|
| channels for many threads | `std::sync::mpsc`, `crossbeam-channel` |
| a queue with a limit | `crossbeam::queue::ArrayQueue` |
| sharing tasks between threads | `crossbeam-deque` |
| SPSC | `rtrb` |
| a shared table | `dashmap`, `papaya` |
| replacing as a whole | `arc-swap` |

`dashmap` is not lock-free: it is many `RwLock`, one per part. Often this is enough.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a `Guard` is alive during input and output | memory grows | a short scope |
| a `compare_exchange` loop without backing off | in a crowd all hinder all | `crossbeam_utils::Backoff` |
| `len()` of a shared queue for a decision | out of date at once | try and look at the answer |
| waiting for an empty queue in a loop | a core is busy in vain | a channel or `park` |

## Related materials

- [Atomics](../06-atomics/overview.en.md)
- [Performance](../10-simd-and-performance/overview.en.md)
- [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Synchronisation in an OS](../../../operating-systems/modules/04-synchronization/overview.en.md)

## Sources

- [crossbeam-epoch](https://docs.rs/crossbeam-epoch/latest/crossbeam_epoch/)
- [arc-swap](https://docs.rs/arc-swap/latest/arc_swap/)
- [Aaron Turon: Lock-freedom without garbage collection](https://aturon.github.io/blog/2015/08/27/epoch/)
