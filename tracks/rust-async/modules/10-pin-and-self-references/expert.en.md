---
title: "10 · Pin and self-references: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin and self-references: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## The exact contract

For `T: !Unpin` a pinned value must:

1. not change its address until `drop` is called;
2. not lose its memory (neither freed nor overwritten) until `drop` has run.

The second point is called the drop guarantee. Structures whose address is recorded in a foreign list rely on it: in `drop` they remove themselves from there. `std::mem::forget` of a value in a `Box` is legal: the memory simply stays occupied.

| Operation | Safe | Condition |
|---|---|---|
| `Pin::new(&mut x)` | yes | `T: Unpin` |
| `pin!(x)`, `Box::pin(x)` | yes | — |
| `pin.get_mut()` | yes | `T: Unpin` |
| `pin.set(new)` | yes | the old value is dropped in place |
| `Pin::new_unchecked`, `get_unchecked_mut` | `unsafe` | you keep the contract |

## Your own type with a self-reference

`PhantomPinned` in a field takes `Unpin` away from a type. The reference is stored as a raw pointer and filled in after pinning. This is `unsafe`, and application code almost always has a replacement: store an index instead of a reference, keep the data in an `Arc`, take the crate `ouroboros` or `self_cell`.

## Structural pinning

For each field the type's author decides whether it is pinned together with the struct. Having decided "yes" (`#[pin]`), they promise not to move the field, not to move it in `Drop`, not to hand out a `&mut` to it and to give `Unpin` to the struct only if the field itself is `Unpin`. The macro `pin_project!` checks all this and forbids an ordinary `impl Drop`: `PinnedDrop` replaces it.

## Gotchas

- `Pin<&mut T>` is not `Copy`. A second call of `future.poll(cx)` without `as_mut()` gives "use of moved value".
- `mem::swap` of two pinned `!Unpin` values is impossible in safe code: it needs `&mut T`.
- An `Option<Pin<Box<F>>>` is handily polled through `as_mut()`; an `Option<Pin<&mut F>>` is obtained with `as_pin_mut` of `Pin<&mut Option<F>>`.
- `Pin` has nothing to do with pinning threads to cores or with `GCHandle` in C#.
- A finished future must not be polled: an `async` block panics. `fuse()` makes a repeated poll safe.

## Interview questions

<details>
<summary>Why does `poll` take `Pin<&mut Self>`?</summary>


A future may refer to its own fields, and a move would spoil the references.


</details>

<details>
<summary>May a future be moved before polling?</summary>


Yes, there are no self-references yet.


</details>

<details>
<summary>What is `Unpin`?</summary>


A marker: a move does not harm the value even if it is pinned.


</details>

<details>
<summary>Which types lack `Unpin`?</summary>


`async` blocks and functions, types with `PhantomPinned` and those containing them.


</details>

<details>
<summary>How does `pin!` differ from `Box::pin`?</summary>


The stack or the heap; the former cannot be returned from a function.


</details>

<details>
<summary>Why is `Pin<Box<F>>` `Unpin`?</summary>


The pointer moves, not the value on the heap.


</details>

<details>
<summary>What is a projection?</summary>


Getting a pinned or ordinary reference to a field of a pinned struct.


</details>

<details>
<summary>What is `as_mut()` for?</summary>


To lend the `Pin` for a call and not lose it.


</details>

<details>
<summary>Does `Pin` guarantee that `drop` is called?</summary>


No, but the memory will not be reused until `drop` has run.


</details>

<details>
<summary>How to do without self-references in your own struct?</summary>


Indices, `Arc`, separating the data from the part that refers to it.


</details>

## Code review checklist

- `unsafe` around `Pin` is absent or justified.
- Your own futures are built on `pin-project-lite` or `Pin<Box<…>>`.
- `Pending` is returned only if someone will wake the task.
- No needless `Box::pin` on a hot path.
- A finished future is not polled again.

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [unsafe and FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Lifetimes (Rust)](../../../rust/modules/09-lifetimes/overview.en.md)

## Sources

- [std::pin: the drop guarantee](https://doc.rust-lang.org/std/pin/index.html#subtle-details-and-the-drop-guarantee)
- [PhantomPinned](https://doc.rust-lang.org/std/marker/struct.PhantomPinned.html)
- [self_cell](https://docs.rs/self_cell/latest/self_cell/)
