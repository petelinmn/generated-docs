---
title: "10 · Closures and iterators: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 10 · Closures and iterators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Internals, reference and pitfalls.

## A closure is a struct

The compiler creates an anonymous type for each closure, with fields for the captures.

```rust
fn size<T>(_: &T) -> usize {
    size_of::<T>()
}

fn main() {
    let a: u64 = 1;
    let b: u64 = 2;
    let nothing = || 0;
    let by_ref = || a + b; // two references
    let by_value = move || a + b; // two u64 values
    println!("{} {} {}", size(&nothing), size(&by_ref), size(&by_value));

    let chain = (0..10).map(|x| x + 1).filter(|x| *x > 2);
    println!("{}", size(&chain));
}
```

```text
0 16 16
8
```

That is why two closures have different types, and an adapter chain is nested structs with no heap allocation, which the optimizer usually turns into a plain loop.

> ⚠️ Check: The compilation into a plain loop was not measured here.

## Capturing fields

```rust
struct Job {
    name: String,
    runs: u32,
}

fn main() {
    let mut job = Job {
        name: "build".into(),
        runs: 0,
    };
    let mut tick = || job.runs += 1; // captures only the field
    println!("{}", job.name); // so this is allowed
    tick();
    println!("{}", job.runs);
}
```

```text
build
1
```

Since edition 2021 a closure captures individual fields rather than the whole struct.

## Method reference

| Group | Methods |
|---|---|
| Transforming | `map`, `filter`, `filter_map`, `flat_map`, `flatten`, `scan`, `inspect` |
| Bounding | `take`, `skip`, `take_while`, `skip_while`, `map_while`, `step_by` |
| Combining | `chain`, `zip`, `enumerate`, `peekable`, `cycle`, `rev` |
| Folding | `fold`, `try_fold`, `reduce`, `sum`, `product`, `count` |
| Searching | `find`, `find_map`, `position`, `any`, `all`, `nth`, `last` |
| Extremes | `max`, `min`, `max_by_key`, `min_by` |
| Collecting | `collect`, `partition`, `unzip`, `for_each` |

## Pitfalls

- `take_while` consumes the first failing element: used through `by_ref`, it is lost.
- `zip` stops at the shorter side.
- On ties `max_by_key` returns the last, `min_by_key` the first.
- `rev` requires a `DoubleEndedIterator`.
- `size_hint` is only an allocation hint, not a guarantee.
- The iterator trait does not promise `None` stays `None`; `fuse` does.
- A collection cannot be modified while it is being iterated: the borrow checker forbids it.

> ⚠️ Check: These points come from the `Iterator` trait documentation; they were not run here.

## Interview questions

<details><summary>1. How does a closure differ from a function?</summary>

It captures its environment.

→ [basics](basics.en.md#closures)

</details>

<details><summary>2. What is laziness?</summary>

Work happens only on consumption.

→ [basics](basics.en.md#laziness)

</details>

<details><summary>3. Who picks `collect`'s result type?</summary>

The caller, by annotation.

→ [basics](basics.en.md#collect)

</details>

<details><summary>4. What does `FnMut` require?</summary>

Mutable access to the closure.

→ [advanced](advanced.en.md#fn-fnmut-fnonce)

</details>

<details><summary>5. Does `move` make a closure `FnOnce`?</summary>

No.

→ [advanced](advanced.en.md#returning-and-storing)

</details>

<details><summary>6. Why `Box<dyn Fn>` for different closures?</summary>

Their types differ.

→ [advanced](advanced.en.md#returning-and-storing)

</details>

<details><summary>7. What to implement for an iterator?</summary>

`next` and `Item`.

→ [advanced](advanced.en.md#a-custom-iterator)

</details>

<details><summary>8. What size is a non-capturing closure?</summary>

Zero.

→ [expert](expert.en.md#a-closure-is-a-struct)

</details>

<details><summary>9. What is captured when a field is used?</summary>

Only the field.

→ [expert](expert.en.md#capturing-fields)

</details>

<details><summary>10. Where does `zip` stop?</summary>

At the shorter input.

→ [expert](expert.en.md#pitfalls)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [LINQ](../../../csharp/modules/07-linq/overview.en.md)
- [Python iterators and generators](../../../python/modules/07-iterators-and-generators/overview.en.md)

## Sources

- [The Book: closures and iterators](https://doc.rust-lang.org/book/ch13-00-functional-features.html)
- [Reference: closure types](https://doc.rust-lang.org/reference/types/closure.html)
- [std::iter](https://doc.rust-lang.org/std/iter/)
- [Iterator trait](https://doc.rust-lang.org/std/iter/trait.Iterator.html)
- [Edition Guide: disjoint capture](https://doc.rust-lang.org/edition-guide/rust-2021/disjoint-capture-in-closures.html)
