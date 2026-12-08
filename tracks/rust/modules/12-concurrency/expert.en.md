---
title: "12 · Concurrency: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 12 · Concurrency: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Memory orderings, primitives and pitfalls.

## Memory orderings

| Ordering | Guarantee |
|---|---|
| `Relaxed` | only the operation itself is atomic |
| `Release` (store) | writes before it are visible to whoever reads the value with `Acquire` |
| `Acquire` (load) | reads after it see what was published |
| `AcqRel` | both, for read-modify-write operations |
| `SeqCst` | additionally one total order of all `SeqCst` operations |

A `Release`/`Acquire` pair to publish data:

```rust
use std::sync::atomic::{AtomicBool, AtomicU32, Ordering};
use std::thread;

fn main() {
    let data = AtomicU32::new(0);
    let ready = AtomicBool::new(false);
    thread::scope(|s| {
        s.spawn(|| {
            data.store(42, Ordering::Relaxed);
            ready.store(true, Ordering::Release); // publishes everything above
        });
        s.spawn(|| {
            while !ready.load(Ordering::Acquire) {
                std::hint::spin_loop();
            }
            println!("{}", data.load(Ordering::Relaxed));
        });
    });
}
```

```text
42
```

> ⚠️ Check: A successful run does not prove the orderings are right: a weak ordering may show up on another architecture. The table comes from the documentation.

## Condvar, Barrier, OnceLock

```rust
use std::sync::{Condvar, Mutex};
use std::thread;

fn main() {
    let state = Mutex::new(None);
    let changed = Condvar::new();
    thread::scope(|s| {
        s.spawn(|| {
            let guard = state.lock().unwrap();
            // Releases the lock while waiting and rechecks after every wake-up.
            let guard = changed.wait_while(guard, |v| v.is_none()).unwrap();
            println!("got {:?}", *guard);
        });
        *state.lock().unwrap() = Some(7);
        changed.notify_one();
    });
}
```

```text
got Some(7)
```

```rust
use std::sync::atomic::{AtomicUsize, Ordering};
use std::sync::{Barrier, OnceLock};
use std::thread;

fn main() {
    let barrier = Barrier::new(3);
    let arrived = AtomicUsize::new(0);
    let leader_saw = OnceLock::new();
    thread::scope(|s| {
        for _ in 0..3 {
            s.spawn(|| {
                arrived.fetch_add(1, Ordering::SeqCst);
                if barrier.wait().is_leader() {
                    leader_saw.set(arrived.load(Ordering::SeqCst)).unwrap();
                }
            });
        }
    });
    println!("{:?}", leader_saw.get());
}
```

```text
Some(3)
```

## Which types are Send and Sync

| Type | `Send` | `Sync` |
|---|---|---|
| numbers, `String`, `Vec<T>` | yes, if `T` is | yes, if `T` is |
| `Rc<T>` | no | no |
| `Arc<T>` | if `T: Send + Sync` | if `T: Send + Sync` |
| `Cell<T>`, `RefCell<T>` | if `T: Send` | no |
| `Mutex<T>` | if `T: Send` | if `T: Send` |
| `RwLock<T>` | if `T: Send` | if `T: Send + Sync` |
| `MutexGuard<T>` | no | if `T: Sync` |
| raw pointers | no | no |

```rust
use std::sync::Mutex;
use std::thread;

fn main() {
    let lock = Mutex::new(0);
    let guard = lock.lock().unwrap();
    thread::scope(|s| {
        s.spawn(move || println!("{}", *guard));
    });
}
```

```text
error[E0277]: `std::sync::MutexGuard<'_, i32>` cannot be sent between threads safely
   --> main.rs:8:17
    |
  8 |         s.spawn(move || println!("{}", *guard));
    |           ----- -------^^^^^^^^^^^^^^^^^^^^^^^
    |           |     |
    |           |     `std::sync::MutexGuard<'_, i32>` cannot be sent between threads safely
    |           |     within this `{closure@main.rs:8:17: 8:24}`
    |           required by a bound introduced by this call
    |
    = help: within `{closure@main.rs:8:17: 8:24}`, the trait `Send` is not implemented for `std::sync::MutexGuard<'_, i32>`
note: required because `guard` is used within this closure
   --> main.rs:8:41
    |
  8 |         s.spawn(move || println!("{}", *guard));
    |                                         ^^^^^
```

`Send` or `Sync` can be implemented by hand only with `unsafe impl`: the proof becomes your responsibility.

## Pitfalls

- A dropped `JoinHandle` detaches the thread; when `main` returns the process ends along with it.
- Two locks taken in opposite orders by two threads deadlock.
- Two separate locked operations are not atomic together: check and act under one guard.
- A forgotten sender keeps the receiver from finishing.
- `RwLock` does not promise any ordering between readers and writers.
- A `Condvar` may wake spuriously: check the condition in a loop or use `wait_while`.
- Many threads waiting on I/O are costly; size compute pools from `available_parallelism`.
- Parallel iterators and lock-free structures come from third-party crates such as `rayon` and `crossbeam`.

> ⚠️ Check: These points come from the standard library documentation; they were not run here.

## Interview questions

<details><summary>1. What does `join` return?</summary>

A `Result` with the closure's value or the panic.

→ [basics](basics.en.md#starting-a-thread)

</details>

<details><summary>2. Why may `scope` borrow?</summary>

All threads finish before it returns.

→ [basics](basics.en.md#scoped-threads)

</details>

<details><summary>3. When does iterating a receiver end?</summary>

When all senders are dropped.

→ [basics](basics.en.md#channels)

</details>

<details><summary>4. How is a `Mutex` unlocked?</summary>

By dropping the guard.

→ [basics](basics.en.md#mutex)

</details>

<details><summary>5. What does `sync_channel` give?</summary>

A bounded queue.

→ [advanced](advanced.en.md#channel-kinds)

</details>

<details><summary>6. What is a poisoned `Mutex`?</summary>

A holder panicked.

→ [advanced](advanced.en.md#rwlock-and-poisoning)

</details>

<details><summary>7. How long does a guard in a `match` scrutinee live?</summary>

Until the `match` ends.

→ [advanced](advanced.en.md#how-long-a-guard-lives)

</details>

<details><summary>8. How do `Send` and `Sync` differ?</summary>

Moving the value versus sharing a reference.

→ [advanced](advanced.en.md#send-and-sync)

</details>

<details><summary>9. When is `Relaxed` enough?</summary>

For an independent counter.

→ [expert](expert.en.md#memory-orderings)

</details>

<details><summary>10. Why `wait_while`?</summary>

It guards against spurious wake-ups.

→ [expert](expert.en.md#condvar-barrier-oncelock)

</details>

<details><summary>11. Does the compiler catch deadlocks?</summary>

No.

→ [expert](expert.en.md#which-types-are-send-and-sync)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [10 · Closures and iterators](../../modules/10-closures-and-iterators/overview.en.md)
- [C# concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [Go goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Python concurrency](../../../python/modules/15-concurrency/overview.en.md)

## Sources

- [The Book: fearless concurrency](https://doc.rust-lang.org/book/ch16-00-concurrency.html)
- [std::thread](https://doc.rust-lang.org/std/thread/)
- [std::sync](https://doc.rust-lang.org/std/sync/)
- [std::sync::atomic](https://doc.rust-lang.org/std/sync/atomic/)
- [Nomicon: Send and Sync](https://doc.rust-lang.org/nomicon/send-and-sync.html)
- [Edition Guide: if let temporary scope](https://doc.rust-lang.org/edition-guide/rust-2024/temporary-if-let-scope.html)
