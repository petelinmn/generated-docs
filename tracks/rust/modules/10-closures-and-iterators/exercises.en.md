---
title: "Exercises: 10 · Closures and iterators"
lang: en
track: rust
kind: module
doc: exercises
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 10 · Closures and iterators

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Top words

**Task:** return words longer than three letters, upper-cased, unique and sorted.

**Expected result:** `["BORROW", "RUST"]`.

<details><summary>Hint</summary>

Collect into a `BTreeSet`.

</details>

<details><summary>Solution</summary>

```rust
use std::collections::BTreeSet;

fn main() {
    let text = "rust has a borrow and rust has no gc";
    let words: BTreeSet<String> = text
        .split(' ')
        .filter(|w| w.len() > 3)
        .map(str::to_uppercase)
        .collect();
    println!("{:?}", words.into_iter().collect::<Vec<_>>());
}
```

```text
["BORROW", "RUST"]
```

</details>

## 2. Function composition

**Task:** write `compose` applying two functions in turn.

**Expected result:** `12`.

<details><summary>Hint</summary>

Three type parameters and `impl Fn`.

</details>

<details><summary>Solution</summary>

```rust
fn compose<A, B, C>(f: impl Fn(A) -> B, g: impl Fn(B) -> C) -> impl Fn(A) -> C {
    move |x| g(f(x))
}

fn main() {
    let add_then_double = compose(|x: i32| x + 1, |x| x * 2);
    println!("{}", add_then_double(5));
}
```

```text
12
```

</details>

## 3. Adjacent pairs

**Task:** write an iterator over adjacent pairs of a slice.

**Expected result:** `[(1, 2), (2, 3)]`.

<details><summary>Hint</summary>

A struct holding a slice; `get(0)?` and `get(1)?`.

</details>

<details><summary>Solution</summary>

```rust
struct Pairs<'a>(&'a [i32]);

impl Iterator for Pairs<'_> {
    type Item = (i32, i32);

    fn next(&mut self) -> Option<(i32, i32)> {
        let pair = (*self.0.first()?, *self.0.get(1)?);
        self.0 = &self.0[1..];
        Some(pair)
    }
}

fn main() {
    println!("{:?}", Pairs(&[1, 2, 3]).collect::<Vec<_>>());
}
```

```text
[(1, 2), (2, 3)]
```

</details>
