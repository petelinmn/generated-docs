---
title: "02 · Raw pointers"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 02-raw-pointers
part: 1
levels: [1, 2, 3, 4]
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Raw pointers

🌐 [Русский](overview.ru.md) · **English**

> A raw pointer is just an address. The compiler no longer watches whether it is alive, and the author has to answer for it.

## In brief

The module teaches to read and write memory by an address, to know what counts as a violation, and to find violations with the program Miri.

## Key ideas

- Creating a raw pointer is safe, reading through it is `unsafe`.
- `add(1)` moves by one element and not by a byte.
- Undefined behaviour is not "it will crash" but "anything may happen".
- At every `unsafe` block one writes why it is right: `// SAFETY:`.
- Miri runs the program and checks every access.

## Minimal example

```rust
fn main() {
    let mut prices = [450_u32, 900, 1200];
    let start: *mut u32 = prices.as_mut_ptr(); // the address of the first element

    // SAFETY: indexes 0..3 are inside the array; nobody else uses it now.
    unsafe {
        println!("first: {}", *start);
        println!("second: {}", *start.add(1)); // one element further, not one byte
        *start.add(2) = 1100;
    }
    println!("{prices:?}");
}
```

```text
first: 450
second: 900
[450, 900, 1100]
```

## When to use it and when not

| Task | With what |
|---|---|
| pass data to a function | a reference |
| a linked list, a tree | `Box`, `Rc` or indexes in a `Vec` |
| your own data structure | raw pointers inside a safe wrapper |
| call C | raw pointers |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | create, read, offset; undefined behaviour; Miri |
| [2. Advanced](advanced.en.md) | read, write and drop, NonNull, uninitialised memory |
| [3. Expert](expert.en.md) | pointer rules, provenance, the list of UB, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 02-raw-pointers level 5` |
| 6. Tests | not created yet — `/learn rust-systems 02-raw-pointers level 6` |

## Related materials

- [Memory and layout](../01-memory-layout/overview.en.md)
- [Safe abstractions](../03-safe-abstractions/overview.en.md)
- [Unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
