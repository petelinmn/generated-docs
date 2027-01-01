---
title: "03 · Safe abstractions: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Safe abstractions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## Drop is not promised

`mem::forget` is a safe function, and a cycle of `Rc` does not call `Drop` either:

```rust
struct Guard<'a>(&'a mut Vec<u32>);

impl Drop for Guard<'_> {
    fn drop(&mut self) {
        println!("the guard tidies up");
    }
}

fn main() {
    let mut prices = vec![450];
    std::mem::forget(Guard(&mut prices)); // safe code: drop is not guaranteed
    println!("{prices:?}, but the guard said nothing");
}
```

```text
[450], but the guard said nothing
```

So safety **must not** be built on a guard having worked. In 2015 `thread::scoped` was removed because of this: the guard waited for a thread in `Drop`, and it could be forgotten. The present `thread::scope` takes a closure and waits itself.

The rule: `Drop` may free resources, but if it is skipped, there must be a leak and not UB.

## Zero-sized types

```rust
struct Marker;

fn main() {
    let mut list = Vec::new();
    for _ in 0..1000 {
        list.push(Marker);
    }
    println!("{} elements, capacity is unlimited: {}", list.len(), list.capacity() == usize::MAX);
    println!("the elements take {} bytes", size_of_val(list.as_slice()));
}
```

```text
1000 elements, capacity is unlimited: true
the elements take 0 bytes
```

An allocator must not be asked for zero bytes, it is UB. `Vec` allocates nothing for such types and only counts. Our `List` refuses in `new`. A full implementation keeps `dangling` and a capacity of `usize::MAX`.

## Variance

Can a `List<&'static str>` be passed where a `List<&'a str>` is expected? With `NonNull<T>` yes: it is **covariant**. With `*mut T` no.

| Field | Variance in `T` | When |
|---|---|---|
| `NonNull<T>`, `*const T`, `Box<T>` | covariant | we own or only read |
| `*mut T`, `&mut T`, `Cell<T>` | invariant | we change through a shared reference |
| `PhantomData<fn(T)>` | contravariant | we only accept |

If a type changes `T` through `&self`, covariance is wrong: a reference that lives less than needed would be put through it. Then `PhantomData<Cell<T>>` is added.

## Checking

| Means | What it catches |
|---|---|
| Miri on tests | UB on the paths taken |
| `proptest` against `Vec` | a difference in behaviour: random operations on both |
| an element type with a `panic!` in `Clone` and `Drop` | panic safety |
| a counter of `Drop` | leaks and double destruction |
| `cargo careful` | checks of the standard library |
| loom | the order in threads, [module 06](../06-atomics/overview.en.md) |

## Gotchas

- **A check through `debug_assert!`** in a safe function disappears in release: a safe call gives UB.
- **An `unsafe trait`** is needed when `unsafe` code relies on someone else's implementation. `Ord` is safe, and one must not rely on its honesty.
- **`#[derive(Clone)]`** of a type with a pointer copies the pointer: two owners.
- **`Drop` of a generic type** requires `T` to live longer: the standard `Vec` gets around it with the nightly attribute `may_dangle`.
- **A macro** with `unsafe` inside lets the caller write `unsafe` actions without the word `unsafe`.

## Interview questions

<details>
<summary>What does "the wrapper is sound" mean?</summary>


No safe code causes UB through it.


</details>

<details>
<summary>Why is the module checked and not the `unsafe` block?</summary>


Any line that sees the private fields can break the invariant.


</details>

<details>
<summary>Where should foreign closures be called?</summary>


Where the invariant holds.


</details>

<details>
<summary>Why is `Vec::set_len` `unsafe`?</summary>


It promises that the elements are initialised.


</details>

<details>
<summary>Can one count on `Drop`?</summary>


For cleaning yes, for safety no.


</details>

<details>
<summary>Why `PhantomData<&'a T>`?</summary>


To tie a type without references to a lifetime.


</details>

<details>
<summary>When is `unsafe impl Send` right?</summary>


When ownership is unique or access is protected, and `T: Send`.


</details>

<details>
<summary>How does a `Vec` of `()` work?</summary>


Memory is not allocated, only the length grows.


</details>

<details>
<summary>Why the order "destroy the elements, then the memory"?</summary>


Destructors need live data.


</details>

<details>
<summary>How does an `unsafe fn` differ from a function with `unsafe` inside?</summary>


The first shifts the conditions to the caller, the second meets them itself.


</details>

## Code review checklist

- The invariant is written at the type.
- The fields are private, and no functions go around it.
- Every call of foreign code is checked for a panic.
- `Send` and `Sync` have conditions and an explanation.
- `Drop` does not use a `Layout` computed in another way.
- There are tests under Miri and a test with a panic.

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Allocators](../07-allocators/overview.en.md)
- [Concurrency in Rust](../../../rust/modules/12-concurrency/overview.en.md)

## Sources

- [Rustonomicon: Leaking](https://doc.rust-lang.org/nomicon/leaking.html)
- [Rustonomicon: Subtyping and variance](https://doc.rust-lang.org/nomicon/subtyping.html)
- [Unsafe Code Guidelines: glossary](https://rust-lang.github.io/unsafe-code-guidelines/glossary.html)
