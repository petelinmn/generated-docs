---
title: "16 · Advanced type system: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 16 · Advanced type system: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Module 08](../08-traits-and-generics/basics.en.md) showed traits and generics. Subtler questions appear in large programs: when to choose a call at compile time or at run time, how to tie a trait to the result type, how not to mix up two numbers with the same representation. By the end of the module the reader can:

- choose between static and dynamic dispatch;
- declare associated types and tell them from trait parameters;
- wrap values in a `newtype` for type safety and to get around the orphan rule;
- encode a state in a type through `PhantomData`.

## The model: types as passes

Rust types guard not only memory but the order of work. A **newtype** is a wrapper with one field: `UserId(u64)` and `OrderId(u64)` are the same in memory but the compiler will not let them be mixed up, like colored passes. An **associated type** is a trait "slot" that the implementation fills (`type Item`): a type has one implementation and one answer. **State in the type (typestate)**: the pass changes after payment and the doors open only with the right one. All these techniques work at compile time and cost nothing at run time. The **orphan rule** forbids implementing a foreign trait for a foreign type so wrappers are needed for that too.

```mermaid
flowchart LR
  D["Order&lt;Draft&gt;"] -->|"pay(self)"| P["Order&lt;Paid&gt;"]
  P -->|"ship(&self)"| S["shipped"]
  D -.->|"ship: compile error E0599"| X["not allowed"]
```

## Static and dynamic dispatch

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

`Box<dyn Shape>` is a fat pointer: the address of the value and the address of a method table (vtable).

## Associated types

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

A type can have only one `Source` implementation, so `S::Item` is unambiguous. A parameter, `trait Source<T>`, would allow several.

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

## The orphan rule

A trait can be implemented only if the trait or the type is declared in your crate:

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

## A scenario: an order that cannot be shipped unpaid

The state of an order can be encoded in the type. Then an ordering error ("ship before payment") is found by the compiler and not by a test. The technique is called typestate; `PhantomData<State>` holds the state type without data.

```rust
use std::marker::PhantomData;

// Marker types: they carry no data, only the state in the type.
struct Draft;
struct Paid;

struct Order<State> {
    id: u32,
    total_cents: u64,
    _state: PhantomData<State>,
}

impl Order<Draft> {
    fn new(id: u32, total_cents: u64) -> Self {
        Order { id, total_cents, _state: PhantomData }
    }

    // Consumes the draft and returns a paid order: the old value cannot be reused.
    fn pay(self) -> Order<Paid> {
        Order { id: self.id, total_cents: self.total_cents, _state: PhantomData }
    }
}

impl Order<Paid> {
    fn ship(&self) -> String {
        format!("order {} ({} cents) shipped", self.id, self.total_cents)
    }
}

fn main() {
    let draft = Order::new(7, 1999);
    let paid = draft.pay();
    println!("{}", paid.ship());
    println!("{} {}", size_of::<Order<Draft>>(), size_of::<Order<Paid>>());
}
```

```text
order 7 (1999 cents) shipped
16 16
```

Shipping a draft does not compile:

```rust
use std::marker::PhantomData;

struct Draft;
struct Paid;
struct Order<State> {
    _state: PhantomData<State>,
}

impl Order<Paid> {
    fn ship(&self) {}
}

fn main() {
    let draft: Order<Draft> = Order { _state: PhantomData };
    draft.ship();
}
```

```text
error[E0599]: no method named `ship` found for struct `Order<Draft>` in the current scope
  --> main.rs:15:11
   |
 5 | struct Order<State> {
   | ------------------- method `ship` not found for this struct
...
15 |     draft.ship();
   |           ^^^^ method not found in `Order<Draft>`
   |
   = note: the method was found for
           - `Order<Paid>`

For more information about this error, try `rustc --explain E0599`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Walkthrough

- `Draft` and `Paid` are empty marker types. `Order<Draft>` and `Order<Paid>` are different types and each has its own methods (`pay` only for a draft and `ship` only for a paid one).
- `pay(self)` takes ownership ([module 02](../02-ownership-and-borrowing/basics.en.md)): after payment the old `draft` cannot be used and a double payment does not compile.
- `PhantomData<State>` takes no space: both `size_of` values are 16 (`u32` with alignment and `u64`).
- The error `E0599` says the method `ship` exists only for `Order<Paid>`: the compiler hints at the needed state.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| different numbers with one representation (id, money, meters) | a `newtype` | bare `u64`, mixed-up arguments |
| a type has exactly one trait result | an associated type | a trait parameter `Trait<T>` |
| a type has several implementations of one trait | a trait parameter | an associated type |
| the order of operations (draft → payment → shipping) | typestate | an `is_paid` flag and run-time checks |
| a foreign trait for a foreign type | a `newtype` wrapper | a direct implementation (forbidden) |

Comparison with analogues: In [C#](../../../csharp/modules/05-interfaces-structs-records/overview.en.md) safe identifiers are built with a `record struct` and generic constraints through [type parameters](../../../csharp/modules/06-collections-and-generics/overview.en.md) but state in the type is rarer. In Rust these techniques are free: wrappers and `PhantomData` vanish at compilation. The price is more types and boilerplate (`Deref`, `From`). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `size_of::<UserId>()` print for `struct UserId(u64)` and why does it matter?
2. What changes in the scenario if `&self` in `ship` is replaced by `self`?
3. Why can `impl fmt::Display for Vec<String>` not be written and how to get around it?

<details>
<summary>Answers</summary>

1. `8`: a wrapper with one field takes as much as the value itself so type safety costs nothing at run time.
2. `ship` would consume the order and after shipping `paid` could not be used again: this matches the meaning "ship once" more closely.
3. The orphan rule: neither the trait nor the type is defined in your crate (`E0117`). The way around: a wrapper `struct Csv(Vec<String>)` and `impl Display for Csv`.

</details>

## Summary

- `Box<dyn Trait>` calls through a method table; a generic with `impl Trait` is compiled separately for each type.
- An associated type (`type Item`) fixes one answer per implementation while a trait parameter allows several.
- A `newtype` distinguishes values with one representation and gets around the orphan rule for free.
- The orphan rule: a trait can be implemented only if the trait or the type is yours.
- `PhantomData` lets a state be encoded in a type and a wrong order of actions caught at compile time.

**Next:** how to shorten repetitive code that generics do not cover — macros — in [module 17](../17-macros/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [C# interfaces, structs and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)

## Sources

- [The Book: advanced features](https://doc.rust-lang.org/book/ch20-00-advanced-features.html)
- [Reference: traits and dyn compatibility](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: dynamically sized types](https://doc.rust-lang.org/reference/dynamically-sized-types.html)
- [Reference: impl Trait](https://doc.rust-lang.org/reference/types/impl-trait.html)
- [API Guidelines: sealed traits](https://rust-lang.github.io/api-guidelines/future-proofing.html)
- [std::marker::PhantomData](https://doc.rust-lang.org/std/marker/struct.PhantomData.html)
