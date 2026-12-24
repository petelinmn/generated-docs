---
title: "03 · Structs, enums and patterns: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 03 · Structs, enums and patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The types from [module 01](../01-basics-and-cargo/basics.en.md) — numbers, strings, tuples — suit simple values. An order, a shape, a command or "a value may be absent" need custom types. The module shows structs with methods, enums with data and pattern matching. The difference between the receivers `&self`, `&mut self` and `self` rests on [ownership and borrowing from module 02](../02-ownership-and-borrowing/basics.en.md). By the end of the module the reader can:

- describe structs and methods (`impl`) and choose a receiver type;
- create distinct wrapper types (newtype) without run-time cost;
- describe enums with data in variants and parse them with `match`;
- work with `Option` instead of "empty" values.

## The model: a form and a set of variants

A **struct** is a form with named fields: "owner, balance". A **method** is a function bound to a type through an `impl` block; the first parameter shows what the method does with the value: `&self` reads, `&mut self` changes, `self` takes it (the value is unavailable after the call). An **enum** is "one of": a value is exactly one of the variants and each may have its own data (`Circle { radius }`, `Rect { w, h }`, `Empty`). An analogy: a questionnaire with a choice "order / return / cancellation" where each item has its own fields. **`match`** parses a variant; the compiler requires all variants to be covered so a new variant does not go unnoticed. `Option<T>` is the enum "`Some(value)` or `None`" that replaces `null`.

```mermaid
flowchart LR
  E["enum Shape"] --> C["Circle { radius }"]
  E --> R["Rect { w, h }"]
  E --> N["Empty"]
  M["match shape"] -->|"all variants required"| E
  O["Option&lt;u32&gt;"] --> S["Some(30)"]
  O --> NN["None"]
```

## Structs and methods

```rust
#[derive(Debug, Clone)]
struct Account {
    owner: String,
    balance: i64,
}

impl Account {
    // An associated function: no self, called as Account::new.
    fn new(owner: &str) -> Self {
        Self {
            owner: owner.to_string(),
            balance: 0,
        }
    }

    fn balance(&self) -> i64 {
        self.balance
    }

    fn deposit(&mut self, amount: i64) {
        self.balance += amount;
    }

    fn close(self) -> String {
        format!("{} leaves with {}", self.owner, self.balance)
    }
}

fn main() {
    let mut a = Account::new("Ann");
    a.deposit(100);
    println!("{} {a:?}", a.balance());

    let b = Account {
        owner: "Bob".into(),
        ..a.clone()
    };
    println!("{b:?}");
    println!("{}", a.close()); // `a` is consumed
}
```

```text
100 Account { owner: "Ann", balance: 100 }
Account { owner: "Bob", balance: 100 }
Ann leaves with 100
```

| Receiver | The method |
|---|---|
| `&self` | reads |
| `&mut self` | modifies |
| `self` | consumes the value |
| none | an associated function, such as a constructor |

## Tuple structs

```rust
struct Meters(f64);
struct Feet(f64);

fn climb(height: Meters) {
    println!("{}", height.0);
}

fn main() {
    climb(Meters(3.0));
    climb(Feet(10.0));
}
```

```text
error[E0308]: mismatched types
  --> main.rs:10:11
   |
10 |     climb(Feet(10.0));
   |     ----- ^^^^^^^^^^ expected `Meters`, found `Feet`
   |     |
   |     arguments to this function are incorrect
   |
note: function defined here
  --> main.rs:4:4
   |
 4 | fn climb(height: Meters) {
   |    ^^^^^ --------------
```

A one-field wrapper (newtype) creates a distinct type with no run-time cost.

## Enums with data

```rust
#[derive(Debug)]
enum Shape {
    Circle { radius: f64 },
    Rect { w: f64, h: f64 },
    Empty,
}

impl Shape {
    fn area(&self) -> f64 {
        match self {
            Shape::Circle { radius } => std::f64::consts::PI * radius * radius,
            Shape::Rect { w, h } => w * h,
            Shape::Empty => 0.0,
        }
    }
}

fn main() {
    let shapes = [
        Shape::Circle { radius: 1.0 },
        Shape::Rect { w: 2.0, h: 3.0 },
        Shape::Empty,
    ];
    for s in &shapes {
        println!("{s:?} -> {:.2}", s.area());
    }
}
```

```text
Circle { radius: 1.0 } -> 3.14
Rect { w: 2.0, h: 3.0 } -> 6.00
Empty -> 0.00
```

```rust
enum Command {
    Start,
    Stop,
    Pause,
}

fn run(c: Command) {
    match c {
        Command::Start => println!("start"),
        Command::Stop => println!("stop"),
    }
}

fn main() {
    run(Command::Pause);
}
```

```text
error[E0004]: non-exhaustive patterns: `Command::Pause` not covered
  --> main.rs:8:11
   |
 8 |     match c {
   |           ^ pattern `Command::Pause` not covered
   |
note: `Command` defined here
  --> main.rs:1:6
   |
 1 | enum Command {
   |      ^^^^^^^
...
 4 |     Pause,
   |     ----- not covered
   = note: the matched value is of type `Command`
help: ensure that all possible cases are being handled by adding a match arm with a wildcard pattern or an explicit pattern as shown
   |
10 ~         Command::Stop => println!("stop"),
11 ~         Command::Pause => todo!(),
   |
```

This is the main benefit: add a variant and every place that fails to handle it becomes an error. A `_` arm switches that off.

## Option

```rust
fn find_age(name: &str) -> Option<u32> {
    match name {
        "Ann" => Some(30),
        _ => None,
    }
}

fn main() {
    match find_age("Ann") {
        Some(age) => println!("age {age}"),
        None => println!("unknown"),
    }
    if let Some(age) = find_age("Ann") {
        println!("{age}");
    }
    let Some(age) = find_age("Bob") else {
        println!("no Bob");
        return;
    };
    println!("{age}");
}
```

```text
age 30
30
no Bob
```

```rust
fn main() {
    let age: Option<u32> = Some(30);
    println!("{}", age + 1);
}
```

```text
error[E0369]: cannot add `{integer}` to `Option<u32>`
   --> main.rs:3:24
    |
  3 |     println!("{}", age + 1);
    |                    --- ^ - {integer}
    |                    |
    |                    Option<u32>
    |
```

The value has to be extracted first — forgetting to check for absence is impossible.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an entity with fields and behavior | a struct and `impl` | a set of separate variables |
| a value is one of several kinds with different data | an `enum` | a struct with flags and optional fields |
| distinguish units of measure or identifiers | a newtype `Meters(f64)` | a plain `f64` |
| a value may be absent | `Option<T>` | a special value (`-1`, an empty string) |
| a method must consume the value | a `self` receiver | `&self` with cloning |

Comparison with analogues: Rust enums are closer to `sealed` hierarchies and union records of [C#](../../../csharp/modules/05-interfaces-structs-records/overview.en.md) (union types in other languages) than to `enum` with numbers. In [Go](../../../golang/modules/03-functions-structs-methods/basics.en.md) "one of" is expressed with an interface and a type `switch` without a completeness check; in Rust the compiler does it. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What do `Some(30).map(|x| x + 1)` and `None::<u32>.map(|x| x + 1).unwrap_or(0)` return?
2. What does the compiler say if `{acc:?}` is printed after `acc.close()` with a `self` receiver?
3. What happens to a `match` if a variant is added to the enum?

<details>
<summary>Answers</summary>

1. `Some(31)` and `0`: `map` applies only to `Some` and `unwrap_or` substitutes a fallback value for `None`.
2. The error `E0382: borrow of moved value: acc`: a method with a `self` receiver took ownership and the compiler points at the call that moved the value.
3. Every `match` without a `_` arm stops compiling with `E0004: non-exhaustive patterns`: the compiler shows all places to update; a `_` arm switches this check off.

</details>

## Summary

- A struct groups fields and methods are set in `impl`; the receiver `&self`, `&mut self`, `self` determines whether a method reads, changes or consumes the value.
- A method without `self` is an associated function (the constructor `Account::new`).
- A newtype (`struct Meters(f64)`) creates a distinct type with no run-time cost.
- An enum holds exactly one variant with its own data; `match` must cover all variants.
- `Option<T>` is `Some` or `None`: a value can be used only after a check so a forgotten `null` check cannot happen.

**Next:** how to store collections and work with text — `Vec`, `HashMap` and strings — in [module 04](../04-collections-and-strings/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [Go structs and methods](../../../golang/modules/03-functions-structs-methods/overview.en.md)

## Sources

- [The Book: structs](https://doc.rust-lang.org/book/ch05-00-structs.html)
- [The Book: enums and pattern matching](https://doc.rust-lang.org/book/ch06-00-enums.html)
- [Reference: patterns](https://doc.rust-lang.org/reference/patterns.html)
- [std::option](https://doc.rust-lang.org/std/option/)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html#the-non_exhaustive-attribute)
