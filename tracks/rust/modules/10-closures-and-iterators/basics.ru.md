---
title: "10 · Замыкания и итераторы: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 10 · Замыкания и итераторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Замыкания и цепочки итераторов.

## Замыкания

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

Типы параметров выводятся из первого использования и дальше фиксированы:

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

## Цепочки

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

`iter()` даёт `&T`, `iter_mut()` — `&mut T`, `into_iter()` у `Vec` — `T`.

## Ленивость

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

Элементы идут по цепочке по одному, и `find` остановил обход после второго. Без потребителя не происходит ничего:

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)

## Источники

- [The Book: closures and iterators](https://doc.rust-lang.org/book/ch13-00-functional-features.html)
- [Reference: closure types](https://doc.rust-lang.org/reference/types/closure.html)
- [std::iter](https://doc.rust-lang.org/std/iter/)
- [Iterator trait](https://doc.rust-lang.org/std/iter/trait.Iterator.html)
- [Edition Guide: disjoint capture](https://doc.rust-lang.org/edition-guide/rust-2021/disjoint-capture-in-closures.html)
