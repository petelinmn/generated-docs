---
title: "17 · Macros"
lang: en
track: rust
kind: module
doc: overview
slug: 17-macros
part: 3
levels: [1, 2, 3, 4]
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-07
---

# 17 · Macros

🌐 [Русский](overview.ru.md) · **English**

> A macro is code that produces code at compile time. It accepts what a function cannot: a variable number of arguments, new items, its own syntax.

## In short

`macro_rules!`, hygiene, recursion and the three kinds of procedural macros were checked by running Rust 1.100.1.

## Key ideas

- `macro_rules!` matches tokens against patterns and substitutes fragments.
- Repetitions `$( … ),*` handle lists.
- Local variables inside a macro are hygienic.
- A procedural macro is a Rust function from `TokenStream` to `TokenStream` in its own crate.
- Try a function or a generic first.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| The same logic for different types | a generic |
| A variable number of arguments | `macro_rules!` |
| Repetitive `impl`s or structs | `macro_rules!` |
| Your own `derive` over struct fields | a procedural macro |
| Ordinary computation | a function, `const fn` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | macro_rules!, patterns, repetitions |
| [2. Advanced theory](advanced.en.md) | hygiene, recursion, procedural macros |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 17-macros level 5` |
| 6. Tests | not created yet — `/learn rust 17-macros level 6` |

## Related materials

- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Python decorators and closures](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [Go reflection, unsafe and codegen](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)
- [02 · Compile-time checked queries (Rust databases)](../../../rust-databases/modules/02-checked-queries/overview.en.md)
- [02 · Parsing arguments with clap (Rust CLI)](../../../rust-cli/modules/02-clap/overview.en.md)
