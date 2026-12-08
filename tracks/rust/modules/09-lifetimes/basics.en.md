---
title: "09 · Lifetimes: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 09 · Lifetimes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Why annotations exist.

## Where the question comes from

```rust
fn longest(a: &str, b: &str) -> &str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    println!("{}", longest("ab", "c"));
}
```

```text
error[E0106]: missing lifetime specifier
 --> main.rs:1:33
  |
1 | fn longest(a: &str, b: &str) -> &str {
  |               ----     ----     ^ expected named lifetime parameter
  |
  = help: this function's return type contains a borrowed value, but the signature does not say whether it is borrowed from `a` or `b`
help: consider introducing a named lifetime parameter
  |
1 | fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
  |           ++++     ++          ++          ++
```

The compiler checks a caller against the signature, without looking into the body. The signature must say where the returned reference comes from.

## The annotation

```rust
// The result lives no longer than both arguments.
fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    let first = String::from("borrowing");
    let second = String::from("rules");
    println!("{}", longest(&first, &second));
}
```

```text
borrowing
```

```rust
fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    let first = String::from("long string");
    let result;
    {
        let second = String::from("short");
        result = longest(&first, &second);
    }
    println!("{result}");
}
```

```text
error[E0597]: `second` does not live long enough
  --> main.rs:10:34
   |
 9 |         let second = String::from("short");
   |             ------ binding `second` declared here
10 |         result = longest(&first, &second);
   |                                  ^^^^^^^ borrowed value does not live long enough
11 |     }
   |     - `second` dropped here while still borrowed
12 |     println!("{result}");
   |                ------ borrow later used here
```

`'a` becomes the overlap of both arguments' lifetimes, that is, the shorter one.

## Different sources

```rust
// Only `text` is related to the result: the pattern may die earlier.
fn find<'t>(text: &'t str, pattern: &str) -> Option<&'t str> {
    let at = text.find(pattern)?;
    Some(&text[at..])
}

fn main() {
    let text = String::from("hello world");
    let tail;
    {
        let pattern = String::from("wor");
        tail = find(&text, &pattern);
    }
    println!("{tail:?}");
}
```

```text
Some("world")
```

## Elision

```rust
struct Config {
    name: String,
}

impl Config {
    // Elided: the result borrows from &self, not from `_prefix`.
    fn name_or(&self, _prefix: &str) -> &str {
        &self.name
    }
}

fn first_word(s: &str) -> &str {
    s.split(' ').next().unwrap_or(s)
}

fn main() {
    let c = Config { name: "api".into() };
    println!("{} {}", c.name_or("x"), first_word("one two"));
}
```

```text
api one
```

| Rule | What gets filled in |
|---|---|
| 1 | each elided input reference gets its own parameter |
| 2 | if there is exactly one input lifetime, it goes to the output |
| 3 | if there is `&self`, its lifetime goes to the output |

If the rules do not determine the output, annotate explicitly.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [Span and Memory in C#](../../../csharp/modules/12a-span-and-memory/overview.en.md)

## Sources

- [The Book: lifetimes](https://doc.rust-lang.org/book/ch10-03-lifetime-syntax.html)
- [Reference: lifetime elision](https://doc.rust-lang.org/reference/lifetime-elision.html)
- [Reference: subtyping and variance](https://doc.rust-lang.org/reference/subtyping.html)
- [Reference: higher-ranked trait bounds](https://doc.rust-lang.org/reference/trait-bounds.html#higher-ranked-trait-bounds)
- [Edition Guide: RPIT capture rules](https://doc.rust-lang.org/edition-guide/rust-2024/rpit-lifetime-capture.html)
- [std::thread::scope](https://doc.rust-lang.org/std/thread/fn.scope.html)
