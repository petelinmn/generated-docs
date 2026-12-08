---
title: "11 · Smart pointers: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 11 · Smart pointers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reference, internals and pitfalls.

## Type reference

| Type | Owners | Mutation | Threads |
|---|---|---|---|
| `Box<T>` | one | through `&mut` | if `T: Send` / `Sync` |
| `Rc<T>` | many | none | no |
| `Arc<T>` | many | none | if `T: Send + Sync` |
| `Cell<T>` | one | `set`, `replace` | cannot be shared |
| `RefCell<T>` | one | `borrow_mut`, checked at run time | cannot be shared |
| `Mutex<T>` | one | `lock` | yes |
| `RwLock<T>` | one | `read`, `write` | yes |
| `OnceCell<T>` / `OnceLock<T>` | one | written once | no / yes |
| `LazyCell<T>` / `LazyLock<T>` | one | initialized on first access | no / yes |
| `Cow<'a, T>` | borrows or owns | `to_mut` | as `T` |

A `Cell` or `RefCell` can be moved to another thread, but cannot be shared between threads by reference: they are not `Sync`.

## Lazy initialization

```rust
use std::cell::OnceCell;
use std::sync::LazyLock;

static TABLE: LazyLock<Vec<u32>> = LazyLock::new(|| {
    println!("building the table");
    (1..=5).map(|x| x * x).collect()
});

fn main() {
    println!("start");
    println!("{}", TABLE[2]);
    println!("{}", TABLE[4]);

    let cell = OnceCell::new();
    println!("{:?}", cell.get_or_init(|| 1));
    println!("{:?}", cell.set(2)); // already filled
}
```

```text
start
building the table
9
25
1
Err(2)
```

## Sizes in memory

```rust
use std::cell::{Cell, RefCell};
use std::fmt::Debug;
use std::rc::Rc;

fn main() {
    println!("Box<u64>        {}", size_of::<Box<u64>>());
    println!("Option<Box<u64>> {}", size_of::<Option<Box<u64>>>());
    println!("Box<[u8]>       {}", size_of::<Box<[u8]>>());
    println!("Box<dyn Debug>  {}", size_of::<Box<dyn Debug>>());
    println!("Rc<u64>         {}", size_of::<Rc<u64>>());
    println!("Cell<u64>       {}", size_of::<Cell<u64>>());
    println!("RefCell<u64>    {}", size_of::<RefCell<u64>>());
}
```

```text
Box<u64>        8
Option<Box<u64>> 8
Box<[u8]>       16
Box<dyn Debug>  16
Rc<u64>         8
Cell<u64>       8
RefCell<u64>    16
```

`Option<Box<T>>` costs no extra space: a `Box` is never null, so the null pointer means `None`. A pointer to a slice or a trait object is "fat": the address comes with a length or a method table. `Rc` and `Arc` keep their counters on the heap next to the value.

## Pitfalls

- `Rc<RefCell<T>>` everywhere suggests the ownership model was not thought through; indices into a `Vec` often help.
- A `RefCell` panic shows up on a rare execution path, not at compile time.
- A temporary `borrow()` in a `match` scrutinee lives until the `match` ends.
- `Arc` makes the counter atomic, not the value.
- `mem::forget` and cycles skip `Drop`: do not treat dropping as a safety guarantee.
- `Drop` cannot return an error: call an explicit method to flush buffers.
- A panic inside `Drop` during unwinding aborts the process.
- `Deref` on an ordinary struct hides where a method came from.

> ⚠️ Check: These points come from the standard library documentation and the Reference; they were not run here.

## Interview questions

<details><summary>1. Why `Box` in a recursive type?</summary>

It gives the field a known size.

→ [basics](basics.en.md#box)

</details>

<details><summary>2. What does `Rc::clone` do?</summary>

Increments the counter without copying the value.

→ [basics](basics.en.md#rc)

</details>

<details><summary>3. What is interior mutability?</summary>

Mutation through a shared reference.

→ [basics](basics.en.md#refcell)

</details>

<details><summary>4. What do two `borrow_mut` calls cause?</summary>

A panic.

→ [basics](basics.en.md#the-price-a-panic)

</details>

<details><summary>5. In what order are variables dropped?</summary>

Reverse of declaration.

→ [advanced](advanced.en.md#drop)

</details>

<details><summary>6. What does `Weak::upgrade` return?</summary>

`Option<Rc<T>>`.

→ [advanced](advanced.en.md#weak-and-cycles)

</details>

<details><summary>7. How does `Arc` differ from `Rc`?</summary>

Its counter is atomic.

→ [advanced](advanced.en.md#arc-and-threads)

</details>

<details><summary>8. When does `Cow` clone?</summary>

On the first modification of borrowed data.

→ [advanced](advanced.en.md#cow)

</details>

<details><summary>9. How does `Cell` differ from `RefCell`?</summary>

It hands out no references to the inside.

→ [expert](expert.en.md#type-reference)

</details>

<details><summary>10. Why is `Option<Box<T>>` no bigger than `Box<T>`?</summary>

`None` is encoded as null.

→ [expert](expert.en.md#sizes-in-memory)

</details>

<details><summary>11. Is `Drop` guaranteed to run?</summary>

No.

→ [expert](expert.en.md#pitfalls)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [C# memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Go memory and GC](../../../golang/modules/15-memory-and-gc/overview.en.md)

## Sources

- [The Book: smart pointers](https://doc.rust-lang.org/book/ch15-00-smart-pointers.html)
- [std::rc](https://doc.rust-lang.org/std/rc/)
- [std::cell](https://doc.rust-lang.org/std/cell/)
- [std::sync::Arc](https://doc.rust-lang.org/std/sync/struct.Arc.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
