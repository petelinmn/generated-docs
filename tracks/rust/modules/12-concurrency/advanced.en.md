---
title: "12 · Concurrency: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 12 · Concurrency: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Thread failures, locks, atomics and marker traits.

## A panic in a thread

```rust
use std::thread;

fn main() {
    let handle = thread::spawn(|| panic!("boom"));
    let result = handle.join();
    println!("joined, failed: {}", result.is_err());
}
```

```text
joined, failed: true

thread '<unnamed>' panicked at main.rs:4:35:
boom
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

`thread::scope` itself panics if a thread you did not `join` has panicked.

## Channel kinds

```rust
use std::sync::mpsc::{self, TryRecvError, TrySendError};

fn main() {
    let (tx, rx) = mpsc::sync_channel(1); // room for one message
    println!("{:?}", tx.try_send(1));
    println!("{}", matches!(tx.try_send(2), Err(TrySendError::Full(2))));
    println!("{:?}", rx.try_recv());
    println!("{}", rx.try_recv() == Err(TryRecvError::Empty));
    drop(tx);
    println!("{}", rx.try_recv() == Err(TryRecvError::Disconnected));

    let (tx, rx) = mpsc::channel();
    drop(rx);
    println!("{:?}", tx.send(5)); // the value comes back in the error
}
```

```text
Ok(())
true
Ok(1)
true
true
Err(SendError { .. })
```

`channel` is unbounded, `sync_channel(n)` blocks the sender while the queue is full, which gives backpressure.

## A worker pool

```rust
use std::sync::{Mutex, mpsc};
use std::thread;

fn main() {
    let (job_tx, job_rx) = mpsc::sync_channel::<u64>(4);
    let (result_tx, result_rx) = mpsc::channel();
    let job_rx = Mutex::new(job_rx); // the receiver is shared by the workers

    thread::scope(|s| {
        for _ in 0..3 {
            let result_tx = result_tx.clone();
            let job_rx = &job_rx;
            s.spawn(move || {
                loop {
                    let job = job_rx.lock().unwrap().recv(); // unlocked at `;`
                    let Ok(n) = job else { break };
                    result_tx.send(n * n).unwrap();
                }
            });
        }
        for n in 1..=10 {
            job_tx.send(n).unwrap(); // blocks while the queue is full
        }
        drop(job_tx); // tells the workers to stop
    });
    drop(result_tx);

    println!("{}", result_rx.iter().sum::<u64>());
}
```

```text
385
```

## RwLock and poisoning

```rust
use std::sync::RwLock;

fn main() {
    let config = RwLock::new(vec!["a"]);
    {
        let one = config.read().unwrap();
        let two = config.read().unwrap(); // many readers at once
        println!("{} {}", one.len(), two.len());
        println!("writer blocked: {}", config.try_write().is_err());
    }
    config.write().unwrap().push("b");
    println!("{:?}", config.read().unwrap());
}
```

```text
1 1
writer blocked: true
["a", "b"]
```

If a thread panics while holding a `Mutex`, the data may be left half-updated. The lock is marked as poisoned:

```rust
use std::sync::{Arc, Mutex};
use std::thread;

fn main() {
    let data = Arc::new(Mutex::new(vec![1]));
    let other = Arc::clone(&data);
    let _ = thread::spawn(move || {
        let _guard = other.lock().unwrap();
        panic!("died while holding the lock");
    })
    .join();

    println!("poisoned: {}", data.is_poisoned());
    let recovered = data.lock().unwrap_or_else(|e| e.into_inner());
    println!("{recovered:?}");
}
```

```text
poisoned: true
[1]

thread '<unnamed>' panicked at main.rs:9:9:
died while holding the lock
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## How long a guard lives

```rust
use std::sync::Mutex;

fn main() {
    let queue = Mutex::new(vec![1, 2, 3]);
    let free = || queue.try_lock().is_ok();

    let item = queue.lock().unwrap().pop(); // the guard dies at `;`
    println!("{item:?} free: {}", free());

    if let Some(item) = queue.lock().unwrap().pop() {
        println!("{item} free: {}", free()); // still locked
    }

    match queue.lock().unwrap().pop() {
        Some(item) => println!("{item} free: {}", free()), // still locked
        None => {}
    }

    if let Some(item) = queue.lock().unwrap().pop() {
        println!("{item}");
    } else {
        println!("else, free: {}", free()); // edition 2024 releases it
    }
}
```

```text
Some(3) free: true
2 free: false
1 free: false
else, free: true
```

Calling `lock` on the same `Mutex` from the same thread at the "still locked" points deadlocks or panics. Take the value with a separate `let` so the guard dies at once.

## Atomics

```rust
use std::sync::atomic::{AtomicU64, Ordering};
use std::thread;

static REQUESTS: AtomicU64 = AtomicU64::new(0);

fn main() {
    thread::scope(|s| {
        for _ in 0..8 {
            s.spawn(|| {
                for _ in 0..1000 {
                    REQUESTS.fetch_add(1, Ordering::Relaxed);
                }
            });
        }
    });
    println!("{}", REQUESTS.load(Ordering::Relaxed));
    println!(
        "{:?}",
        REQUESTS.compare_exchange(8000, 0, Ordering::SeqCst, Ordering::SeqCst)
    );
    println!(
        "{:?}",
        REQUESTS.compare_exchange(8000, 1, Ordering::SeqCst, Ordering::SeqCst)
    );
}
```

```text
8000
Ok(8000)
Err(0)
```

## Send and Sync

`T: Send` means the value can move to another thread. `T: Sync` means `&T` can. The compiler derives both from the fields.

```rust
use std::sync::{Arc, Mutex, mpsc};

fn send<T: Send>() -> bool {
    true
}

fn sync<T: Sync>() -> bool {
    true
}

struct Job {
    name: String,
}

fn main() {
    // This compiles only if every bound holds.
    println!("{}", send::<Job>() && sync::<Job>()); // derived from the fields
    println!("{}", send::<Arc<Mutex<Job>>>() && sync::<Arc<Mutex<Job>>>());
    println!("{}", send::<mpsc::Receiver<Job>>());
    println!("{}", Job { name: "x".into() }.name);
}
```

```text
true
true
true
x
```

```rust
use std::cell::Cell;
use std::thread;

fn main() {
    let hits = Cell::new(0);
    thread::scope(|s| {
        s.spawn(|| hits.set(1));
    });
}
```

```text
error[E0277]: `Cell<i32>` cannot be shared between threads safely
   --> main.rs:7:17
    |
  7 |         s.spawn(|| hits.set(1));
    |           ----- ^^^^^^^^^^^^^^ `Cell<i32>` cannot be shared between threads safely
    |           |
    |           required by a bound introduced by this call
    |
    = help: the trait `Sync` is not implemented for `Cell<i32>`
    = note: if you want to do aliasing and mutation between multiple threads, use `std::sync::RwLock` or `std::sync::atomic::AtomicI32` instead
    = note: required for `&Cell<i32>` to implement `Send`
note: required because `hits` is used within this closure
   --> main.rs:7:20
    |
  7 |         s.spawn(|| hits.set(1));
    |                    ^^^^
```

## Related materials

- [Expert theory](expert.en.md)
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
