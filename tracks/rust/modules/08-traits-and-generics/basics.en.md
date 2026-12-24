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
updated: 2026-12-24
---

# 08 · Traits and generics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The structs and enums from [module 03](../03-structs-enums-and-patterns/basics.en.md) describe data while a function often has to work with any type that can do the needed thing. In [module 04](../04-collections-and-strings/basics.en.md) `Vec<T>` was already generic. The module shows traits (common behavior), generic functions and types, bounds and `derive`. By the end of the module the reader can:

- declare a trait with a default implementation and implement it for types;
- write generic functions and structs with bounds `T: Trait`;
- choose the way to write bounds: `impl Trait`, `where`;
- derive standard traits through `#[derive]` and tell static from dynamic dispatch.

## The model: a contract and interchangeable performers

A **trait** is a contract: a set of methods a type must provide. An analogy: a job description; whoever fulfills it can take the position. The implementation is written separately: `impl Shape for Square`. A **generic** is a function or type with a type parameter (`fn largest<T>`); a **bound** is a condition on the parameter: `T: PartialOrd` means "only types that can be compared". The compiler checks bounds inside the generic function and not at the call. Generic code is generated for each type separately (**monomorphization**) and runs without overhead. When types are not known in advance a **trait object** `dyn Trait` is used: the call goes through a table.

```mermaid
flowchart LR
  T["trait Shape: area()"]
  T --> S["impl Shape for Square"]
  T --> C["impl Shape for Circle"]
  G["fn total&lt;T: Shape&gt;"] -->|"static: one copy per type"| T
  D["Vec&lt;Box&lt;dyn Shape&gt;&gt;"] -->|"dynamic: vtable"| T
```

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

## A scenario: static and dynamic dispatch

One trait can be used in two ways. A generic function `T: Shape` works with one type per call and is faster. A trait object `Box<dyn Shape>` lets different types lie in one vector but calls a method through a table.

```rust
use std::fmt::Display;

trait Shape {
    fn area(&self) -> f64;
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 { self.0 * self.0 }
}
impl Shape for Circle {
    fn area(&self) -> f64 { std::f64::consts::PI * self.0 * self.0 }
}

// Static dispatch: the compiler generates a copy of `total_static` per type.
fn total_static<T: Shape>(items: &[T]) -> f64 {
    items.iter().map(|s| s.area()).sum()
}

// Dynamic dispatch: one function, a call through a vtable.
fn total_dyn(items: &[Box<dyn Shape>]) -> f64 {
    items.iter().map(|s| s.area()).sum()
}

fn label(x: impl Display) -> String {
    format!("[{x}]")
}

fn main() {
    println!("{:.2}", total_static(&[Square(1.0), Square(2.0)]));
    // total_static(&[Square(1.0), Circle(1.0)]) would not compile: one T per call

    let mixed: Vec<Box<dyn Shape>> = vec![Box::new(Square(2.0)), Box::new(Circle(1.0))];
    println!("{:.2}", total_dyn(&mixed));

    println!("{} {}", label(7), label("seven"));
    println!(
        "{} {}",
        size_of::<&dyn Shape>(),
        size_of::<&Square>()
    );
}
```

```text
5.00
7.14
[7] [seven]
16 8
```

### Walkthrough

- `total_static<T: Shape>` is compiled separately for each type (monomorphization): the call is inlined and fast but one call serves one type `T` so a mixed array `[Square, Circle]` does not compile.
- `Vec<Box<dyn Shape>>` holds values of different types behind pointers. The `area` call goes through a virtual method table (vtable): slightly slower but the types are chosen at run time. The area is `4.00 + 3.14 = 7.14`.
- A reference to a trait object `&dyn Shape` is a "fat" pointer of two words: the address of the value and the address of the table (16 bytes) while an ordinary reference `&Square` is 8 (the output `16 8`).
- `impl Display` in a parameter is a short form of a generic: both a number and a string fit.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| common behavior of different types | a trait | copying methods |
| a function works with any suitable type | a generic `T: Trait` or `impl Trait` | `dyn Trait` (slower) |
| different types in one collection | `Vec<Box<dyn Trait>>` | an enum if the set of types is closed |
| a closed set of variants is known | an `enum` ([module 03](../03-structs-enums-and-patterns/basics.en.md)) | trait objects |
| comparison, printing, copying, a default value | `#[derive(...)]` | a manual implementation (if no special behavior is needed) |

Comparison with analogues: Rust traits are similar to interfaces in [C#](../../../csharp/modules/05-interfaces-structs-records/overview.en.md) and [Go](../../../golang/modules/04-interfaces/basics.en.md) but are implemented explicitly (`impl Trait for Type`), can have default implementations and are also used as generic bounds. Rust generics are monomorphized like C++ templates and not erased as in Java. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why does `total_static(&[Square(1.0), Circle(1.0)])` not compile while `total_dyn` with `Vec<Box<dyn Shape>>` works?
2. What do `size_of::<&dyn Shape>()` and `size_of::<&Square>()` print on a 64-bit platform?
3. What does the compiler report for `fn largest<T>(a: T, b: T) -> T { if a > b { a } else { b } }`?

<details>
<summary>Answers</summary>

1. `total_static` has one type parameter `T` per call and the array holds two different types; `Vec<Box<dyn Shape>>` holds pointers to values of any types that implement `Shape` and the method is chosen at run time.
2. `16` and `8`: a reference to a trait object holds two pointers (to the data and to the vtable) and an ordinary reference holds one.
3. The error `E0369: binary operation > cannot be applied to type T` with a suggestion to restrict the parameter `T: PartialOrd`: without a bound the compiler does not know the values can be compared.

</details>

## Summary

- A trait is a set of methods that a type implements explicitly; default methods remove repetition.
- Generics accept bounds (`T: PartialOrd`); a missing bound is found by the compiler inside the function and not at the call.
- Bounds are written in angle brackets, in `where` or as `impl Trait` (in a parameter a shortcut of a generic and in a return value "some type with the trait").
- `#[derive(Debug, Clone, PartialEq, PartialOrd, Default, ...)]` generates standard implementations; field order determines comparison.
- Generics are monomorphized (fast but one type per call) and `dyn Trait` calls through a vtable and allows different types in one collection.

**Next:** how the compiler understands how long references live in generic code — lifetimes — in [module 09](../09-lifetimes/basics.en.md).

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
