---
title: "20 · Design and idioms: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 20 · Design and idioms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The previous modules gave the language in parts: types, errors, traits, modules. Idiomatic code is the conventions by which such parts fit together so that other developers read the interface quickly and cannot misuse it. By the end of the module the reader can:

- choose a parameter type: `&str`, `impl AsRef<Path>`, `impl Into<String>`;
- implement the standard conversions `FromStr`, `From`, `Display`;
- build objects through a builder and `Default`;
- protect invariants: private fields and a checking constructor.

## The model: an interface as a contract

A good interface answers three questions. **What does the function accept?** The most general borrowed form (`&str`, `&[T]`) or a value it stores (`impl Into<String>`). **How is a value created?** By standard names: `FromStr` for `parse`, `From` for `into`, `Default`, a builder for many parameters. **What does the type guarantee?** An invariant that cannot be broken from outside: the field is private and the only way to get a value is a checking constructor. Then the check is done once at the boundary and inside the system the value is known to be correct ("parse, don't validate").

```mermaid
flowchart LR
  I["input: text / numbers"] -->|"FromStr / TryFrom / builder"| V["validated type (private field)"]
  V --> C["core logic: no repeated checks"]
  I -.->|"invalid"| E["error type: Display + Error"]
```

## Function parameters

```rust
use std::path::Path;

// Borrow the most general form: &str accepts String, &[T] accepts Vec<T>.
fn initials(name: &str) -> String {
    name.split_whitespace()
        .filter_map(|w| w.chars().next())
        .collect()
}

fn extension(path: impl AsRef<Path>) -> Option<String> {
    let ext = path.as_ref().extension()?;
    Some(ext.to_string_lossy().into_owned())
}

struct User {
    name: String,
}

impl User {
    // The value is stored, so take ownership; the caller decides whether to clone.
    fn new(name: impl Into<String>) -> Self {
        User { name: name.into() }
    }
}

fn main() {
    let owned = String::from("Ada Lovelace");
    println!("{} {}", initials(&owned), initials("Alan Turing"));
    println!("{:?} {:?}", extension("a.txt"), extension(Path::new("b")));
    println!("{}", User::new(owned).name);
}
```

```text
AL AT
Some("txt") None
Ada Lovelace
```

Do not take `&String` or `&Vec<T>`: they are narrower than `&str` and `&[T]` and give nothing in return.

## Standard conversions

```rust
use std::fmt;
use std::str::FromStr;

#[derive(Debug)]
struct Version(u16, u16);

#[derive(Debug)]
struct BadVersion;

impl FromStr for Version {
    type Err = BadVersion;

    fn from_str(s: &str) -> Result<Self, BadVersion> {
        let (a, b) = s.split_once('.').ok_or(BadVersion)?;
        let number = |t: &str| t.parse().map_err(|_| BadVersion);
        Ok(Version(number(a)?, number(b)?))
    }
}

impl fmt::Display for Version {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{}.{}", self.0, self.1)
    }
}

impl From<(u16, u16)> for Version {
    fn from((a, b): (u16, u16)) -> Self {
        Version(a, b)
    }
}

fn main() {
    let parsed: Version = "1.5".parse().unwrap();
    let built: Version = (2, 0).into(); // `into` comes free with `From`
    println!("{parsed} {built} {}", built.to_string()); // `to_string` with `Display`
    println!("{:?}", "x.y".parse::<Version>());
    println!("{:?}", u8::try_from(300u32).is_err());
}
```

```text
1.5 2.0 2.0
Err(BadVersion)
true
```

## Builder

```rust
#[derive(Debug)]
struct Server {
    host: String,
    port: u16,
    workers: usize,
}

struct ServerBuilder {
    host: String,
    port: u16,
    workers: usize,
}

impl Server {
    // Required values go here, optional ones become methods.
    fn builder(host: impl Into<String>) -> ServerBuilder {
        ServerBuilder {
            host: host.into(),
            port: 80,
            workers: 4,
        }
    }
}

impl ServerBuilder {
    fn port(mut self, port: u16) -> Self {
        self.port = port;
        self
    }

    fn workers(mut self, workers: usize) -> Self {
        self.workers = workers;
        self
    }

    fn build(self) -> Result<Server, String> {
        if self.workers == 0 {
            return Err("workers must be positive".into());
        }
        Ok(Server {
            host: self.host,
            port: self.port,
            workers: self.workers,
        })
    }
}

fn main() {
    println!("{:?}", Server::builder("localhost").port(8000).build());
    println!("{:?}", Server::builder("localhost").workers(0).build());
}
```

```text
Ok(Server { host: "localhost", port: 8000, workers: 4 })
Err("workers must be positive")
```

## Default

```rust
#[derive(Debug, Default)]
struct Options {
    verbose: bool,
    retries: u32,
    tags: Vec<String>,
}

fn main() {
    // Enough for plain data with public fields and no invariants.
    let options = Options {
        retries: 3,
        ..Default::default()
    };
    println!("{options:?}");
}
```

```text
Options { verbose: false, retries: 3, tags: [] }
```

## Invariants

```rust
mod domain {
    pub struct Percent(u8);

    impl Percent {
        pub fn new(value: u8) -> Option<Self> {
            (value <= 100).then_some(Percent(value))
        }
    }
}

fn main() {
    let _checked = domain::Percent::new(50);
    let _forged = domain::Percent(200);
}
```

```text
error[E0603]: tuple struct constructor `Percent` is private
  --> main.rs:13:27
   |
 2 |     pub struct Percent(u8);
   |                        -- a constructor is private if any of the fields is private
...
13 |     let _forged = domain::Percent(200);
   |                           ^^^^^^^ private tuple struct constructor
   |
note: the tuple struct constructor `Percent` is defined here
  --> main.rs:2:5
   |
 2 |     pub struct Percent(u8);
   |     ^^^^^^^^^^^^^^^^^^^^^^^
help: consider making the field publicly accessible
   |
 2 |     pub struct Percent(pub u8);
   |                        +++
```

The only way to a value is the checking constructor, so the rest of the code need not check again.

## A scenario: an order line that cannot be created invalid

The running example combines the techniques of the module: a field with an invariant is hidden, conversion from text goes through `FromStr`, the object is built through a builder and errors are one type with `Display` and `Error`.

```rust
use std::fmt;
use std::str::FromStr;

mod domain {
    use super::*;

    // Private field: the only way to get a Quantity is the checking constructor.
    #[derive(Debug, Clone, Copy, PartialEq)]
    pub struct Quantity(u32);

    impl Quantity {
        pub fn get(self) -> u32 { self.0 }
    }

    #[derive(Debug, PartialEq)]
    pub enum OrderError {
        BadQuantity(String),
        EmptySku,
    }

    impl fmt::Display for OrderError {
        fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
            match self {
                OrderError::BadQuantity(s) => write!(f, "bad quantity: {s}"),
                OrderError::EmptySku => write!(f, "sku must not be empty"),
            }
        }
    }

    impl std::error::Error for OrderError {}

    impl FromStr for Quantity {
        type Err = OrderError;

        fn from_str(s: &str) -> Result<Self, OrderError> {
            match s.trim().parse::<u32>() {
                Ok(n) if (1..=100).contains(&n) => Ok(Quantity(n)),
                _ => Err(OrderError::BadQuantity(s.to_string())),
            }
        }
    }

    #[derive(Debug)]
    pub struct Line {
        pub sku: String,
        pub quantity: Quantity,
    }

    pub struct LineBuilder {
        sku: String,
        quantity: String,
    }

    impl Line {
        pub fn builder(sku: impl Into<String>) -> LineBuilder {
            LineBuilder { sku: sku.into(), quantity: "1".into() }
        }
    }

    impl LineBuilder {
        pub fn quantity(mut self, q: impl Into<String>) -> Self {
            self.quantity = q.into();
            self
        }

        pub fn build(self) -> Result<Line, OrderError> {
            if self.sku.is_empty() {
                return Err(OrderError::EmptySku);
            }
            Ok(Line { sku: self.sku, quantity: self.quantity.parse()? })
        }
    }
}

use domain::{Line, OrderError};

fn total_units(lines: &[Result<Line, OrderError>]) -> u32 {
    lines.iter().flatten().map(|l| l.quantity.get()).sum()
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let lines = vec![
        Line::builder("apple").quantity("3").build(),
        Line::builder("pear").build(),
        Line::builder("kiwi").quantity("500").build(),
        Line::builder("").build(),
    ];
    for line in &lines {
        match line {
            Ok(l) => println!("ok: {} x{}", l.sku, l.quantity.get()),
            Err(e) => println!("error: {e}"),
        }
    }
    println!("units: {}", total_units(&lines));

    let first = Line::builder("fig").quantity("2").build()?; // `?` converts into Box<dyn Error>
    println!("{first:?}");
    Ok(())
}
```

```text
ok: apple x3
ok: pear x1
error: bad quantity: 500
error: sku must not be empty
units: 4
Line { sku: "fig", quantity: Quantity(2) }
```

### Walkthrough

- The `Quantity` field is private and lives in the module `domain`: from outside a value can be obtained only through `"3".parse()` which checks the range 1–100. The rest of the code does not re-check the quantity.
- `build` uses `?` on `self.quantity.parse()`: `OrderError` is returned as is. In `main` `?` turns it into `Box<dyn Error>` thanks to the `Error` implementation ([module 05](../05-error-handling/basics.en.md)).
- In the output `kiwi` with quantity 500 and the empty `sku` give different errors and `units: 4` adds only the valid lines: `flatten` skips `Err`.
- The default quantity is `"1"`: optional values are moved into builder methods and the required `sku` into the `builder` argument.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a parameter is only read | `&str`, `&[T]`, `impl AsRef<Path>` | `&String`, `&Vec<T>` |
| a parameter is stored inside | `impl Into<String>` or an owning type | a borrow that is cloned right away |
| parsing from text | `FromStr` (+ `parse`) | your own method with an arbitrary name |
| many optional parameters | a builder | a constructor with ten arguments |
| plain data without invariants | `#[derive(Default)]` and `..Default::default()` | a builder |
| a value with a restriction (percent, quantity) | a private field + a constructor | a public field and checks all over the code |

Comparison with analogues: The same tasks are solved by [Go idioms](../../../golang/modules/19-design-and-idioms/overview.en.md) (functional options, `New…` constructors) and [C# architecture](../../../csharp/modules/21-architecture/overview.en.md). General principles are in [dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md) and [designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md). The Rust specific: the invariant is protected by the visibility system ([module 06](../06-modules-and-crates/basics.en.md)) and types replace run-time checks. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why is the signature `fn initials(name: &str)` better than `fn initials(name: &String)`?
2. What happens in the scenario if the `Quantity` field is made public (`pub u32`)?
3. How to add an optional field `note` to the builder without changing existing calls?

<details>
<summary>Answers</summary>

1. `&str` accepts `&String`, a literal and a slice; `&String` fits only a `String` and gives nothing in return.
2. Any code could create `Quantity(500)` bypassing the check; the invariant 1–100 stops being guaranteed and the checks would have to be repeated.
3. Add a field with a default value to `LineBuilder` and a method `note(...)`: the existing calls `builder(..).build()` keep working because the required values stayed in `builder`.

</details>

## Summary

- A read parameter takes the most general borrowed form (`&str`, `&[T]`); a stored one takes `impl Into<…>`.
- The standard traits `FromStr`, `From`/`Into`, `Display`, `Default` give familiar names and free methods (`parse`, `into`, `to_string`).
- A builder assembles an object with optional parameters and checks the result in `build`.
- An invariant is protected by a private field and a checking constructor: one check at the boundary.
- One error type with `Display` and `Error` works with `?` and `Box<dyn Error>`.

**Next:** what remains beyond the basics: advanced techniques and subtleties of each topic — in the [advanced theory](advanced.en.md) and in the materials of [module 05](../05-error-handling/basics.en.md) where errors are covered in more detail.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Error handling](../../modules/05-error-handling/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [16 · Advanced type system](../../modules/16-advanced-types/overview.en.md)
- [Go design and idioms](../../../golang/modules/19-design-and-idioms/overview.en.md)
- [C# architecture](../../../csharp/modules/21-architecture/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [Rust API Guidelines](https://rust-lang.github.io/api-guidelines/checklist.html)
- [Cargo: SemVer compatibility](https://doc.rust-lang.org/cargo/reference/semver.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [std::convert](https://doc.rust-lang.org/std/convert/)
- [Clippy lints](https://rust-lang.github.io/rust-clippy/stable/index.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html)
