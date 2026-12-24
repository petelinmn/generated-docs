---
title: "10 · Closures and iterators: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 10 · Closures and iterators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Modules [08](../08-traits-and-generics/basics.en.md) and [09](../09-lifetimes/basics.en.md) gave traits and references; now they are needed to pass behavior. A closure is an anonymous function that remembers its environment. An iterator is a sequence from which values are taken one by one. Together they replace most loops. By the end of the module the reader can:

- write closures and understand what they capture;
- build `filter` / `map` / `collect` pipelines;
- explain why iterators are lazy;
- tell `Fn`, `FnMut`, `FnOnce` apart and use `move`.

## The model: a conveyor belt

A **closure** is a small function with a "backpack": captured variables of the environment. An **iterator** is a conveyor belt: each **adapter** (`map`, `filter`) adds a station and a **consumer** (`collect`, `sum`, `find`) starts the belt. While there is no consumer nothing happens (**laziness**). An element passes all stations one by one and no intermediate collections are created, and `find` stops the belt as soon as the answer is found.

```mermaid
flowchart LR
  S["source: iter()"] --> F["filter"] --> M["map"] --> C["consumer: collect / sum / find"]
  C -.->|"pulls next"| M
  M -.-> F
  F -.-> S
```

## Closures

```rust
fn main() {
    let factor = 3;
    let scale = |x| x * factor; // captures `factor`
    println!("{} {}", scale(2), scale(10));

    let mut names = vec!["bob", "Ann"];
    names.sort_by_key(|n| n.to_lowercase());
    println!("{names:?}");
}
```

```text
6 30
["Ann", "bob"]
```

Parameter types are inferred from the first use and fixed from then on:

```rust
fn main() {
    let identity = |x| x;
    let a = identity(1);
    let b = identity("one");
}
```

```text
error[E0308]: mismatched types
 --> main.rs:4:22
  |
4 |     let b = identity("one");
  |             -------- ^^^^^ expected integer, found `&str`
  |             |
  |             arguments to this function are incorrect
  |
note: expected because the closure was earlier called with an argument of type `{integer}`
 --> main.rs:3:22
  |
3 |     let a = identity(1);
  |             -------- ^ expected because this argument is of type `{integer}`
  |             |
  |             in this closure call
note: closure parameter defined here
 --> main.rs:2:21
  |
2 |     let identity = |x| x;
  |                     ^
```

## Chains

```rust
fn main() {
    let words = ["apple", "fig", "banana", "kiwi"];
    let long: Vec<String> = words
        .iter()
        .filter(|w| w.len() > 3)
        .map(|w| w.to_uppercase())
        .collect();
    println!("{long:?}");

    let total: usize = words.iter().map(|w| w.len()).sum();
    println!("{total} {:?}", words.iter().position(|w| *w == "fig"));
    println!(
        "{} {}",
        words.iter().any(|w| w.starts_with('k')),
        words.iter().all(|w| w.len() > 3)
    );
    println!("{:?}", words.iter().max_by_key(|w| w.len()));
}
```

```text
["APPLE", "BANANA", "KIWI"]
18 Some(1)
true false
Some("banana")
```

`iter()` yields `&T`, `iter_mut()` yields `&mut T`, `into_iter()` on a `Vec` yields `T`.

## Laziness

```rust
fn main() {
    let numbers = [1, 2, 3, 4, 5];
    let result = numbers
        .iter()
        .inspect(|n| print!("take {n}; "))
        .map(|n| n * 10)
        .find(|n| *n >= 20);
    println!("\n{result:?}");
}
```

```text
take 1; take 2; 
Some(20)
```

Elements travel through the chain one at a time, and `find` stopped after the second. Without a consumer nothing happens:

```rust
fn main() {
    let v = vec![1, 2, 3];
    v.iter().map(|x| println!("{x}")); // nothing runs
    println!("done");
}
```

```text
warning: `Iterator::map` call that discard the iterator's values
 --> main.rs:3:14
  |
3 |     v.iter().map(|x| println!("{x}")); // nothing runs
  |              ^^^^-------------------^
  |              |   |
  |              |   this function returns `()`, which is likely not what you wanted
  |              |   called `Iterator::map` with callable that returns `()`
  |              after this call to map, the resulting iterator is `impl Iterator<Item = ()>`, which means the only information carried by the iterator is the number of items
  |
  = note: `Iterator::map`, like many of the methods on `Iterator`, gets executed lazily, meaning that its effects won't be visible until it is iterated
  = note: `#[warn(map_unit_fn)]` (part of `#[warn(unused)]`) on by default
help: you might have meant to use `Iterator::for_each`
  |
3 -     v.iter().map(|x| println!("{x}")); // nothing runs
3 +     v.iter().for_each(|x| println!("{x}")); // nothing runs
  |

warning: unused `Map` that must be used
 --> main.rs:3:5
  |
3 |     v.iter().map(|x| println!("{x}")); // nothing runs
  |     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: iterators are lazy and do nothing unless consumed
  = note: `#[warn(unused_must_use)]` (part of `#[warn(unused)]`) on by default
help: use `let _ = ...` to ignore the resulting value
  |
3 |     let _ = v.iter().map(|x| println!("{x}")); // nothing runs
  |     +++++++

warning: 2 warnings emitted
done
```

## collect

```rust
use std::collections::{BTreeMap, BTreeSet};

fn main() {
    let pairs = [("b", 2), ("a", 1), ("b", 3)];
    let map: BTreeMap<_, _> = pairs.into_iter().collect(); // the last value wins
    let keys: BTreeSet<_> = pairs.iter().map(|p| p.0).collect();
    let text: String = ['h', 'i'].iter().collect();
    let checked: Option<Vec<u8>> = [1u32, 2, 3].iter().map(|n| u8::try_from(*n).ok()).collect();
    println!("{map:?}");
    println!("{keys:?} {text} {checked:?}");
}
```

```text
{"a": 1, "b": 3}
{"a", "b"} hi Some([1, 2, 3])
```

## A scenario: three kinds of closures

A closure implements one of three traits depending on what it does with captured values: `Fn` (only reads), `FnMut` (mutates), `FnOnce` (gives up ownership, callable once).

```rust
fn make_counter() -> impl FnMut() -> u32 {
    let mut count = 0;
    // `move` copies `count` into the closure so it outlives the function.
    move || {
        count += 1;
        count
    }
}

fn call_twice(mut f: impl FnMut() -> u32) -> (u32, u32) {
    (f(), f())
}

fn consume(f: impl FnOnce() -> String) -> String {
    f()
}

fn main() {
    let mut counter = make_counter();
    println!("{} {}", counter(), counter());
    println!("{:?}", call_twice(&mut counter));

    let name = String::from("order-17");
    // Moving `name` out makes the closure FnOnce: it can be called once.
    let once = move || name;
    println!("{}", consume(once));
}
```

```text
1 2
(3, 4)
order-17
```

A second call of an `FnOnce` does not compile:

```rust
fn main() {
    let name = String::from("order-17");
    let once = move || name;
    println!("{}", once());
    println!("{}", once());
}
```

```text
error[E0382]: use of moved value: `once`
 --> main.rs:5:20
  |
4 |     println!("{}", once());
  |                    ------ `once` moved due to this call
5 |     println!("{}", once());
  |                    ^^^^ value used here after move
  |
note: closure cannot be invoked more than once because it moves the variable `name` out of its environment
 --> main.rs:3:24
  |
3 |     let once = move || name;
  |                        ^^^^
note: this value implements `FnOnce`, which causes it to be moved when called
 --> main.rs:4:20
  |
4 |     println!("{}", once());
  |                    ^^^^

For more information about this error, try `rustc --explain E0382`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Walkthrough

- `make_counter` returns a closure that changes `count` so it is `FnMut`. The word `move` carries `count` inside the closure; otherwise it would refer to a local variable that disappears when the function returns.
- The first output line `1 2`: the state is stored in the closure itself. `call_twice(&mut counter)` continues the count: `(3, 4)`.
- `once` returns `name`, that is gives up ownership: it is `FnOnce`. The call `consume(once)` is allowed and the second call `once()` is the error `E0382`: the closure was already moved by the first call.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| transform or filter a collection | an iterator chain | a manual loop with `push` (longer) |
| pass behavior: sort by key, a callback | a closure | a separate function for one-off logic |
| a complex loop with several states and `break` | a plain `for` | a long chain that is hard to read |
| side effects for each element | `for` or `for_each` | `map` without a consumer (will not run) |
| return a closure from a function | `impl Fn…` with `move` or `Box<dyn Fn…>` | a closure that refers to local variables |

Comparison with analogues: Iterator chains are similar to [LINQ](../../../csharp/modules/07-linq/overview.en.md) and [Python iterators](../../../python/modules/07-iterators-and-generators/overview.en.md): the same `map`/`filter`, the same laziness. The Rust difference: a chain compiles to the same code as a manual loop (a zero-cost abstraction) and closures are described by the traits `Fn`/`FnMut`/`FnOnce` which reflect the rights to captured values. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `let mut c = make_counter(); c(); c(); println!("{}", c());` print for the counter from the scenario?
2. Why does `v.iter().map(|x| println!("{x}"));` print nothing and how to fix it?
3. How does `iter()` differ from `into_iter()` for a `Vec<String>`?

<details>
<summary>Answers</summary>

1. `3`: the state `count` is stored in the closure and grows with each call.
2. `map` is an adapter, it is lazy and there is no consumer; the compiler warns `unused Map that must be used`. A consumer is needed: `for_each`, `for` or `collect`.
3. `iter()` yields `&String` and leaves the vector in place; `into_iter()` consumes the vector and yields `String`.

</details>

## Summary

- A closure captures the environment; parameter types are inferred from the first use.
- An iterator is a lazy sequence: adapters (`map`, `filter`) do nothing without a consumer (`collect`, `sum`, `find`).
- `iter()` yields `&T`, `iter_mut()` yields `&mut T`, `into_iter()` yields `T`.
- `collect` builds the result into the needed type: `Vec`, `BTreeMap`, `String`, `Option<Vec<_>>`.
- `Fn` / `FnMut` / `FnOnce` show what a closure does with captured values; `move` carries ownership inside.

**Next:** how to keep values on the heap and share ownership — the smart pointers `Box`, `Rc` and `RefCell` — in [module 11](../11-smart-pointers/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
