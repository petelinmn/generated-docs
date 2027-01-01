---
title: "12 · Concurrency"
lang: en
track: rust
kind: module
doc: overview
slug: 12-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 12 · Concurrency

🌐 [Русский](overview.ru.md) · **English**

> Data races do not compile in safe Rust: the same ownership and borrowing rules, plus the `Send` and `Sync` traits, check access across threads.

## In short

Threads, channels, locks, atomics and `Send`/`Sync` were checked by running Rust 1.100.1.

## Key ideas

- `thread::spawn` needs owned captures; `thread::scope` lets you borrow.
- Channels transfer ownership of a value.
- `Mutex<T>` protects data, not a section of code.
- `Send` means it can move to a thread, `Sync` that it can be shared by reference.
- The compiler does not catch deadlocks or logical races.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| Parallelize work over local data | `thread::scope` |
| Pass jobs and results | `mpsc` |
| Shared mutable state | `Mutex`, `RwLock` |
| A counter or a flag | atomics |
| Lots of waiting on I/O | async |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | threads, channels, Mutex |
| [2. Advanced theory](advanced.en.md) | Send and Sync, atomics, Condvar |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 12-concurrency level 5` |
| 6. Tests | not created yet — `/learn rust 12-concurrency level 6` |

## Related materials

- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [10 · Closures and iterators](../../modules/10-closures-and-iterators/overview.en.md)
- [C# concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [Go goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Python concurrency](../../../python/modules/15-concurrency/overview.en.md)
- [Rust async and Tokio](../13-async-and-tokio/overview.en.md)
- [Rust unsafe and FFI](../18-unsafe-and-ffi/overview.en.md)
- [03 · Channels and synchronization (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.en.md)
- [06 · Atomics (Rust systems)](../../../rust-systems/modules/06-atomics/overview.en.md)
