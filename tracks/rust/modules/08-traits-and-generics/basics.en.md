---
title: "08 · Traits and generics: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 08 · Traits and generics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Traits and generics.

## Traits

```rust
trait Shape {
    fn area(&self) -> f64;

    fn name(&self) -> String {
        "shape".to_string() // a default implementation
    }

    fn describe(&self) -> String {
        format!("{} of area {:.1}", self.name(), self.area())
    }
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 {
        self.0 * self.0
    }
}

impl Shape for Circle {
    fn area(&self) -> f64 {
        std::f64::consts::PI * self.0 * self.0
    }

    fn name(&self) -> String {
        "circle".to_string()
    }
}

fn main() {
    println!("{}", Square(2.0).describe());
    println!("{}", Circle(1.0).describe());
}
```

```text
shape of area 4.0
circle of area 3.1
```

## Generics

```rust
fn largest<T: PartialOrd>(items: &[T]) -> Option<&T> {
    let mut best = items.first()?;
    for item in items {
        if item > best {
            best = item;
        }
    }
    Some(best)
}

struct Pair<T> {
    a: T,
    b: T,
}

impl<T: std::fmt::Display + PartialEq> Pair<T> {
    fn show(&self) -> String {
        format!("{} {} same={}", self.a, self.b, self.a == self.b)
    }
}

fn main() {
    println!("{:?}", largest(&[3, 9, 2]));
    println!("{:?}", largest(&["b", "a"]));
    println!("{:?}", largest::<f64>(&[]));
    println!("{}", Pair { a: 'x', b: 'x' }.show());
}
```

```text
Some(9)
Some("b")
None
x x same=true
```

Without a bound the compiler does not know the values can be compared:

```rust
fn largest<T>(a: T, b: T) -> T {
    if a > b { a } else { b }
}

fn main() {
    println!("{}", largest(1, 2));
}
```

```text
error[E0369]: binary operation `>` cannot be applied to type `T`
 --> main.rs:2:10
  |
2 |     if a > b { a } else { b }
  |        - ^ - T
  |        |
  |        T
  |
help: consider restricting type parameter `T` with trait `PartialOrd`
  |
1 | fn largest<T: std::cmp::PartialOrd>(a: T, b: T) -> T {
  |             ++++++++++++++++++++++
```

The error is reported in the function itself, not at a call with an unsuitable type.

## Ways to write bounds

```rust
use std::fmt::{Debug, Display};

fn short(x: impl Display) -> String {
    format!("<{x}>")
}

fn long<T, U>(x: T, y: U) -> String
where
    T: Display + Clone,
    U: Debug,
{
    format!("{} {y:?}", x.clone())
}

// The caller only learns that the result is an iterator.
fn evens(limit: u32) -> impl Iterator<Item = u32> {
    (0..limit).step_by(2)
}

fn main() {
    println!("{} {}", short(5), long("a", vec![1]));
    println!("{:?}", evens(7).collect::<Vec<_>>());
}
```

```text
<5> a [1]
[0, 2, 4, 6]
```

`impl Trait` in a parameter is a short form of a generic; in the return position it means "some concrete type implementing the trait", one per function.

## derive

```rust
use std::collections::BTreeSet;

#[derive(Debug, Clone, Copy, PartialEq, Eq, PartialOrd, Ord, Hash, Default)]
struct Version {
    major: u32,
    minor: u32,
}

fn main() {
    let a = Version { major: 1, minor: 9 };
    let b = Version { major: 2, minor: 0 };
    println!("{} {} {:?}", a < b, a == a, Version::default());
    println!("{:?}", BTreeSet::from([b, a, a]));
    println!("{:#?}", a);
}
```

```text
true true Version { major: 0, minor: 0 }
{Version { major: 1, minor: 9 }, Version { major: 2, minor: 0 }}
Version {
    major: 1,
    minor: 9,
}
```

The derived ordering compares fields in declaration order.

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Structs, enums and patterns](../../modules/03-structs-enums-and-patterns/overview.en.md)
- [Interfaces in Go](../../../golang/modules/04-interfaces/overview.en.md)
- [Generics in Go](../../../golang/modules/08-generics-and-iterators/overview.en.md)
- [C# interfaces and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)

## Sources

- [The Book: generics and traits](https://doc.rust-lang.org/book/ch10-00-generics.html)
- [The Book: trait objects](https://doc.rust-lang.org/book/ch18-02-trait-objects.html)
- [Reference: traits](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: orphan rules](https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules)
- [std::ops](https://doc.rust-lang.org/std/ops/)
- [std::convert](https://doc.rust-lang.org/std/convert/)
