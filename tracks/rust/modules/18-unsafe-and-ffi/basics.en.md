---
title: "18 · Unsafe and FFI: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 18 · Unsafe and FFI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The ownership and bounds checks from modules [02](../02-ownership-and-borrowing/basics.en.md) and [11](../11-smart-pointers/basics.en.md) are not omniscient: the compiler cannot prove some correct programs and C code has no checks at all. The `unsafe` block lets the author take responsibility. By the end of the module the reader can:

- explain what `unsafe` permits and what it does not turn off;
- work with raw pointers and write `// SAFETY:` comments;
- hide `unsafe` behind a safe function like `split_at_mut`;
- call C functions through `extern "C"` and `CString`.

## The model: manual control in a car with autopilot

Safe Rust is the autopilot: it does not let dangerous actions happen. `unsafe` is a manual mode for short stretches where the driver takes responsibility. The compiler still checks types and borrows inside the block but cannot check five operations: dereferencing a raw pointer, calling an `unsafe` function, accessing a `static mut`, implementing an `unsafe` trait and reading a `union` field. The author's task is to prove correctness and to **confine** `unsafe` to a small function with a safe interface: then the calling code is safe. **Undefined behavior (UB)** is a contract violation after which the compiler may generate any code.

```mermaid
flowchart TD
  S["safe code"] --> W["safe wrapper: checks preconditions"]
  W --> U["unsafe block: small, with // SAFETY:"]
  U --> R["raw pointers / C functions"]
```

## Raw pointers

`*const T` and `*mut T` are unchecked: they may be null, dangling, aliased. Creating one is safe, dereferencing is not.

```rust
fn main() {
    let mut value = 10;
    let pointer = &raw mut value; // creating a raw pointer is safe

    // SAFETY: `pointer` comes from a live local that nothing else is borrowing.
    unsafe {
        *pointer += 1;
        println!("{}", *pointer);
    }
    println!("{value} {}", pointer.is_null());
}
```

```text
11
11 false
```

```rust
fn main() {
    let value = 10;
    let pointer = &raw const value;
    println!("{}", *pointer);
}
```

```text
error[E0133]: dereference of raw pointer is unsafe and requires unsafe block
 --> main.rs:4:20
  |
4 |     println!("{}", *pointer);
  |                    ^^^^^^^^ dereference of raw pointer
  |
  = note: raw pointers may be null, dangling or unaligned; they can violate aliasing rules and cause data races: all of these are undefined behavior
```

## What unsafe permits

| Operation | Example |
|---|---|
| dereference a raw pointer | `*pointer` |
| call an `unsafe` function | `get_unchecked` |
| access a `static mut` | `TOTAL += 1` |
| implement an `unsafe` trait | `unsafe impl Send` |
| read a `union` field | `word.bytes` |

Type and borrow checking still apply inside the block.

## A safe wrapper

The compiler does not understand that two halves of a slice are disjoint:

```rust
fn main() {
    let mut data = [1, 2, 3, 4];
    let left = &mut data[..2];
    let right = &mut data[2..];
    left[0] += right[0];
}
```

```text
error[E0499]: cannot borrow `data` as mutable more than once at a time
 --> main.rs:4:22
  |
3 |     let left = &mut data[..2];
  |                     ---- first mutable borrow occurs here
4 |     let right = &mut data[2..];
  |                      ^^^^ second mutable borrow occurs here
5 |     left[0] += right[0];
  |     ------- first borrow later used here
  |
  = help: use `.split_at_mut(position)` to obtain two mutable non-overlapping sub-slices
```

You can prove it yourself:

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

`std` already has this function: `split_at_mut`.

## unsafe fn

```rust
/// Returns the element without a bounds check.
///
/// # Safety
///
/// `index` must be less than `values.len()`.
unsafe fn at(values: &[u32], index: usize) -> u32 {
    debug_assert!(index < values.len());
    // SAFETY: guaranteed by the caller.
    unsafe { *values.get_unchecked(index) }
}

fn main() {
    let values = [5, 6, 7];
    let index = 1;
    if index < values.len() {
        // SAFETY: checked on the line above.
        println!("{}", unsafe { at(&values, index) });
    }
}
```

```text
6
```

The `# Safety` section of the docs lists the caller's obligations.

## A scenario: calling a C library through a safe wrapper

C functions know nothing about Rust checks so every call to them is `unsafe`. The practice: declare the functions once and hide the contract behind a safe function.

```rust
use std::ffi::{CStr, CString, c_char, c_int};

// Declarations of functions from the C standard library (edition 2024: `unsafe extern`).
unsafe extern "C" {
    fn strlen(s: *const c_char) -> usize;
    fn abs(n: c_int) -> c_int;
}

// A safe wrapper: the unsafe contract is checked once, here.
fn c_length(text: &str) -> Result<usize, std::ffi::NulError> {
    let c_text = CString::new(text)?; // fails if the text contains a NUL byte
    // SAFETY: `c_text` is a valid NUL-terminated string that lives through the call.
    Ok(unsafe { strlen(c_text.as_ptr()) })
}

// A callback C code could call: the C ABI, no name mangling.
#[unsafe(no_mangle)]
pub extern "C" fn double_it(n: c_int) -> c_int {
    n * 2
}

fn main() {
    println!("{:?}", c_length("hello"));
    println!("{}", c_length("a\0b").is_err());
    // SAFETY: `abs` has no preconditions for this argument.
    println!("{}", unsafe { abs(-5) });
    println!("{}", double_it(21));

    let owned = CString::new("round trip").unwrap();
    // SAFETY: the pointer comes from a live CString and is NUL-terminated.
    let back = unsafe { CStr::from_ptr(owned.as_ptr()) };
    println!("{}", back.to_str().unwrap());
}
```

```text
Ok(5)
true
5
42
round trip
```

### Walkthrough

- `unsafe extern "C"` declares functions from C (in edition 2024 the word `unsafe` is required). `strlen` or `abs` can be called only in an `unsafe` block.
- `CString::new` appends the terminating NUL byte and rejects text with a NUL inside: the second call `c_length("a\0b")` is an error and the string never reaches C. So the check of obligations moves into the safe function and the calling code writes no `unsafe`.
- `#[unsafe(no_mangle)] extern "C"` makes `double_it` available to C under its own name; calling it from Rust is ordinary.
- `CStr::from_ptr` reads a C string back. The `// SAFETY:` comment before each block explains why the conditions hold: this is accepted practice.
- If the obligations are broken, for example a pointer beyond the object is dereferenced, undefined behavior (UB) occurs: the program may crash, work with garbage or "work". The behavior is not defined so showing the output of such code is pointless.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| call a C library | `extern "C"` + a safe wrapper | `unsafe` calls all over the code |
| a data structure that borrows cannot express | a small `unsafe` in a module | ordinary types and `Rc`/`RefCell` (if enough) |
| a speed-up confirmed by profiling | `get_unchecked` with a proof | premature optimization |
| two disjoint mutable parts of a slice | `split_at_mut` from `std` | your own implementation |
| bypassing a borrow error "by eye" | does not suit | redesign the data structure |

Comparison with analogues: In [C#](../../../csharp/modules/12a-span-and-memory/overview.en.md) the analogue is the `unsafe` context and pointers and in [Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md) the `unsafe` package. The Rust difference: `unsafe` is an exception confined to a small block with a documented contract and not a mode of the whole program; the rest of the code keeps its guarantees. The price is the author's responsibility: the compiler cannot check `unsafe` (the tool [Miri](https://github.com/rust-lang/miri) helps). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What check does `assert!(mid <= len)` perform in `split_at_mut` and why is the `unsafe` block incorrect without it?
2. What happens if `unsafe` is removed around the `strlen` call?
3. Why does `c_length("a\0b")` return an error and not pass the string to C?

<details>
<summary>Answers</summary>

1. It guarantees that both ranges lie inside the slice: with `mid > len` the second part would go out of bounds and `from_raw_parts_mut` would cause UB.
2. The compile error `E0133: call to unsafe function is unsafe and requires unsafe block`: the compiler requires explicitly taking responsibility.
3. `CString::new` rejects a NUL byte inside the text: C would consider the string ended there and would silently truncate it.

</details>

## Summary

- `unsafe` permits five operations but does not turn off type and borrow checking.
- Creating a raw pointer is safe and dereferencing it is not.
- A safe wrapper checks preconditions and hides `unsafe`; every block is accompanied by `// SAFETY:`.
- An `unsafe fn` documents the caller's obligations in a `# Safety` section.
- FFI: `unsafe extern "C"`, `CString`/`CStr` and `#[unsafe(no_mangle)]`; breaking the contract is UB.

**Next:** how to measure and speed up programs without giving up safety — in [module 19](../19-performance-and-memory/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [12 · Concurrency](../../modules/12-concurrency/overview.en.md)
- [Span and Memory](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Go reflection, unsafe and codegen](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [Reference: unsafety](https://doc.rust-lang.org/reference/unsafety.html)
- [Reference: behaviour considered undefined](https://doc.rust-lang.org/reference/behavior-considered-undefined.html)
- [The Rustonomicon: FFI](https://doc.rust-lang.org/nomicon/ffi.html)
- [std::ffi](https://doc.rust-lang.org/std/ffi/)
- [std::mem::MaybeUninit](https://doc.rust-lang.org/std/mem/union.MaybeUninit.html)
- [Edition Guide: unsafe extern](https://doc.rust-lang.org/edition-guide/rust-2024/unsafe-extern.html)
- [Miri](https://github.com/rust-lang/miri)
