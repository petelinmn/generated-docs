---
title: "02 · Raw pointers: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Raw pointers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [memory layout](../01-memory-layout/overview.en.md), [an introduction to unsafe](../../../rust/modules/18-unsafe-and-ffi/overview.en.md) · **Time:** ~45 min

## What this module is about

The store needs its own list of records that the standard library does not have. It cannot be built with references: the compiler cannot prove that all is right. Addresses remain. By the end of the module the reader can:

- get a pointer, read, write, offset;
- name the main violations;
- check a program in Miri.

## Model: an address on a piece of paper

A reference `&T` is a pass with a guard: while you have it, the house stands and the door opens. A raw pointer `*const T` is a piece of paper with an address. The house may have been pulled down, another may have grown in its place. The paper can be copied, lost and kept as long as you like. One thing is dangerous: going to the address.

| | `&T`, `&mut T` | `*const T`, `*mut T` |
|---|---|---|
| may be zero | no | yes |
| the data are alive | the compiler checks | you check |
| aligned | always | you check |
| how many per place | one `&mut` or many `&` | any number |
| reading | ordinary code | `unsafe` |

## Create, read, offset

The example is in the [overview](overview.en.md). Line by line:

- `prices.as_mut_ptr()` is the address of the first element. More ways: `&raw const x`, `&raw mut x`.
- `*start` is reading, `unsafe` is needed.
- `start.add(1)` is the next `u32`: the address grew by 4 bytes.
- `// SAFETY:` answers the question "why is this right". If you cannot answer, the block is wrong.

## Undefined behaviour

If a rule is broken, the program does not have to crash. It may return the right answer today, a wrong one tomorrow, and after a change of the compiler remove a password check. The compiler **assumes that there are no violations** and builds optimisations on it. This is **undefined behaviour** (UB).

An ordinary run does not show UB. **Miri** does, an executor that watches every byte:

```text
rustup toolchain install nightly --component miri,rust-src
cargo +nightly miri run
```

### The house was pulled down

```rust
fn latest() -> *const u32 {
    let price = 450;
    &raw const price // the variable dies at the end of the function
}

fn main() {
    let pointer = latest();
    println!("{}", unsafe { *pointer });
}
```

```text
error: Undefined Behavior: memory access failed: alloc1 has been freed, so this pointer is dangling
 --> src/main.rs:8:29
  |
8 |     println!("{}", unsafe { *pointer });
  |                             ^^^^^^^^ Undefined Behavior occurred here
help: alloc1 was allocated here:
 --> src/main.rs:2:9
  |
2 |     let price = 450;
  |         ^^^^^
help: alloc1 was deallocated here:
 --> src/main.rs:4:1
  |
4 | }
  | ^
```

The function returned the address of its variable, and the tray of the stack is already gone. The compiler would not let a reference through, a pointer is your care. Miri names the place of reading, birth and death.

### Over the fence

```rust
fn main() {
    let prices = vec![450_u32, 900];
    let start = prices.as_ptr();
    println!("{}", unsafe { *start.add(1) });
    println!("{}", unsafe { *start.add(2) }); // past the end
}
```

```text
900
error: Undefined Behavior: memory access failed: attempting to access 4 bytes, but got alloc1+0x8 which is at or beyond the end of the allocation of size 8 bytes
 --> src/main.rs:5:29
  |
5 |     println!("{}", unsafe { *start.add(2) }); // past the end
  |                             ^^^^^^^^^^^^^ Undefined Behavior occurred here
help: alloc1 was allocated here:
 --> src/main.rs:2:18
  |
2 |     let prices = vec![450_u32, 900];
  |                  ^^^^^^^^^^^^^^^^^^
```

Two elements are indexes 0 and 1. The first reading is right, the second went past the end.

### A crooked address

```rust
fn main() {
    let bytes = [1_u8, 44, 1, 0, 0, 7];
    let number = unsafe { *bytes.as_ptr().add(1).cast::<u32>() };
    println!("{number}");
}
```

```text
error: Undefined Behavior: accessing memory based on pointer with alignment 1, but alignment 4 is required
 --> src/main.rs:3:27
  |
3 |     let number = unsafe { *bytes.as_ptr().add(1).cast::<u32>() };
  |                           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
```

On your computer this most likely works and returns 300. But the rule is broken. The right way:

```rust
fn main() {
    let bytes = [1_u8, 44, 1, 0, 0, 7];
    // SAFETY: bytes 1..5 are inside the array; read_unaligned does not need alignment.
    let number = unsafe { bytes.as_ptr().add(1).cast::<u32>().read_unaligned() };
    println!("{number}");
}
```

```text
300
```

## When to use

| Instead of a pointer | If |
|---|---|
| an index in a `Vec` | nodes refer to each other |
| `Rc<RefCell<T>>` | there are several owners, speed is not the main thing |
| `split_at_mut`, `get_disjoint_mut` | two parts of a slice are needed |
| a ready crate (`slab`, `petgraph`) | the structure is a known one |

**Does not fit:** "getting around" the borrow check. If the compiler refused, it is usually right, and a pointer only hides the error.

## Try it yourself

<details>
<summary>In the first example read `*start.add(3)` and run `cargo run`, then Miri.</summary>


An ordinary run prints a random number or crashes. Miri points at the line.


</details>

<details>
<summary>Remove `unsafe`.</summary>


Error E0133: reading through a raw pointer requires `unsafe`.


</details>

## Beginner mistakes

- ❌ "It works, so it is right" → ✅ Miri.
- ❌ `add(4)` "by 4 bytes" → ✅ the count is in elements.
- ❌ One `unsafe` for the whole function → ✅ small blocks with an explanation.
- ❌ Keeping a pointer to an element of a `Vec` and adding new ones → ✅ elements move when it grows.

## Summary

- A pointer is safe while nobody goes through it.
- UB is a broken agreement with the compiler and not a crash.
- Every `unsafe` is explained and checked in Miri.

**Next:** how to hide pointers behind a safe interface is in [module 03](../03-safe-abstractions/overview.en.md).

## Related materials

- [Memory and layout](../01-memory-layout/overview.en.md)
- [Safe abstractions](../03-safe-abstractions/overview.en.md)
- [Unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)

## Sources

- [std::ptr](https://doc.rust-lang.org/std/ptr/)
- [Miri](https://github.com/rust-lang/miri)
- [Rust Reference: Behavior considered undefined](https://doc.rust-lang.org/reference/behavior-considered-undefined.html)
