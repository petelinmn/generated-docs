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
updated: 2026-12-08
---

# 12 · Concurrency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Threads, channels and `Mutex`.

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
