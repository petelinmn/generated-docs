---
title: "03 · Structs, enums and patterns: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 03 · Structs, enums and patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Patterns and working with Option.

## Patterns

```rust
struct Point {
    x: i32,
    y: i32,
}

fn describe(p: &Point) -> String {
    match *p {
        Point { x: 0, y: 0 } => "origin".to_string(),
        Point { x, y: 0 } => format!("on x at {x}"),
        Point { x: 0, .. } => "on y".to_string(),
        Point { x, y } if x == y => "diagonal".to_string(),
        Point { x: n @ 1..=9, .. } => format!("small x = {n}"),
        _ => "elsewhere".to_string(),
    }
}

fn main() {
    for (x, y) in [(0, 0), (5, 0), (0, 5), (4, 4), (3, 8), (50, 1)] {
        println!("{}", describe(&Point { x, y }));
    }
}
```

```text
origin
on x at 5
on y
diagonal
small x = 3
elsewhere
```

```rust
fn shape(v: &[i32]) -> String {
    match v {
        [] => "empty".into(),
        [only] => format!("one: {only}"),
        [first, .., last] if first == last => "same ends".into(),
        [first, rest @ ..] => format!("{first} then {} more", rest.len()),
    }
}

fn main() {
    for v in [&[][..], &[7], &[1, 2, 1], &[1, 2, 3]] {
        println!("{}", shape(v));
    }
}
```

```text
empty
one: 7
same ends
1 then 2 more
```

## Option combinators

```rust
fn main() {
    let some: Option<i32> = Some(4);
    let none: Option<i32> = None;

    println!("{:?} {:?}", some.map(|n| n * 10), none.map(|n| n * 10));
    println!("{} {}", some.unwrap_or(0), none.unwrap_or_default());
    println!(
        "{:?}",
        some.and_then(|n| if n > 10 { Some(n) } else { None })
    );
    println!("{:?}", some.filter(|n| n % 2 == 0));
    println!("{:?} {:?}", none.or(Some(1)), some.zip(Some('a')));
    println!("{:?}", some.ok_or("missing"));
    println!(
        "{} {}",
        some.is_some_and(|n| n > 3),
        matches!(some, Some(1..=9))
    );
}
```

```text
Some(40) None
4 0
None
Some(4)
Some(1) Some((4, 'a'))
Ok(4)
true true
```

## unwrap and expect

```rust
fn main() {
    let config: Option<&str> = None;
    config.expect("config must be set");
}
```

```text

thread 'main' panicked at main.rs:3:12:
config must be set
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

`unwrap` suits tests, examples and places where absence means a program bug; prefer `expect` with an explanation there. For expected cases use `match`, `?` or `unwrap_or`.

## Matching through references

```rust
#[derive(Debug)]
struct Job {
    name: Option<String>,
}

fn main() {
    let mut job = Job {
        name: Some("build".into()),
    };

    if let Some(name) = &job.name {
        println!("{name}"); // borrows: job.name is untouched
    }
    if let Some(name) = &mut job.name {
        name.push('!');
    }
    println!("{job:?} {:?}", job.name.as_deref());
}
```

```text
build
Job { name: Some("build!") } Some("build!")
```

When you match a reference, the bindings are references — nothing is moved.

## Related materials

- [Expert theory](expert.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [Go structs and methods](../../../golang/modules/03-functions-structs-methods/overview.en.md)

## Sources

- [The Book: structs](https://doc.rust-lang.org/book/ch05-00-structs.html)
- [The Book: enums and pattern matching](https://doc.rust-lang.org/book/ch06-00-enums.html)
- [Reference: patterns](https://doc.rust-lang.org/reference/patterns.html)
- [std::option](https://doc.rust-lang.org/std/option/)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html#the-non_exhaustive-attribute)
