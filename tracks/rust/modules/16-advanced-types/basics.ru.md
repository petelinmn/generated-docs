---
title: "16 · Продвинутая система типов: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 16 · Продвинутая система типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Диспетчеризация, ассоциированные типы и newtype.

## Статическая и динамическая диспетчеризация

```rust
trait Shape {
    fn area(&self) -> f64;
    fn name(&self) -> String;

    fn describe(&self) -> String {
        format!("{} {:.1}", self.name(), self.area())
    }
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 {
        self.0 * self.0
    }
    fn name(&self) -> String {
        "square".into()
    }
}

impl Shape for Circle {
    fn area(&self) -> f64 {
        3.14 * self.0 * self.0
    }
    fn name(&self) -> String {
        "circle".into()
    }
}

fn static_dispatch(shape: &impl Shape) -> String {
    shape.describe() // a separate copy is compiled for each type
}

fn main() {
    let shapes: Vec<Box<dyn Shape>> = vec![Box::new(Square(2.0)), Box::new(Circle(1.0))];
    for shape in &shapes {
        println!("{}", shape.describe()); // resolved through a table at run time
    }
    println!("{}", static_dispatch(&Square(3.0)));
}
```

```text
square 4.0
circle 3.1
square 9.0
```

`Box<dyn Shape>` — «толстый» указатель: адрес значения и адрес таблицы методов (vtable).

## Ассоциированные типы

```rust
trait Source {
    type Item; // one choice per implementing type

    fn pull(&mut self) -> Option<Self::Item>;
}

struct Countdown(u32);

impl Source for Countdown {
    type Item = u32;

    fn pull(&mut self) -> Option<u32> {
        self.0 = self.0.checked_sub(1)?;
        Some(self.0)
    }
}

fn drain<S: Source>(mut source: S) -> Vec<S::Item> {
    std::iter::from_fn(|| source.pull()).collect()
}

fn main() {
    println!("{:?}", drain(Countdown(3)));
    let boxed: Box<dyn Source<Item = u32>> = Box::new(Countdown(1));
    let mut boxed = boxed;
    println!("{:?} {:?}", boxed.pull(), boxed.pull());
}
```

```text
[2, 1, 0]
Some(0) None
```

Для типа может быть только одна реализация `Source`, поэтому `S::Item` определён однозначно. Параметр `trait Source<T>` разрешил бы несколько реализаций.

## Newtype

```rust
use std::fmt;

#[derive(Debug, Clone, Copy)]
struct UserId(u64);

#[derive(Debug, Clone, Copy)]
struct OrderId(u64);

struct Csv(Vec<String>); // lets us implement a foreign trait for a foreign type

impl fmt::Display for Csv {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{}", self.0.join(","))
    }
}

fn cancel(user: UserId, order: OrderId) {
    println!("user {} cancels order {}", user.0, order.0);
}

fn main() {
    cancel(UserId(1), OrderId(9));
    println!("{}", Csv(vec!["a".into(), "b".into()]));
    println!("{}", size_of::<UserId>());
}
```

```text
user 1 cancels order 9
a,b
8
```

```rust
struct UserId(u64);
struct OrderId(u64);

fn load(_id: UserId) {}

fn main() {
    load(OrderId(1));
}
```

```text
error[E0308]: mismatched types
 --> main.rs:7:10
  |
7 |     load(OrderId(1));
  |     ---- ^^^^^^^^^^ expected `UserId`, found `OrderId`
  |     |
  |     arguments to this function are incorrect
  |
note: function defined here
 --> main.rs:4:4
  |
4 | fn load(_id: UserId) {}
  |    ^^^^ -----------
```

## Правило сироты

Реализовать трейт можно, только если трейт или тип объявлен в вашем крейте:

```rust
use std::fmt;

impl fmt::Display for Vec<String> {
    fn fmt(&self, _: &mut fmt::Formatter<'_>) -> fmt::Result {
        Ok(())
    }
}

fn main() {}
```

```text
error[E0117]: only traits defined in the current crate can be implemented for types defined outside of the crate
 --> main.rs:3:1
  |
3 | impl fmt::Display for Vec<String> {
  | ^^^^^^^^^^^^^^^^^^^^^^-----------
  |                       |
  |                       `Vec` is not defined in the current crate
  |
  = note: impl doesn't have any local type before any uncovered type parameters
  = note: for more information see https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules
  = note: define and implement a trait or new type instead
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [Интерфейсы, структуры и records в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Коллекции и обобщения в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [The Book: advanced features](https://doc.rust-lang.org/book/ch20-00-advanced-features.html)
- [Reference: traits and dyn compatibility](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: dynamically sized types](https://doc.rust-lang.org/reference/dynamically-sized-types.html)
- [Reference: impl Trait](https://doc.rust-lang.org/reference/types/impl-trait.html)
- [API Guidelines: sealed traits](https://rust-lang.github.io/api-guidelines/future-proofing.html)
- [std::marker::PhantomData](https://doc.rust-lang.org/std/marker/struct.PhantomData.html)
