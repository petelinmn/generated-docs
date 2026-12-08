---
title: "02 · Ownership and borrowing: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 02 · Ownership and borrowing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The full rules and the subtleties.

## The rules at a glance

| Action | What happens to the source |
|---|---|
| `let b = a;` (not `Copy`) | moved |
| `let b = a;` (`Copy`) | stays |
| `&a` | shared borrow: readable, not modifiable |
| `&mut a` | exclusive borrow: accessible only through the reference |
| `a.clone()` | stays, a copy is made |
| return from a function | moved to the caller |

A shared reference `&T` is `Copy`; `&mut T` moves. A "mutable" reference is more precisely an exclusive one: some types allow mutation through `&T` too (interior mutability: `Cell`, `RefCell`, `Mutex`).

## Reborrows and two-phase borrows

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    v.push(v.len()); // allowed: len() finishes before the mutable borrow is used
    println!("{v:?}");

    let mut n = 5;
    let r = &mut n;
    let again = &mut *r; // a reborrow: r is frozen while `again` is used
    *again += 1;
    *r += 1;
    println!("{n}");
}
```

```text
[1, 2, 3, 3]
7
```

When you pass a `&mut` to a function the compiler reborrows it, so the original reference remains usable afterwards.

## What the model guarantees

- No use-after-free or double free in safe code.
- No data races: exclusive and shared access never overlap.
- Leaks are **not** ruled out: `mem::forget`, `Rc` cycles and `Box::leak` are safe.
- Deadlocks and logic errors are **not** ruled out.
- Drop order: variables in reverse declaration order, struct fields in declaration order.
- `drop(value)` is an ordinary function that takes ownership.
- A type cannot be both `Copy` and `Drop`.

> ⚠️ Check: Field drop order and the `Copy` plus `Drop` ban were not run here.

## Interview questions

<details><summary>1. What does assigning a `String` do?</summary>

Moves ownership.

→ [basics](basics.en.md#moves-and-copies)

</details>

<details><summary>2. When is a value freed?</summary>

When its owner goes out of scope.

→ [basics](basics.en.md#dropping)

</details>

<details><summary>3. How many `&mut` at once?</summary>

One, with no `&` alongside.

→ [basics](basics.en.md#reference-rules)

</details>

<details><summary>4. Why not `push` while holding an element reference?</summary>

The vector may reallocate.

→ [basics](basics.en.md#reference-rules)

</details>

<details><summary>5. What does a slice hold?</summary>

An address and a length.

→ [basics](basics.en.md#slices)

</details>

<details><summary>6. How to get two `&mut` into an array?</summary>

`split_at_mut`.

→ [advanced](advanced.en.md#two-parts-of-one-value)

</details>

<details><summary>7. What does `Option::take` do?</summary>

Takes the value, leaving `None`.

→ [advanced](advanced.en.md#taking-a-value-out-of-a-reference)

</details>

<details><summary>8. Can a struct be used after moving a field out?</summary>

Other fields yes, the whole no.

→ [advanced](advanced.en.md#partial-moves)

</details>

<details><summary>9. Is `&mut T` `Copy`?</summary>

No.

→ [expert](expert.en.md#the-rules-at-a-glance)

</details>

<details><summary>10. Does Rust guarantee no leaks?</summary>

No.

→ [expert](expert.en.md#what-the-model-guarantees)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Basics and Cargo](../../modules/01-basics-and-cargo/overview.en.md)
- [Go slices and shared memory](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- [Memory and GC in .NET](../../../csharp/modules/12-memory-and-gc/overview.en.md)

## Sources

- [The Book: ownership](https://doc.rust-lang.org/book/ch04-00-understanding-ownership.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
- [std::marker::Copy](https://doc.rust-lang.org/std/marker/trait.Copy.html)
- [std::mem](https://doc.rust-lang.org/std/mem/index.html)
- [slice::split_at_mut](https://doc.rust-lang.org/std/primitive.slice.html#method.split_at_mut)
- [Rustonomicon: references](https://doc.rust-lang.org/nomicon/references.html)
