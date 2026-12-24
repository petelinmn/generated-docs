---
title: "17 · Macros: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-24
---

# 17 · Macros: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Generics from [module 08](../08-traits-and-generics/basics.en.md) remove repetition while only the types differ. If the shape of the code or the number of arguments differs or declarations must be generated, generics are powerless. Macros serve this purpose: code that writes code at compile time. The module describes declarative `macro_rules!` macros. By the end of the module the reader can:

- write a macro with several arms and parse a call;
- use the repetitions `$( … ),*` and the needed fragment kinds;
- generate structs, enums and implementations from one description;
- read the error "no rules expected" and know about macro hygiene.

## The model: a stamp with a template

A macro is a stamp: one part of the template describes what to look for in the call (the **matcher**) and the other which code to insert (the **transcriber**). The compiler matches the call against the arms from top to bottom and substitutes the code **before** type checking so a macro can do what a function cannot: accept a variable number of arguments, create names and types. A **fragment** is the kind of code piece that is captured: `expr` (an expression), `ident` (a name), `ty` (a type), `literal` (a literal) and others. **Hygiene**: local names inside a macro do not collide with names at the call site.

```mermaid
flowchart LR
  C["call: macro!(...)"] --> M["match arms top to bottom"]
  M -->|"first match"| T["transcribe code"]
  T --> K["compiler type-checks the result"]
  M -->|"no match"| E["error: no rules expected"]
```

## Rules and arms

```rust
macro_rules! greet {
    () => {
        println!("hello")
    };
    ($name:expr) => {
        println!("hello, {}", $name)
    };
    (twice $name:expr) => {
        greet!($name);
        greet!($name);
    };
}

fn main() {
    greet!();
    greet!("Ann");
    greet!(twice "Bob");
}
```

```text
hello
hello, Ann
hello, Bob
hello, Bob
```

Arms are tried top to bottom and the first match wins. The exclamation mark at the call distinguishes a macro from a function.

## Repetitions

```rust
use std::collections::BTreeMap;

macro_rules! map {
    ($($key:expr => $value:expr),* $(,)?) => {{
        let mut map = BTreeMap::new();
        $( map.insert($key, $value); )*
        map
    }};
}

fn main() {
    let ages = map! {
        "ann" => 30,
        "bob" => 25, // the trailing comma is accepted
    };
    println!("{ages:?}");
}
```

```text
{"ann": 30, "bob": 25}
```

`*` means zero or more, `+` one or more, `?` zero or one.

## Generating items

```rust
macro_rules! ids {
    ($($name:ident),+) => {
        $(
            #[derive(Debug, Clone, Copy, PartialEq)]
            pub struct $name(pub u64);

            impl $name {
                pub const KIND: &'static str = stringify!($name);
            }
        )+
    };
}

ids!(UserId, OrderId);

fn main() {
    println!("{:?} {}", UserId(1), UserId::KIND);
    println!("{:?} {}", OrderId(2), OrderId::KIND);
}
```

```text
UserId(1) UserId
OrderId(2) OrderId
```

## Fragment kinds

The specifier after the colon says what must appear in that position. A mismatch is a compile error:

```rust
macro_rules! square {
    ($x:literal) => {
        $x * $x
    };
}

fn main() {
    let n = 3;
    square!(n);
}
```

```text
error: no rules expected `n`
 --> main.rs:9:13
  |
1 | macro_rules! square {
  | ------------------- when calling this macro
...
9 |     square!(n);
  |             ^ no rules expected this token in macro call
  |
note: while trying to match meta-variable `$x:literal`
 --> main.rs:2:6
  |
2 |     ($x:literal) => {
  |      ^^^^^^^^^^
```

## A scenario: order statuses from one list

Order statuses are needed in three forms at once: an enum, text for the API and parsing from text. With three copies of the list one of them gets forgotten when a status is added. A macro generates all three from one list.

```rust
// Generates an enum, its text form and parsing from one list of names.
macro_rules! status_enum {
    ($name:ident { $($variant:ident => $text:literal),+ $(,)? }) => {
        #[derive(Debug, Clone, Copy, PartialEq)]
        enum $name {
            $($variant),+
        }

        impl $name {
            const ALL: &[$name] = &[$($name::$variant),+];

            fn as_str(self) -> &'static str {
                match self {
                    $($name::$variant => $text),+
                }
            }

            fn parse(text: &str) -> Option<$name> {
                match text {
                    $($text => Some($name::$variant),)+
                    _ => None,
                }
            }
        }
    };
}

status_enum!(OrderStatus {
    New => "new",
    Paid => "paid",
    Shipped => "shipped",
});

macro_rules! square {
    ($x:expr) => {{
        let x = $x; // the macro's own `x` does not clash with the caller's `x`
        x * x
    }};
}

fn main() {
    for status in OrderStatus::ALL {
        println!("{:?} <-> {}", status, status.as_str());
    }
    println!("{:?} {:?}", OrderStatus::parse("paid"), OrderStatus::parse("lost"));

    let x = 2;
    println!("{} {}", square!(x + 1), square!(3));
}
```

```text
New <-> new
Paid <-> paid
Shipped <-> shipped
Some(Paid) None
9 9
```

### Walkthrough

- `$name:ident` is a name, `$variant:ident` is an identifier and `$text:literal` is a literal. The repetition `$( … ),+` expands for each line of the list; in three places the same repetition yields the `enum`, the `match` in `as_str` and the `match` in `parse`.
- Adding a status is one line in the `status_enum!` call: the enum, the text and the parsing are updated together and `ALL` lists all variants.
- `square!(x + 1)` prints `9` and not `5`: an `expr` fragment is parsed as a single expression and no parentheses are needed (a C macro without parentheses would give `x + 1 * x + 1`). The macro's inner `x` does not clash with the outer `x`: this is macro hygiene.
- The macro is expanded at compile time so errors in it look like errors in ordinary code and not like a failure at run time.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a variable number of arguments (`vec!`, `println!`) | `macro_rules!` | a function (Rust has no overloading) |
| generate similar declarations from a list | `macro_rules!` | copying by hand |
| repeat logic for different types | generics and traits ([module 08](../08-traits-and-generics/basics.en.md)) | a macro |
| `derive` for your own types, attributes | a procedural macro (advanced level) | `macro_rules!` |
| a simple one-line function | a function | a macro (harder to read and debug) |

Comparison with analogues: Closest analogues: [source generators and reflection in C#](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md), [`go generate`](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md) and [Python decorators](../../../python/modules/10-decorators-and-closures/overview.en.md). Rust macros work on a token tree before type checking and are hygienic unlike the textual macros of C; the price is hard-to-read error messages. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `greet!(twice "Bob")` print and why did the third arm match and not the second?
2. What happens if `square!(n)` is called for the arm `($x:literal)` from the fragment section?
3. How to extend the scenario to add a status `Cancelled` with the text `"cancelled"`?

<details>
<summary>Answers</summary>

1. `hello, Bob` twice: arms are tried top to bottom and the second (`$name:expr`) does not fit because `twice` does not start an expression together with `"Bob"`; the third matches.
2. The compile error `no rules expected \`n\``: `n` is an identifier and not a literal; to accept a variable an `expr` fragment is needed.
3. Add the line `Cancelled => "cancelled",` to the `status_enum!` call; the enum, `as_str`, `parse` and `ALL` are updated automatically.

</details>

## Summary

- `macro_rules!` matches a call against arms from top to bottom and substitutes code before type checking.
- The repetitions `$( … ),*`, `+`, `?` expand a list into the needed number of elements.
- Fragment kinds (`expr`, `ident`, `ty`, `literal`) say what is allowed in a position; a mismatch is the error "no rules expected".
- A macro generates declarations: structs, enums and `impl` from one description.
- Hygiene keeps the macro's local names from colliding with the caller's names.

**Next:** how to step beyond the limits that safe Rust sets — `unsafe` and calling C code — in [module 18](../18-unsafe-and-ffi/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Python decorators and closures](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [Go reflection, unsafe and codegen](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [Reference: macros by example](https://doc.rust-lang.org/reference/macros-by-example.html)
- [Reference: procedural macros](https://doc.rust-lang.org/reference/procedural-macros.html)
- [The Book: macros](https://doc.rust-lang.org/book/ch20-05-macros.html)
- [syn](https://docs.rs/syn/3.0.10/syn/)
- [quote](https://docs.rs/quote/1.0.47/quote/)
- [proc_macro](https://doc.rust-lang.org/proc_macro/)
