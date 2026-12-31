---
title: "10 · Closures and iterators"
lang: en
track: rust
kind: module
doc: overview
slug: 10-closures-and-iterators
part: 2
levels: [1, 2, 3, 4]
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 10 · Closures and iterators

🌐 [Русский](overview.ru.md) · **English**

> Closures capture variables from their environment, and iterators are lazy: a chain of transformations runs only when something consumes the result.

## In short

Capturing, the three closure traits, adapters, laziness and custom iterators were checked by running Rust 1.100.1.

## Key ideas

- A closure captures in the least demanding way that works.
- `Fn`, `FnMut`, `FnOnce` say what it does with the captures.
- Adapters are lazy; consumers drive the chain.
- Implement `next` and you get every adapter.
- The caller chooses the collection type for `collect`.

## Minimal example

```rust
fn main() {
    let words = ["apple", "fig", "banana", "kiwi"];
    let long: Vec<String> = words
        .iter()
        .filter(|w| w.len() > 3)
        .map(|w| w.to_uppercase())
        .collect();
    println!("{long:?}");

    let total: usize = words.iter().map(|w| w.len()).sum();
    println!("{total} {:?}", words.iter().position(|w| *w == "fig"));
    println!(
        "{} {}",
        words.iter().any(|w| w.starts_with('k')),
        words.iter().all(|w| w.len() > 3)
    );
    println!("{:?}", words.iter().max_by_key(|w| w.len()));
}
```

```text
["APPLE", "BANANA", "KIWI"]
18 Some(1)
true false
Some("banana")
```

## When to use and when not

| Task | Means |
|---|---|
| Transform and filter | an adapter chain |
| Complex logic with early exits | a plain `for` |
| Return a closure | `impl Fn` or `Box<dyn Fn>` |
| Store a non-capturing function | an `fn` pointer |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | closures, adapters, collect |
| [2. Advanced theory](advanced.en.md) | Fn, FnMut, FnOnce, custom iterators |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 10-closures-and-iterators level 5` |
| 6. Tests | not created yet — `/learn rust 10-closures-and-iterators level 6` |

## Related materials

- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [LINQ](../../../csharp/modules/07-linq/overview.en.md)
- [Python iterators and generators](../../../python/modules/07-iterators-and-generators/overview.en.md)
- [Rust concurrency](../12-concurrency/overview.en.md)
- [Rust async and Tokio](../13-async-and-tokio/overview.en.md)
- [06 · Streams (Rust async)](../../../rust-async/modules/06-streams/overview.en.md)
