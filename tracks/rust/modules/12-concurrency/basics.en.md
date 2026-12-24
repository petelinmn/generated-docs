---
title: "12 · Concurrency: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 12 · Concurrency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The smart pointers from [module 11](../11-smart-pointers/basics.en.md) worked in one thread. Parallel code runs simultaneously in several threads and usually shares data. The typical errors of such code are data races: two threads change one value without coordination. In Rust the compiler filters out such errors. By the end of the module the reader can:

- start threads and get the result through `join`;
- safely borrow local data through `thread::scope`;
- pass values through channels (`mpsc`);
- share mutable state through `Arc<Mutex<T>>`.

## The model: a shared kitchen

Threads are cooks in a shared kitchen. **Message passing** (a channel, `mpsc`): cooks pass dishes along a belt and share nothing. **Shared state** (`Mutex`): one cutting board with a lock: take it, work, and the lock is released when `guard` disappears. `Arc` is several keys to the kitchen that are safe for different cooks. The safety rules are written in types: the marker trait `Send` means "the value can be moved to another thread" and `Sync` means "the value can be referenced from several threads". The compiler checks them for each type itself.

```mermaid
flowchart LR
  M["main"] -->|"spawn(move ..)"| T1["thread 1"]
  M -->|"spawn(move ..)"| T2["thread 2"]
  T1 -->|"tx.send"| CH[("channel")]
  T2 -->|"tx.send"| CH
  CH -->|"rx.iter()"| M
  T1 -.->|"lock()"| MX["Arc&lt;Mutex&lt;T&gt;&gt;"]
  T2 -.->|"lock()"| MX
```

## Starting a thread

```rust
use std::thread;

fn main() {
    let numbers = vec![1, 2, 3, 4];
    let handle = thread::spawn(move || numbers.iter().sum::<i32>());
    println!("{}", handle.join().unwrap()); // join returns the closure's value
}
```

```text
10
```

A thread may outlive the function that started it, so it cannot borrow local variables:

```rust
use std::thread;

fn main() {
    let numbers = vec![1, 2, 3];
    let handle = thread::spawn(|| println!("{numbers:?}"));
    handle.join().unwrap();
}
```

```text
error[E0373]: closure may outlive the current function, but it borrows `numbers`, which is owned by the current function
 --> main.rs:5:32
  |
5 |     let handle = thread::spawn(|| println!("{numbers:?}"));
  |                                ^^            ------- `numbers` is borrowed here
  |                                |
  |                                may outlive borrowed value `numbers`
  |
note: function requires argument type to outlive `'static`
 --> main.rs:5:18
  |
5 |     let handle = thread::spawn(|| println!("{numbers:?}"));
  |                  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
help: to force the closure to take ownership of `numbers` (and any other referenced variables), use the `move` keyword
  |
5 |     let handle = thread::spawn(move || println!("{numbers:?}"));
  |                                ++++
```

## Scoped threads

```rust
use std::thread;

fn main() {
    let numbers = vec![1, 2, 3, 4, 5, 6];
    let mut total = 0;
    thread::scope(|s| {
        let (left, right) = numbers.split_at(3); // borrowing locals is fine here
        let a = s.spawn(move || left.iter().sum::<i32>());
        let b = s.spawn(move || right.iter().sum::<i32>());
        total = a.join().unwrap() + b.join().unwrap();
    }); // every thread has finished at this point
    println!("{total} {numbers:?}");
}
```

```text
21 [1, 2, 3, 4, 5, 6]
```

## Channels

```rust
use std::sync::mpsc;
use std::thread;

fn main() {
    let (tx, rx) = mpsc::channel();
    for worker in 1..=3 {
        let tx = tx.clone();
        thread::spawn(move || tx.send(worker * 10).unwrap());
    }
    drop(tx); // otherwise the loop below would never end

    let mut results: Vec<i32> = rx.iter().collect();
    results.sort(); // arrival order is not defined
    println!("{results:?}");
}
```

```text
[10, 20, 30]
```

`send` moves the value: the sender can no longer use it. The receiver finishes iterating once every sender is dropped.

## Mutex

```rust
use std::sync::Mutex;
use std::thread;

fn main() {
    let counter = Mutex::new(0);
    thread::scope(|s| {
        for _ in 0..8 {
            s.spawn(|| {
                for _ in 0..1000 {
                    *counter.lock().unwrap() += 1; // unlocked when the guard drops
                }
            });
        }
    });
    println!("{}", counter.into_inner().unwrap());
}
```

```text
8000
```

`lock` returns a `LockResult` with a guard. The data cannot be reached without taking the lock, and it is released automatically.

## A scenario: a shared stock from several threads

Four buyer threads decrease a shared stock. The data is shared through `Arc` (a thread-safe owner counter) and accessed through a `Mutex`.

```rust
use std::collections::HashMap;
use std::sync::{Arc, Mutex};
use std::thread;

fn main() {
    // Shared inventory: Arc gives several owners, Mutex gives exclusive access.
    let stock = Arc::new(Mutex::new(HashMap::from([("apple", 10), ("pear", 5)])));

    let mut handles = Vec::new();
    for buyer in 0..4 {
        let stock = Arc::clone(&stock);
        handles.push(thread::spawn(move || {
            let mut guard = stock.lock().unwrap();
            let apples = guard.get_mut("apple").unwrap();
            if *apples > 0 {
                *apples -= 1;
                true
            } else {
                println!("buyer {buyer}: sold out");
                false
            }
        }));
    }
    let sold = handles.into_iter().map(|h| h.join().unwrap()).filter(|ok| *ok).count();

    let guard = stock.lock().unwrap();
    println!("sold {sold}, apples left {}, pears {}", guard["apple"], guard["pear"]);
    println!("owners: {}", Arc::strong_count(&stock));
}
```

```text
sold 4, apples left 6, pears 5
owners: 1
```

`Rc` instead of `Arc` does not compile: the compiler does not let it into another thread.

```rust
use std::rc::Rc;
use std::thread;

fn main() {
    let shared = Rc::new(5);
    let handle = thread::spawn(move || println!("{shared}"));
    handle.join().unwrap();
}
```

```text
error[E0277]: `Rc<i32>` cannot be sent between threads safely
   --> main.rs:6:32
    |
  6 |     let handle = thread::spawn(move || println!("{shared}"));
    |                  ------------- -------^^^^^^^^^^^^^^^^^^^^^
    |                  |             |
    |                  |             `Rc<i32>` cannot be sent between threads safely
    |                  |             within this `{closure@main.rs:6:32: 6:39}`
    |                  required by a bound introduced by this call
    |
    = help: within `{closure@main.rs:6:32: 6:39}`, the trait `Send` is not implemented for `Rc<i32>`
note: required because it's used within this closure
   --> main.rs:6:32
    |
  6 |     let handle = thread::spawn(move || println!("{shared}"));
    |                                ^^^^^^^
note: required by a bound in `spawn`
   --> library/std/src/thread/functions.rs:128:8
    |
125 | pub fn spawn<F, T>(f: F) -> JoinHandle<T>
    |        ----- required by a bound in this function
...
128 |     F: Send + 'static,
    |        ^^^^ required by this bound in `spawn`

For more information about this error, try `rustc --explain E0277`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Walkthrough

- Each thread gets its own clone of the `Arc` and all clones point to one `Mutex`. `lock()` waits until another thread releases the lock; the lock is released when `guard` leaves the scope.
- The output `sold 4, apples left 6`: all purchases are counted, no races. The order of threads is undefined so which buyer came first is not known in advance.
- After `join` one owner remains (`owners: 1`): the clones vanished with the threads.
- The error `E0277` with the text `cannot be sent between threads safely` relates to the marker trait `Send`: `Rc` does not implement it because a counter without atomic operations would break under access from two threads.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| compute independently and collect results | `spawn` + `join` or `scope` | shared state |
| threads read local data and finish right here | `thread::scope` (no `move` and `Arc`) | `spawn` with `'static` |
| a pipeline: producers and a consumer | an `mpsc` channel | `Mutex<Vec<T>>` with polling |
| a shared counter or cache changed by many | `Arc<Mutex<T>>` | a global mutable variable |
| many thousands of I/O waits | `async` ([module 13](../13-async-and-tokio/basics.en.md)) | a thread per connection |

Comparison with analogues: The model is comparable to [C# threads](../../../csharp/modules/18-concurrency/overview.en.md) and [Go goroutines](../../../golang/modules/09-goroutines-and-channels/overview.en.md) (channels too) and to [Python concurrency](../../../python/modules/15-concurrency/overview.en.md) where the GIL limits threads. The main Rust difference: a data race cannot be compiled and the error is found before the run and not through fluctuations in production. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if `move` is removed from `thread::spawn(move || …)` in the scenario?
2. Why does the channel example need `drop(tx)` and what happens without it?
3. How does the result `sold` change if 12 apples are bought (12 threads instead of 4)?

<details>
<summary>Answers</summary>

1. The compiler refuses: the closure refers to `stock` from the function and the thread may outlive it (`E0373`).
2. `rx.iter()` ends when all senders are closed. The original `tx` stays in `main` so without `drop(tx)` the loop waits forever.
3. 10 are sold (left 0): the others get `sold out`. Which buyers exactly depends on the thread order.

</details>

## Summary

- `thread::spawn` starts a thread; `join` waits for it and returns the result; the closure is usually `move`.
- `thread::scope` lets threads borrow local data: all threads finish before `scope` is left.
- An `mpsc` channel passes values by moving ownership; iteration ends when all senders are closed.
- `Arc<Mutex<T>>` is shared mutable state; the lock is released automatically with the `guard`.
- `Send` and `Sync` are checked by the compiler: a data race does not compile.

**Next:** how to serve thousands of waiting tasks without thousands of threads — `async` and `tokio` — in [module 13](../13-async-and-tokio/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
