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
updated: 2026-12-24
---

# 09 · Lifetimes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Module [02](../02-ownership-and-borrowing/basics.en.md) introduced borrowing: a reference must not outlive the owner. While references lived inside one function the compiler coped on its own. As soon as a function returns a reference or a struct stores one, it must be said where the reference comes from. Lifetimes serve this purpose. By the end of the module the reader can:

- understand and fix the error `E0106: missing lifetime specifier`;
- read and write signatures like `fn longest<'a>(a: &'a str, b: &'a str) -> &'a str`;
- understand when the elision rules suffice;
- declare structs that store references.

## The model: the shelf life of a reference

A **lifetime** is the stretch of code where a reference is valid. An analogy: the expiration date on a package. A dish made of two products is good until the one that spoils earlier. The annotations `'a` do not extend the life of values but only **describe a relation**: "the result is tied to these arguments". The check is made by the **borrow checker**: it looks at the function signature at the caller without looking into the body.

```mermaid
flowchart LR
  A["first: lives long"] --> L["longest&lt;'a&gt;"]
  B["second: lives short"] --> L
  L -->|"'a = the shorter one"| R["result"]
  R -->|"use after second dropped"| E["error E0597"]
```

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

## A scenario: a struct that stores a reference

A word iterator does not copy the text but keeps a reference to it. So the struct has a lifetime parameter.

```rust
struct Words<'a> {
    rest: &'a str,
}

impl<'a> Words<'a> {
    fn new(text: &'a str) -> Self {
        Words { rest: text }
    }
}

impl<'a> Iterator for Words<'a> {
    // Items borrow from the original text, not from the iterator.
    type Item = &'a str;

    fn next(&mut self) -> Option<&'a str> {
        let trimmed = self.rest.trim_start();
        if trimmed.is_empty() {
            return None;
        }
        let end = trimmed.find(' ').unwrap_or(trimmed.len());
        let (word, tail) = trimmed.split_at(end);
        self.rest = tail;
        Some(word)
    }
}

fn main() {
    let text = String::from("lifetimes name borrows");
    let mut words = Words::new(&text);
    let first = words.next().unwrap();
    let second = words.next().unwrap();
    // `first` outlives the iterator state: it points into `text`.
    drop(words);
    println!("{first} {second}");
}
```

```text
lifetimes name
```

A struct that outlives the text does not compile:

```rust
struct Words<'a> {
    rest: &'a str,
}

fn main() {
    let words;
    {
        let text = String::from("a b");
        words = Words { rest: &text };
    }
    println!("{}", words.rest);
}
```

```text
error[E0597]: `text` does not live long enough
  --> main.rs:9:31
   |
 8 |         let text = String::from("a b");
   |             ---- binding `text` declared here
 9 |         words = Words { rest: &text };
   |                               ^^^^^ borrowed value does not live long enough
10 |     }
   |     - `text` dropped here while still borrowed
11 |     println!("{}", words.rest);
   |                    ---------- borrow later used here

For more information about this error, try `rustc --explain E0597`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Walkthrough

- `Words<'a>` declares that the value does not live longer than the string `rest` points to. `impl<'a>` repeats the parameter as with generics.
- `type Item = &'a str` means the words refer to the original `text` and not to the iterator. That is why `first` and `second` stay valid after `drop(words)`.
- In the second example `text` dies at the closing brace while `words.rest` is used later: the compiler shows where the value is dropped (`dropped here while still borrowed`) and where the borrow is used afterwards.

## When to use what

| Situation | What to do |
|---|---|
| a function takes one reference and returns a reference | elision: no annotations needed |
| a method with `&self` returns a reference | elision: the result is tied to `self` |
| a function takes several references and the result is one of them | explicit `'a` on the related parameters |
| a struct stores a reference | a `<'a>` parameter on the struct and `impl<'a>` |
| a struct must live independently of the source | an owning type (`String`, `Vec`) and not a reference |

Comparison with analogues: In [C#](../../../csharp/modules/12a-span-and-memory/overview.en.md) the garbage collector keeps references safe and `Span<T>` is limited to the stack. In C/C++ a reference outliving the data is undefined behavior and in Rust it is a compile error. The price is annotations in signatures. If a lifetime gets in the way it is often simpler to store an owning value (`String`) and pay with a copy. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why are annotations not needed in `fn first_word(s: &str) -> &str` but needed in `longest`?
2. What happens if in `find<'t>(text: &'t str, pattern: &str)` `pattern` is also given the lifetime `'t`?
3. How to fix the struct `struct Words<'a> { rest: &'a str }` if it must not depend on the source string?

<details>
<summary>Answers</summary>

1. `first_word` has one input reference and rule 2 passes its lifetime to the result. `longest` has two input references, the result could point to either and the rules cannot choose.
2. The code keeps working but the constraint gets stricter: `pattern` must live as long as `text` and a call with a temporary `pattern` from an inner block stops compiling. An extra relation is harmful: only real dependencies are annotated.
3. Store an owning type: `struct Words { rest: String }`. Then no lifetime parameter is needed but the text is copied.

</details>

## Summary

- A lifetime describes how long a reference is valid; the annotation `'a` only ties the result to the arguments and does not extend the life of values.
- The error `E0106` means the compiler cannot determine where the returned reference comes from; it is cured with an explicit `'a`.
- A result with `'a` lives no longer than the shortest of the related arguments; a violation is caught by `E0597`.
- The three elision rules cover most functions and methods; annotations are needed when they are ambiguous.
- A struct that stores a reference gets a `<'a>` parameter; if the relation is not needed an owning type is used.

**Next:** how closures capture their environment and how iterators build pipelines without copying — in [module 10](../10-closures-and-iterators/basics.en.md).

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
