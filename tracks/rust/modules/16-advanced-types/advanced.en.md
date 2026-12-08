---
title: "16 · Advanced type system: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 16 · Advanced type system: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Dyn compatibility, typestate, Sized and bounds.

## Dyn compatibility

Not every trait can be used as `dyn Trait`. A generic method does not fit into the table:

```rust
trait Store {
    fn save<T: ToString>(&mut self, value: T);
}

fn use_it(_store: &mut dyn Store) {}

fn main() {}
```

```text
error[E0038]: the trait `Store` is not dyn compatible
 --> main.rs:5:24
  |
5 | fn use_it(_store: &mut dyn Store) {}
  |                        ^^^^^^^^^ `Store` is not dyn compatible
  |
note: for a trait to be dyn compatible it needs to allow building a vtable
      for more information, visit <https://doc.rust-lang.org/reference/items/traits.html#dyn-compatibility>
 --> main.rs:2:8
  |
1 | trait Store {
  |       ----- this trait is not dyn compatible...
2 |     fn save<T: ToString>(&mut self, value: T);
  |        ^^^^ ...because method `save` has generic type parameters
  = help: consider moving `save` to another trait
```

Such a method can be left out of the object with a `where Self: Sized` bound:

```rust
trait Store {
    fn save_text(&mut self, value: String);

    // Excluded from the vtable, so the trait stays dyn compatible.
    fn save<T: ToString>(&mut self, value: T)
    where
        Self: Sized,
    {
        self.save_text(value.to_string());
    }
}

#[derive(Default)]
struct Memory(Vec<String>);

impl Store for Memory {
    fn save_text(&mut self, value: String) {
        self.0.push(value);
    }
}

fn main() {
    let mut memory = Memory::default();
    memory.save(42);
    let dynamic: &mut dyn Store = &mut memory;
    dynamic.save_text("x".into());
    println!("{:?}", memory.0);
}
```

```text
["42", "x"]
```

This property used to be called object safety.

## Typestate

```rust
use std::marker::PhantomData;

struct Closed;
struct Open;

struct Connection<State> {
    log: Vec<&'static str>,
    state: PhantomData<State>, // zero bytes, exists only for the type checker
}

impl Connection<Closed> {
    fn new() -> Self {
        Connection {
            log: vec![],
            state: PhantomData,
        }
    }

    fn open(mut self) -> Connection<Open> {
        self.log.push("open");
        Connection {
            log: self.log,
            state: PhantomData,
        }
    }
}

impl Connection<Open> {
    fn send(&mut self) {
        self.log.push("send");
    }

    fn close(mut self) -> Connection<Closed> {
        self.log.push("close");
        Connection {
            log: self.log,
            state: PhantomData,
        }
    }
}

fn main() {
    let mut connection = Connection::new().open();
    connection.send();
    let closed = connection.close();
    println!("{:?}", closed.log);
}
```

```text
["open", "send", "close"]
```

The methods take `self` by value: the old state cannot be used again.

```rust
use std::marker::PhantomData;

struct Closed;
struct Open;
struct Connection<S>(PhantomData<S>);

impl Connection<Open> {
    fn send(&self) {}
}

fn main() {
    let connection: Connection<Closed> = Connection(PhantomData);
    connection.send();
}
```

```text
error[E0599]: no method named `send` found for struct `Connection<Closed>` in the current scope
  --> main.rs:13:16
   |
 5 | struct Connection<S>(PhantomData<S>);
   | -------------------- method `send` not found for this struct
...
13 |     connection.send();
   |                ^^^^ method not found in `Connection<Closed>`
   |
   = note: the method was found for `Connection<Open>`
```

## Sized and ?Sized

`str`, `[T]` and `dyn Trait` have no size known at compile time and exist only behind a pointer.

```rust
use std::fmt::Display;

// T is `Sized` by default; `?Sized` lifts that, so T may be str or [u8].
fn show<T: Display + ?Sized>(value: &T) {
    println!(
        "{value} ({} bytes behind the reference)",
        size_of_val(value)
    );
}

fn main() {
    show("hello"); // T = str
    show(&7u32); // T = u32
    let dynamic: &dyn Display = &1.5f64;
    show(dynamic); // T = dyn Display

    println!("{} {}", size_of::<&u8>(), size_of::<&str>());
}
```

```text
hello (5 bytes behind the reference)
7 (4 bytes behind the reference)
1.5 (8 bytes behind the reference)
8 16
```

```rust
fn main() {
    let text: str = *"hello";
}
```

```text
error[E0277]: the size for values of type `str` cannot be known at compilation time
 --> main.rs:2:9
  |
2 |     let text: str = *"hello";
  |         ^^^^ doesn't have a size known at compile-time
  |
  = help: the trait `Sized` is not implemented for `str`
  = note: all local variables must have a statically known size
help: consider borrowing here
  |
2 |     let text: &str = *"hello";
  |               +
```

## Supertraits and Any

```rust
use std::any::Any;
use std::fmt::Display;

trait Named: Display + Any {
    // a supertrait: every Named is also Display
    fn label(&self) -> String {
        format!("<{self}>")
    }
}

impl Named for u32 {}
impl Named for String {}

fn main() {
    let items: Vec<Box<dyn Named>> = vec![Box::new(7u32), Box::new(String::from("x"))];
    for item in items {
        print!("{} ", item.label());
        let any: &dyn Any = item.as_ref(); // upcasting to a supertrait
        match any.downcast_ref::<u32>() {
            Some(number) => println!("u32 {number}"),
            None => println!("something else"),
        }
    }
}
```

```text
<7> u32 7
<x> something else
```

Casting `dyn Sub` to `dyn Super` (trait upcasting) is stable since Rust 1.86.

## Clashing method names

```rust
trait Pilot {
    fn fly(&self) -> &str;
    fn name() -> &'static str;
}

trait Wizard {
    fn fly(&self) -> &str;
}

struct Human;

impl Pilot for Human {
    fn fly(&self) -> &str {
        "plane"
    }
    fn name() -> &'static str {
        "pilot"
    }
}

impl Wizard for Human {
    fn fly(&self) -> &str {
        "broom"
    }
}

fn main() {
    println!("{} {}", Pilot::fly(&Human), <Human as Wizard>::fly(&Human));
    println!("{}", <Human as Pilot>::name());
}
```

```text
plane broom
pilot
```

## Blanket and sealed implementations

A blanket implementation `impl<T: Debug> Trait for T` leaves no room for special cases:

```rust
trait Describe {
    fn describe(&self) -> String;
}

impl<T: std::fmt::Debug> Describe for T {
    fn describe(&self) -> String {
        format!("{self:?}")
    }
}

impl Describe for u32 {
    fn describe(&self) -> String {
        "number".into()
    }
}

fn main() {}
```

```text
error[E0119]: conflicting implementations of trait `Describe` for type `u32`
  --> main.rs:11:1
   |
 5 | impl<T: std::fmt::Debug> Describe for T {
   | --------------------------------------- first implementation here
...
11 | impl Describe for u32 {
   | ^^^^^^^^^^^^^^^^^^^^^ conflicting implementation for `u32`
```

The opposite task, forbidding foreign implementations (a sealed trait):

```rust
mod api {
    mod private {
        pub trait Sealed {}
    }

    // Outside this module nobody can name `Sealed`, so nobody can implement `Unit`.
    pub trait Unit: private::Sealed {
        const SYMBOL: &'static str;
    }

    pub struct Meter;
    impl private::Sealed for Meter {}
    impl Unit for Meter {
        const SYMBOL: &'static str = "m";
    }
}

use api::{Meter, Unit};

fn show<U: Unit>(value: u32) -> String {
    format!("{value} {}", U::SYMBOL)
}

fn main() {
    println!("{}", show::<Meter>(5));
}
```

```text
5 m
```

## Related materials

- [Expert theory](expert.en.md)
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
