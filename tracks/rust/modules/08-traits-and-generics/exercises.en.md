---
title: "Exercises: 08 · Traits and generics"
lang: en
track: rust
kind: module
doc: exercises
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 08 · Traits and generics

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Generic statistics

**Task:** a function returns the smallest and largest elements of a slice.

**Expected result:** `Some((1, 9))` and `None`.

<details><summary>Hint</summary>

`T: Ord + Copy`.

</details>

<details><summary>Solution</summary>

```rust
fn min_max<T: Ord + Copy>(items: &[T]) -> Option<(T, T)> {
    Some((*items.iter().min()?, *items.iter().max()?))
}

fn main() {
    println!("{:?} {:?}", min_max(&[4, 1, 9]), min_max::<u8>(&[]));
}
```

```text
Some((1, 9)) None
```

</details>

## 2. Custom ordering

**Task:** higher-priority tasks must come first.

**Expected result:** `["b", "a"]`.

<details><summary>Hint</summary>

Implement `Ord` and `PartialOrd`.

</details>

<details><summary>Solution</summary>

```rust
use std::cmp::Ordering;

#[derive(PartialEq, Eq)]
struct Task {
    priority: u8,
    name: &'static str,
}

impl Ord for Task {
    fn cmp(&self, other: &Self) -> Ordering {
        other
            .priority
            .cmp(&self.priority)
            .then_with(|| self.name.cmp(other.name))
    }
}

impl PartialOrd for Task {
    fn partial_cmp(&self, other: &Self) -> Option<Ordering> {
        Some(self.cmp(other))
    }
}

fn main() {
    let mut tasks = vec![
        Task {
            priority: 1,
            name: "a",
        },
        Task {
            priority: 5,
            name: "b",
        },
    ];
    tasks.sort();
    println!("{:?}", tasks.iter().map(|t| t.name).collect::<Vec<_>>());
}
```

```text
["b", "a"]
```

</details>

## 3. Plugins

**Task:** apply a list of differently typed transformations to a number.

**Expected result:** `11`.

<details><summary>Hint</summary>

`Vec<Box<dyn Transform>>` and `fold`.

</details>

<details><summary>Solution</summary>

```rust
trait Transform {
    fn apply(&self, x: i32) -> i32;
}

struct Add(i32);
struct Double;

impl Transform for Add {
    fn apply(&self, x: i32) -> i32 {
        x + self.0
    }
}

impl Transform for Double {
    fn apply(&self, x: i32) -> i32 {
        x * 2
    }
}

fn main() {
    let steps: Vec<Box<dyn Transform>> = vec![Box::new(Add(3)), Box::new(Double), Box::new(Add(1))];
    println!("{}", steps.iter().fold(2, |acc, s| s.apply(acc)));
}
```

```text
11
```

</details>
