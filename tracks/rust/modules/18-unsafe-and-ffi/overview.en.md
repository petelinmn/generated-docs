---
title: "18 · Unsafe and FFI"
lang: en
track: rust
kind: module
doc: overview
slug: 18-unsafe-and-ffi
part: 3
levels: [1, 2, 3, 4]
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 18 · Unsafe and FFI

🌐 [Русский](overview.ru.md) · **English**

> `unsafe` does not switch Rust's checks off; it permits a few operations whose correctness the compiler cannot prove. The proof becomes yours.

## In short

Raw pointers, safe wrappers, C calls and function exports were checked by running Rust 1.100.1 on Windows (MSVC).

## Key ideas

- An `unsafe` block is a promise that the conditions hold.
- A safe function must be sound for every argument.
- Record the invariant in a `// SAFETY:` comment.
- Undefined behaviour is not "a weird result": it voids guarantees for the whole program.
- Usually what you need already exists in the standard library.

## Minimal example

```rust
// A safe function over unsafe code: the caller cannot misuse it.
fn split_at_mut(values: &mut [i32], mid: usize) -> (&mut [i32], &mut [i32]) {
    let len = values.len();
    let pointer = values.as_mut_ptr();
    assert!(mid <= len); // the check that makes the unsafe block correct

    // SAFETY: both ranges are inside the slice and do not overlap.
    unsafe {
        (
            std::slice::from_raw_parts_mut(pointer, mid),
            std::slice::from_raw_parts_mut(pointer.add(mid), len - mid),
        )
    }
}

fn main() {
    let mut data = [1, 2, 3, 4];
    let (left, right) = split_at_mut(&mut data, 2);
    left[0] += right[0];
    right[1] += left[1];
    println!("{data:?}");
}
```

```text
[4, 2, 3, 6]
```

## When to use and when not

| Task | Means |
|---|---|
| Call a C library | `unsafe extern` with a wrapper on top |
| Expose a function to another language | `extern "C"`, `#[unsafe(no_mangle)]` |
| Your own data structure | `std` first; then `unsafe` with tests and Miri |
| "Faster without bounds checks" | measure first |
| Getting around the borrow checker | almost never needed |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | unsafe, raw pointers, calling C |
| [2. Advanced theory](advanced.en.md) | invariants, MaybeUninit, exporting, undefined behaviour |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 18-unsafe-and-ffi level 5` |
| 6. Tests | not created yet — `/learn rust 18-unsafe-and-ffi level 6` |

## Related materials

- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [12 · Concurrency](../../modules/12-concurrency/overview.en.md)
- [Span and Memory](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Go reflection, unsafe and codegen](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)
- [Rust performance and memory](../19-performance-and-memory/overview.en.md)
- [10 · Pin and self-references (Rust async)](../../../rust-async/modules/10-pin-and-self-references/overview.en.md)
- [04 · FFI (Rust systems)](../../../rust-systems/modules/04-ffi/overview.en.md)
- [02 · Raw pointers (Rust systems)](../../../rust-systems/modules/02-raw-pointers/overview.en.md)
- [02 · The first module in a browser (Rust Wasm)](../../../rust-wasm/modules/02-first-module/overview.en.md)
- [01 · A program without an operating system (Rust embedded)](../../../rust-embedded/modules/01-no-std/overview.en.md)
