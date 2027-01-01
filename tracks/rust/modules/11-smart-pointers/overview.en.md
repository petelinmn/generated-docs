---
title: "11 · Smart pointers"
lang: en
track: rust
kind: module
doc: overview
slug: 11-smart-pointers
part: 2
levels: [1, 2, 3, 4]
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 11 · Smart pointers

🌐 [Русский](overview.ru.md) · **English**

> A smart pointer is a type that behaves like a reference and adds behavior: heap ownership, reference counting, borrow checking at run time.

## In short

`Box`, `Rc`, `Arc`, `RefCell`, `Weak`, `Cow` and `Drop` were checked by running Rust 1.100.1.

## Key ideas

- `Box` is a single owner with the value on the heap.
- `Rc` and `Arc` allow several owners; `Arc` works across threads.
- `RefCell` moves borrow checking to run time.
- A cycle of `Rc` is never freed; make back-links `Weak`.
- `Drop` runs deterministically when the scope ends.

## Minimal example

```rust
use std::cell::RefCell;
use std::rc::Rc;

fn main() {
    let log = Rc::new(RefCell::new(Vec::new()));
    let writer = Rc::clone(&log);

    writer.borrow_mut().push("start");
    log.borrow_mut().push("stop");
    println!("{:?}", log.borrow());
}
```

```text
["start", "stop"]
```

## When to use and when not

| Task | Type |
|---|---|
| Recursive type, trait object | `Box<T>` |
| Several owners in one thread | `Rc<T>` |
| Several owners across threads | `Arc<T>` |
| Mutating shared data | `Rc<RefCell<T>>`, `Arc<Mutex<T>>` |
| Copy only on modification | `Cow<T>` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Box, Rc, RefCell |
| [2. Advanced theory](advanced.en.md) | Weak, Arc, Cow, Deref and Drop |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 11-smart-pointers level 5` |
| 6. Tests | not created yet — `/learn rust 11-smart-pointers level 6` |

## Related materials

- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [C# memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Go memory and GC](../../../golang/modules/15-memory-and-gc/overview.en.md)
- [Rust concurrency](../12-concurrency/overview.en.md)
- [Rust I/O and serde](../14-io-and-serde/overview.en.md)
- [Rust advanced type system](../16-advanced-types/overview.en.md)
- [Rust unsafe and FFI](../18-unsafe-and-ffi/overview.en.md)
- [Rust performance and memory](../19-performance-and-memory/overview.en.md)
- Theory: [runtime and garbage collection](../../../compilers/modules/09-runtime-and-gc/overview.en.md) — reference counting versus tracing collection
- [03 · Safe abstractions (Rust systems)](../../../rust-systems/modules/03-safe-abstractions/overview.en.md)
