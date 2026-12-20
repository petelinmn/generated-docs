---
title: "04 · Collections and strings"
lang: en
track: rust
kind: module
doc: overview
slug: 04-collections-and-strings
part: 1
levels: [1, 2, 3, 4]
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 04 · Collections and strings

🌐 [Русский](overview.ru.md) · **English**

> `Vec`, `String` and `HashMap` cover most needs. Rust strings are always valid UTF-8, which is why you cannot index them by number.

## In short

Collection operations, UTF-8 string behaviour and capacity growth were checked by running Rust 1.100.1.

## Key ideas

- A `Vec` owns its elements, a slice views them.
- A `String` owns text, `&str` refers to it.
- A string's `len` is in bytes.
- `entry` looks up and inserts in one step.
- `HashMap` order is unspecified.

## Minimal example

```rust
use std::collections::BTreeMap;

fn main() {
    let text = "to be or not to be";
    let mut counts: BTreeMap<&str, u32> = BTreeMap::new();
    for word in text.split_whitespace() {
        *counts.entry(word).or_insert(0) += 1; // one lookup, no double search
    }
    println!("{counts:?}");

    let mut groups: BTreeMap<usize, Vec<&str>> = BTreeMap::new();
    for word in text.split_whitespace() {
        groups.entry(word.len()).or_default().push(word);
    }
    println!("{groups:?}");
}
```

```text
{"be": 2, "not": 1, "or": 1, "to": 2}
{2: ["to", "be", "or", "to", "be"], 3: ["not"]}
```

## When to use and when not

| Need | Collection |
|---|---|
| A list | `Vec` |
| A double-ended queue | `VecDeque` |
| Lookup by key | `HashMap` |
| Ordered keys and ranges | `BTreeMap` |
| Uniqueness | `HashSet`, `BTreeSet` |
| Always take the greatest | `BinaryHeap` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Vec, HashMap, String and str, UTF-8 |
| [2. Advanced theory](advanced.en.md) | entry, sorting, capacity, choosing a collection |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 04-collections-and-strings level 5` |
| 6. Tests | not created yet — `/learn rust 04-collections-and-strings level 6` |

## Related materials

- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [Go slices, maps and strings](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- [C# collections](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [Rust performance and memory](../19-performance-and-memory/overview.en.md)
- C#: [strings and text in .NET](../../../csharp/modules/02a-strings-and-text/overview.en.md)
