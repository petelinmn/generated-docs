---
title: "02 · Ownership and borrowing"
lang: en
track: rust
kind: module
doc: overview
slug: 02-ownership-and-borrowing
part: 1
levels: [1, 2, 3, 4]
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 02 · Ownership and borrowing

🌐 [Русский](overview.ru.md) · **English**

> Every value has one owner; when the owner goes out of scope the value is freed. A value can be lent by reference — under rules the compiler enforces.

## In short

Moves, references, drop order and borrow checker errors are shown with real Rust 1.100.1 compiler output.

## Key ideas

- Assignment and argument passing move a value.
- Simple (`Copy`) types are copied.
- Either one `&mut` or any number of `&`.
- A reference does not outlive its value.
- Values are freed deterministically, without a garbage collector.

## Minimal example

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    let first = &v[0];
    v.push(4); // may reallocate and leave `first` dangling
    println!("{first}");
}
```

```text
error[E0502]: cannot borrow `v` as mutable because it is also borrowed as immutable
 --> main.rs:4:5
  |
3 |     let first = &v[0];
  |                  - immutable borrow occurs here
4 |     v.push(4); // may reallocate and leave `first` dangling
  |     ^^^^^^^^^ mutable borrow occurs here
5 |     println!("{first}");
  |                ----- immutable borrow later used here
```

## When to use and when not

| The function needs to | Parameter |
|---|---|
| only read | `&T`, preferably `&str` and `&[T]` |
| modify | `&mut T` |
| keep or consume | `T` |
| a small `Copy` value | `T` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | moves, Copy, references, slices |
| [2. Advanced theory](advanced.en.md) | the borrow checker in practice, mem::take |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 02-ownership-and-borrowing level 5` |
| 6. Tests | not created yet — `/learn rust 02-ownership-and-borrowing level 6` |

## Related materials

- [01 · Basics and Cargo](../../modules/01-basics-and-cargo/overview.en.md)
- [Go slices and shared memory](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- [Memory and GC in .NET](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Rust structs, enums and patterns](../03-structs-enums-and-patterns/overview.en.md)
- [Rust collections and strings](../04-collections-and-strings/overview.en.md)
- [Rust lifetimes](../09-lifetimes/overview.en.md)
- [Rust smart pointers](../11-smart-pointers/overview.en.md)
- [Rust unsafe and FFI](../18-unsafe-and-ffi/overview.en.md)
