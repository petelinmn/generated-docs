---
title: "02 · Raw pointers: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Raw pointers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## A pointer is not only a number

A pointer has **provenance**: knowledge of which piece of memory it may access. Two pointers with one address may have different rights. So turning an address into `usize` and back means losing provenance.

An example is a tag in the lowest bit: the address of a `u32` is a multiple of four, and two bits are free.

```rust
fn main() {
    let prices = Box::new([450_u32, 900]);
    let pointer = prices.as_ptr();

    // A tag in the lowest bit: a pointer to u32 is a multiple of four.
    let tagged = pointer.map_addr(|a| a | 1);
    println!("tagged: {}", tagged.addr() & 1 == 1);

    let clean = tagged.map_addr(|a| a & !1);
    // SAFETY: the address is the original one and the provenance was kept by map_addr.
    println!("{}", unsafe { *clean });
}
```

```text
tagged: true
450
```

| Function | What it does |
|---|---|
| `p.addr()` | a number for comparing and printing |
| `p.map_addr(f)` | changes the address keeping provenance |
| `p.with_addr(n)` | the same with a ready number |
| `p.expose_provenance()` | "remember" in order to restore later |
| `ptr::with_exposed_provenance(n)` | restore; Miri checks it worse |
| `ptr::without_provenance(n)` | a number one must not go through |

`p as usize as *const T` is `expose` and `with_exposed`: it is allowed, but new code uses the first three.

## The rules of offsets

`add` and `offset` require both the beginning and the result to be inside **one** piece (one element past the last is allowed). A violation is UB already when computing, without reading. `wrapping_add` requires nothing, but reading outside is still forbidden.

The total size of a piece does not exceed `isize::MAX` bytes, the allocator promises this.

## Reference: the main kinds of UB

| Violation | Example |
|---|---|
| access to freed or someone else's memory | a dangling pointer |
| unaligned access | `*p` instead of `read_unaligned` |
| an invalid value | a `bool` equal to 2, a `char` out of range, a zero reference |
| reading the uninitialised | `assume_init` without writing |
| breaking the rules of references | two `&mut` to one place, [module 05](../05-aliasing-and-miri/overview.en.md) |
| a data race | two threads, one writes, [module 06](../06-atomics/overview.en.md) |
| a wrong call | a foreign ABI, a panic across the border of C |
| `unreachable_unchecked` was reached | — |

A reference to an invalid value is UB even if it was not read. A raw pointer is not.

**Not** UB: a memory leak, a deadlock, an integer overflow (a panic in debug, modular in release).

## Why "it just works" means nothing

The compiler sees `if !p.is_null() { … }` after `*p`. As one has already gone through `p`, it is not zero, and the check is removed. It is in the source code, and it is not in the program. So UB "acts backwards" and shows up in another place.

## Gotchas

- **`Vec::from_raw_parts`** requires the same length, capacity, alignment and allocator: data from C are not given there.
- **`&raw mut` against `&mut`:** a reference to an unaligned or empty field is already UB, `&raw mut` is not.
- **`slice::from_raw_parts(ptr, 0)`** with a zero pointer is UB: `NonNull::dangling()` is needed.
- **A reference from a pointer gets any lifetime:** `unsafe { &*p }` may turn out to be `'static`. Tie it to an argument of the function.
- **`unsafe fn`** in edition 2024 does not make the body `unsafe`: blocks are written inside too.

## Interview questions

<details>
<summary>What exactly is `unsafe` about raw pointers?</summary>


Reading and writing through them. Creating and comparing is free.


</details>

<details>
<summary>What is UB?</summary>


A violation of rules with which the compiler promises nothing about the program.


</details>

<details>
<summary>Does `unsafe` turn off the borrow check?</summary>


No, it only allows five additional actions.


</details>

<details>
<summary>How does `write` differ from an assignment?</summary>


It does not destroy the former value.


</details>

<details>
<summary>Why `NonNull`?</summary>


It is not zero, gives a niche for `Option`, is covariant.


</details>

<details>
<summary>Why can uninitialised memory not be read as `u8`?</summary>


It has no definite value; two readings may give different results.


</details>

<details>
<summary>What is the provenance of a pointer?</summary>


A right to a particular piece of memory that an address as a number does not carry.


</details>

<details>
<summary>By how much does `p.add(1)` move for `*const u64`?</summary>


By 8 bytes.


</details>

<details>
<summary>What does Miri not find?</summary>


What did not run, and what foreign C code does.


</details>

<details>
<summary>What to write in `// SAFETY:`?</summary>


Why every requirement from the documentation of the called function is met.


</details>

## Code review checklist

- Every `unsafe` has a `// SAFETY:` to the point.
- An `unsafe fn` has a section `# Safety`.
- After a `read` it is clear who the owner is.
- Memory and sizes are computed alike when allocating and freeing.
- The tests pass in Miri.
- The safe way was considered and rejected with a reason.

## Related materials

- [Memory and layout](../01-memory-layout/overview.en.md)
- [Safe abstractions](../03-safe-abstractions/overview.en.md)
- [Unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)

## Sources

- [std::ptr: Provenance](https://doc.rust-lang.org/std/ptr/index.html#provenance)
- [Rustonomicon: What unsafe can do](https://doc.rust-lang.org/nomicon/what-unsafe-does.html)
- [Ralf Jung: What the hardware does is not what your program does](https://www.ralfj.de/blog/2019/07/14/uninit.html)
