---
title: "05 · Aliasing and Miri: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Aliasing and Miri: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Stacked Borrows: a stack of permissions

The exact rules are not approved yet; there are two models, and Miri knows both.

In **Stacked Borrows** every byte has a stack of permissions. A new reference puts its own on top. An access through a permission removes everything above it. If the permission is no longer in the stack, it is UB. Hence the words of the report: "that tag does not exist in the borrow stack".

```text
&raw mut price          [pointer]
&mut *pointer           [pointer, unique]
*pointer = 500          [pointer]              unique is removed
*unique += 1            unique is not found → UB
```

| Permission | Who |
|---|---|
| `Unique` | `&mut T`, `Box<T>` |
| `SharedReadWrite` | `*mut T`, `&UnsafeCell<T>` |
| `SharedReadOnly` | `&T`, a `*const T` from `&T` |

## The borders of a permission

A pointer from a reference to one element may walk only over this element:

```rust
fn main() {
    let mut prices = [450, 900];
    let first = &raw mut *(&mut prices[0]); // permission for one element
    unsafe { *first.add(1) = 800 };
    println!("{prices:?}");
}
```

```text
error: Undefined Behavior: attempting a write access using <520> at alloc1[0x4], but that tag does not exist in the borrow stack for this location
 --> src/main.rs:4:14
  |
4 |     unsafe { *first.add(1) = 800 };
  |              ^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of an access at alloc1[0x4..0x8]
help: <520> was created by a SharedReadWrite retag at offsets [0x0..0x4]
 --> src/main.rs:3:17
  |
3 |     let first = &raw mut *(&mut prices[0]); // permission for one element
  |                 ^^^^^^^^^^^^^^^^^^^^^^^^^^
```

```rust
fn main() {
    let mut prices = [450, 900];
    let first = prices.as_mut_ptr(); // permission for the whole array
    unsafe { *first.add(1) = 800 };
    println!("{prices:?}");
}
```

```text
[450, 800]
```

This is the most frequent find of Miri: `&mut v[0] as *mut T` instead of `v.as_mut_ptr()`.

## Tree Borrows

The new model keeps not a stack but a **tree**: who came from whom. It allows more: the borders are specified at an access, and a `&mut` becomes exclusive only at the first write. The same code passes with `-Zmiri-tree-borrows`:

```rust
fn main() {
    let mut prices = [450, 900];
    let first = &raw mut *(&mut prices[0]);
    unsafe { *first.add(1) = 800 };
    println!("{prices:?}");
}
```

```text
[450, 800]
```

What follows:

- Code that passes in Stacked Borrows is, **as a rule**, right in both models.
- An error only in Stacked Borrows is a reason to fix but not to panic.
- An error in Tree Borrows is almost surely a real one.

## What Miri does not see

| Limitation | What to add |
|---|---|
| the path did not run | tests, `proptest` |
| C code and most system calls | AddressSanitizer |
| not all weak orders of atomics | loom |
| dependence on addresses | `-Zmiri-many-seeds` |
| `asm!`, a part of SIMD | ordinary tests |

## Re-entrance

`RefCell` panics if entered twice. Your own wrapper has to answer the same question. In the [exercise](exercises.en.md) the function that computes a value may call `get` itself: there must be no references at this moment.

## Gotchas

- **A `&mut` argument** is protected until the end of the function: ending it earlier is UB even if it is not used any more.
- **A `&T` to a structure with an `UnsafeCell` inside** allows changing only the bytes of the cell; in Stacked and Tree Borrows the border goes by fields.
- **`addr_of!` and `&raw`** do not create references, so they end nothing.
- **`slice::iter_mut` and an index** into the same slice through a pointer: the iterator is a live `&mut`.
- **`static mut`**: every `&mut STATE` ends the former one. In edition 2024 such references are forbidden by the `static_mut_refs` check.

## Interview questions

<details>
<summary>What is aliasing?</summary>


Several ways to one place in memory.


</details>

<details>
<summary>What does the rule of exclusiveness give?</summary>


Values are kept in registers, accesses are reordered and vectorised without checks for overlapping.


</details>

<details>
<summary>What does `UnsafeCell` do?</summary>


Removes the promise of immutability behind `&`. It is the only lawful way.


</details>

<details>
<summary>Does `UnsafeCell` remove the rule for `&mut`?</summary>


No.


</details>

<details>
<summary>Why is `&mut v[0] as *mut _` bad for walking?</summary>


It has a right only to one element.


</details>

<details>
<summary>How do Stacked and Tree Borrows differ?</summary>


A stack of permissions against a tree; the second allows more.


</details>

<details>
<summary>Why does `Cell` not give a `&T`?</summary>


Someone would change the value while the reference is alive.


</details>

<details>
<summary>May one hold a `*mut T` and a `&mut T` to one place?</summary>


Hold yes, use in turns no.


</details>

<details>
<summary>A pointer inside a `Box` after a move?</summary>


It is invalid by the rules though the address is the same.


</details>

<details>
<summary>Miri is silent. Is soundness proved?</summary>


No: only the paths that ran were checked.


</details>

## Code review checklist

- Every `&mut` from a pointer is short.
- All pointers to a block come from one beginning.
- A write behind `&` goes only through `UnsafeCell`.
- No foreign code is called while a `&mut` to the contents is alive.
- Self-referential types do not keep a `Box`.
- Miri is in CI.

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Atomics](../06-atomics/overview.en.md)
- [Smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md)

## Sources

- [Stacked Borrows](https://plv.mpi-sws.org/rustbelt/stacked-borrows/)
- [Tree Borrows](https://perso.crans.org/vanille/treebor/)
- [Unsafe Code Guidelines](https://rust-lang.github.io/unsafe-code-guidelines/)
