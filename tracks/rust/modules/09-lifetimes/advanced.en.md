---
title: "09 · Lifetimes: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 09 · Lifetimes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Structs, static and threads.

## Structs holding references

```rust
#[derive(Debug)]
struct Parser<'a> {
    input: &'a str,
    position: usize,
}

impl<'a> Parser<'a> {
    // The word borrows from the input, not from the parser itself.
    fn next_word(&mut self) -> Option<&'a str> {
        let rest = self.input[self.position..].trim_start();
        if rest.is_empty() {
            return None;
        }
        let end = rest.find(' ').unwrap_or(rest.len());
        self.position = self.input.len() - rest.len() + end;
        Some(&rest[..end])
    }
}

fn main() {
    let line = String::from("one two three");
    let mut p = Parser {
        input: &line,
        position: 0,
    };
    let a = p.next_word();
    let b = p.next_word(); // `a` is still valid
    println!("{a:?} {b:?}");
}
```

```text
Some("one") Some("two")
```

An elided annotation would mean something else here:

```rust
struct Parser<'a> {
    input: &'a str,
}

impl<'a> Parser<'a> {
    // Elision ties the result to &mut self instead of to the input.
    fn peek(&mut self) -> &str {
        &self.input[..1]
    }
}

fn main() {
    let mut p = Parser { input: "abc" };
    let a = p.peek();
    let b = p.peek();
    println!("{a} {b}");
}
```

```text
error[E0499]: cannot borrow `p` as mutable more than once at a time
  --> main.rs:15:13
   |
14 |     let a = p.peek();
   |             - first mutable borrow occurs here
15 |     let b = p.peek();
   |             ^ second mutable borrow occurs here
16 |     println!("{a} {b}");
   |                - first borrow later used here
```

Write `&'a str` and the result no longer keeps the struct itself borrowed.

## 'static

```rust
use std::fmt::Display;

fn store<T: Display + 'static>(value: T) -> Box<dyn Display> {
    Box::new(value)
}

static GREETING: &str = "hello";

fn main() {
    let literal: &'static str = "lives for the whole program";
    let owned = String::from("owned"); // owns its data: satisfies T: 'static
    println!("{literal} {GREETING}");
    println!("{}", store(owned));
    println!("{}", store(42));
}
```

```text
lives for the whole program hello
owned
42
```

`&'static T` is a reference to data living for the whole program. The bound `T: 'static` differs: the type holds no short-lived references; owning types satisfy it.

## Threads

```rust
fn spawn() {
    let name = String::from("worker");
    std::thread::spawn(|| println!("{name}"));
}

fn main() {
    spawn();
}
```

```text
error[E0373]: closure may outlive the current function, but it borrows `name`, which is owned by the current function
 --> main.rs:3:24
  |
3 |     std::thread::spawn(|| println!("{name}"));
  |                        ^^            ---- `name` is borrowed here
  |                        |
  |                        may outlive borrowed value `name`
  |
note: function requires argument type to outlive `'static`
 --> main.rs:3:5
  |
3 |     std::thread::spawn(|| println!("{name}"));
  |     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
help: to force the closure to take ownership of `name` (and any other referenced variables), use the `move` keyword
  |
3 |     std::thread::spawn(move || println!("{name}"));
  |                        ++++
```

```rust
fn main() {
    let name = String::from("worker");
    let handle = std::thread::spawn(move || println!("{name}")); // the thread owns it
    handle.join().unwrap();

    let data = vec![1, 2, 3];
    std::thread::scope(|s| {
        s.spawn(|| println!("{data:?}")); // scoped threads may borrow
    });
    println!("{}", data.len());
}
```

```text
worker
[1, 2, 3]
3
```

## impl Trait and capture

```rust
struct Library {
    titles: Vec<String>,
}

impl Library {
    // In edition 2024 the hidden type captures the lifetime of &self automatically.
    fn long_titles(&self) -> impl Iterator<Item = &String> {
        self.titles.iter().filter(|t| t.len() > 3)
    }
}

fn main() {
    let l = Library {
        titles: vec!["Emma".into(), "It".into()],
    };
    println!("{:?}", l.long_titles().collect::<Vec<_>>());
}
```

```text
["Emma"]
```

## Related materials

- [Expert theory](expert.en.md)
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
