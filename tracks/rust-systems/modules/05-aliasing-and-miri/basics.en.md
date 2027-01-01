---
title: "05 · Aliasing and Miri: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Aliasing and Miri: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [raw pointers](../02-raw-pointers/overview.en.md), [safe abstractions](../03-safe-abstractions/overview.en.md) · **Time:** ~45 min

## What this module is about

The memory is alive, the address is aligned, the number is in place, and Miri still reports an error. The reason is not in the bytes but in the promises. By the end of the module the reader can:

- explain what `&T` and `&mut T` promise;
- find a violation in `unsafe` code;
- change data behind a shared reference lawfully.

## Model: a document being edited

A document is either handed out for reading (any number of copies, but no changes) or given to one editor. The editor is sure that nobody edits at the same time and keeps the changes in their head until finished. If someone changes the original secretly, the changes are lost.

The compiler is such an editor: it keeps a value in a register instead of reading memory again.

```mermaid
flowchart LR
  P["a place in memory"] -->|"&mut T"| A["one, reads and writes"]
  P -->|"&T, &T, &T"| B["many, only read"]
  P -->|"*mut T"| C["any number,<br>but not during a &mut"]
```

## Why these rules

```rust
fn apply_discount(price: &mut u64, discount: &u64) {
    *price -= *discount;
    *price -= *discount; // the compiler may reuse the first value of `discount`
}

fn main() {
    let mut price = 100;
    let pointer = &raw mut price;
    unsafe { apply_discount(&mut *pointer, &*pointer) }; // the same place twice
    println!("{price}");
}
```

```text
error: Undefined Behavior: trying to retag from <523> for SharedReadOnly permission at alloc1[0x0], but that tag does not exist in the borrow stack for this location
 --> src/main.rs:1:36
  |
1 | fn apply_discount(price: &mut u64, discount: &u64) {
  |                                    ^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of function-entry retag at alloc1[0x0..0x8]
help: <523> was created by a SharedReadOnly retag at offsets [0x0..0x8]
 --> src/main.rs:9:44
  |
9 |     unsafe { apply_discount(&mut *pointer, &*pointer) }; // the same place twice
  |                                            ^^^^^^^^^
help: <523> was later invalidated at offsets [0x0..0x8] by a Unique function-entry retag inside this call
 --> src/main.rs:9:14
  |
9 |     unsafe { apply_discount(&mut *pointer, &*pointer) }; // the same place twice
  |              ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
```

The function subtracts a discount twice. The compiler has the right to read `discount` once: `&u64` promises that the number does not change. But the caller passed one place twice, and after the first subtraction the discount became zero. The answer depends on how it was compiled: 0 or −100 modulo 2⁶⁴. Safe code cannot call it like this.

Miri stopped the program right at the entrance to the function.

## Someone interfered

```rust
fn main() {
    let mut price = 450;
    let pointer = &raw mut price;

    let unique = unsafe { &mut *pointer }; // "only I use this place now"
    unsafe { *pointer = 500 }; // …but someone else does
    *unique += 1;
    println!("{price}");
}
```

```text
error: Undefined Behavior: attempting a read access using <521> at alloc1[0x0], but that tag does not exist in the borrow stack for this location
 --> src/main.rs:7:5
  |
7 |     *unique += 1;
  |     ^^^^^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of an access at alloc1[0x0..0x4]
help: <521> was created by a Unique retag at offsets [0x0..0x4]
 --> src/main.rs:5:27
  |
5 |     let unique = unsafe { &mut *pointer }; // "only I use this place now"
  |                           ^^^^^^^^^^^^^
help: <521> was later invalidated at offsets [0x0..0x4] by a write access
 --> src/main.rs:6:14
  |
6 |     unsafe { *pointer = 500 }; // …but someone else does
  |              ^^^^^^^^^^^^^^
```

The report is read from the bottom up:

1. Line 5: a reference `unique` was created, the only access.
2. Line 6: a write through `pointer`. From this moment `unique` is **invalid**.
3. Line 7: it is used all the same, which is UB.

The point is not that `pointer` is raw. The point is the order. The right way:

```rust
fn main() {
    let mut price = 450;
    let pointer = &raw mut price;

    let unique = unsafe { &mut *pointer };
    *unique += 1; // the last use: from here on the reference does not count
    unsafe { *pointer += 50 };
    println!("{price}");
}
```

```text
501
```

First the reference did its work, then the pointer again. A reference ends with its last use and not with the end of the block.

## Changing through a shared reference

The most frequent temptation is "just one field". The compiler catches simple cases:

```rust
fn touch(counter: &u32) {
    let counter = std::ptr::from_ref(counter).cast_mut();
    unsafe { *counter += 1 };
}

fn main() {
    touch(&0);
}
```

```text
error: assigning to `&T` is undefined behavior, consider using an `UnsafeCell`
 --> src/main.rs:3:14
  |
2 |     let counter = std::ptr::from_ref(counter).cast_mut();
  |                   -------------------------------------- casting happened here
3 |     unsafe { *counter += 1 };
  |              ^^^^^^^^^^^^^
  |
  = note: for more information, visit <https://doc.rust-lang.org/book/ch15-05-interior-mutability.html>
  = note: `#[deny(invalid_reference_casting)]` on by default
```

A little harder, and only Miri notices:

```rust
fn touch(counter: &u32) {
    let counter = &raw const *counter as *mut u32;
    unsafe { *counter += 1 }; // a shared reference promised: nobody writes
}

fn main() {
    let opened = 0;
    touch(&opened);
    println!("{opened}");
}
```

```text
error: Undefined Behavior: attempting a write access using <522> at alloc1[0x0], but that tag only grants SharedReadOnly permission for this location
 --> src/main.rs:3:14
  |
3 |     unsafe { *counter += 1 }; // a shared reference promised: nobody writes
  |              ^^^^^^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of an access at alloc1[0x0..0x4]
help: <522> was created by a SharedReadOnly retag at offsets [0x0..0x4]
 --> src/main.rs:2:19
  |
2 |     let counter = &raw const *counter as *mut u32;
  |                   ^^^^^^^^^^^^^^^^^^^
```

There is one lawful way, `UnsafeCell<T>`, as in the [overview](overview.en.md). It tells the compiler: "the data behind this `&` may change, do not keep them in a register". `Cell`, `RefCell`, `Mutex` and atomics are built on it.

`UnsafeCell` allows a write but does not cancel the rules about `&mut`: two live `&mut` to the contents are still UB. So `Cell` never gives references inside.

## When to use

| Needed | Means |
|---|---|
| change a number behind `&` | `Cell<T>` |
| change a structure behind `&`, a check at run time | `RefCell<T>` |
| fill once | `OnceCell<T>` |
| threads | `Mutex`, atomics |
| your own logic of access | `UnsafeCell<T>` |

**Does not fit:** `UnsafeCell` to "silence" the compiler. If you cannot explain why there will not be two `&mut`, take `RefCell`.

## Try it yourself

<details>
<summary>In `stale` replace the write with a read `println!("{}", unsafe { *pointer })`.</summary>


It is UB too: someone else's read ends the exclusive access.


</details>

<details>
<summary>Why does `Cell<T>` require `T: Copy` for `get`?</summary>


To give a copy. A reference inside cannot be given.


</details>

## Beginner mistakes

- ❌ "The pointer is raw, so there are no rules" → ✅ the reference next to it breaks the rules.
- ❌ `&*p as *const T as *mut T` → ✅ `UnsafeCell`.
- ❌ Alternating a `&mut` and the original pointer → ✅ one after the other.
- ❌ Thinking that Miri nitpicks → ✅ the next version of the compiler makes use of this.

## Summary

- `&mut` is the only one, `&` does not change, and the compiler builds code on it.
- Using the original pointer ends the life of a reference.
- A change behind `&` goes only through `UnsafeCell`.

**Next:** what if several threads write behind a shared reference? See [module 06](../06-atomics/overview.en.md).

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Atomics](../06-atomics/overview.en.md)
- [Smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md)

## Sources

- [std::cell::UnsafeCell](https://doc.rust-lang.org/std/cell/struct.UnsafeCell.html)
- [Rustonomicon: Aliasing](https://doc.rust-lang.org/nomicon/aliasing.html)
- [Miri](https://github.com/rust-lang/miri)
