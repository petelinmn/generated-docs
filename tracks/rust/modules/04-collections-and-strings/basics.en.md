---
title: "04 · Collections and strings: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 04 · Collections and strings: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The structs from [module 03](../03-structs-enums-and-patterns/basics.en.md) hold a fixed set of fields and programs more often work with sets of arbitrary size and with text. The module shows three main collections: the vector `Vec`, the strings `String` and `&str`, and the dictionary `HashMap`. The main difference from many languages: a string is always UTF-8 and a character cannot be accessed by index. By the end of the module the reader can:

- create and change a `Vec` and read elements safely with `get`;
- tell `String` from `&str` and build strings;
- explain why a string is not indexed and how to iterate characters and bytes;
- use `HashMap`, `HashSet`, `BTreeMap` and the method `entry`.

## The model: a rubber shelf, text and a card index

A **vector `Vec<T>`** is a dynamic array: heap memory with a reserve and the length grows on `push`. An analogy: a rubber shelf onto which ever more books can be put. A **`String`** is an owning mutable string on the heap; **`&str`** is a string slice, a reference to someone else's bytes (the literal `"hello"` or part of a `String`). Both keep text in **UTF-8**: one character takes from 1 to 4 bytes so `s[0]` makes no sense and iteration goes through `chars()` or `char_indices()`. A **`HashMap<K, V>`** is a "key → value" dictionary with lookup in roughly constant time and no defined order; a **`BTreeMap`** keeps keys sorted.

```mermaid
flowchart LR
  V["Vec&lt;i32&gt;: ptr, len, cap"] --> H1[("heap buffer")]
  S["String: ptr, len, cap"] --> H2[("heap bytes UTF-8")]
  R["&str: ptr, len"] -.->|"slice of"| H2
  M["HashMap&lt;K, V&gt;"] -->|"entry(key)"| SL["slot: find or create"]
```

## Vec

```rust
fn main() {
    let mut v = vec![10, 20, 30];
    v.push(40);
    v.insert(1, 15);
    println!("{v:?} len {}", v.len());

    println!("{} {:?} {:?}", v[0], v.get(1), v.get(100));
    println!("{:?} {:?}", v.pop(), v.remove(0));
    println!("{v:?} {}", v.contains(&20));
}
```

```text
[10, 15, 20, 30, 40] len 5
10 Some(15) None
Some(40) 10
[15, 20, 30] true
```

An out-of-bounds index panics, while `get` returns an `Option`:

```rust
fn main() {
    let v = vec![1, 2, 3];
    let i = v.len() + 2;
    println!("{}", v[i]);
}
```

```text

thread 'main' panicked at main.rs:4:21:
index out of bounds: the len is 3 but the index is 5
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## String and str

```rust
fn main() {
    let literal: &str = "hello"; // a slice into the program's data
    let mut owned: String = literal.to_string(); // a growable heap buffer
    owned.push(',');
    owned.push_str(" world");

    let name = "Ann";
    let joined = owned.clone() + " and " + name; // `+` consumes the left side
    let formatted = format!("{owned} from {name}");
    println!("{joined}");
    println!("{formatted}");
    println!("{:?}", owned.split(", ").collect::<Vec<_>>());
    println!(
        "{} {}",
        owned.to_uppercase(),
        owned.replace("world", "Rust")
    );
    println!("[{}] {:?}", "  x ".trim(), "k=v".split_once('='));
}
```

```text
hello, world and Ann
hello, world from Ann
["hello", "world"]
HELLO, WORLD hello, Rust
[x] Some(("k", "v"))
```

## UTF-8

```rust
fn main() {
    let word = String::from("héllo");
    let first = word[0];
    println!("{first}");
}
```

```text
error[E0277]: the type `str` cannot be indexed by `{integer}`
   --> main.rs:3:22
    |
  3 |     let first = word[0];
    |                      ^ string indices are ranges of `usize`
    |
    = help: the trait `SliceIndex<str>` is not implemented for `{integer}`
    = note: you can use `.chars().nth()` or `.bytes().nth()`
            for more information, see chapter 8 in The Book: <https://doc.rust-lang.org/book/ch08-02-strings.html#indexing-into-strings>
```

One character may take several bytes, so the "n-th character" cannot be fetched instantly:

```rust
fn main() {
    let word = "héllo";
    println!("bytes {} chars {}", word.len(), word.chars().count());
    println!("{:?}", word.chars().nth(1));
    println!("{:?}", word.as_bytes());
    for (at, c) in word.char_indices() {
        print!("{at}:{c} ");
    }
    println!();
    println!("{:?} {:?}", word.get(0..2), word.get(0..3));
    println!("{}", word.chars().rev().collect::<String>());
}
```

```text
bytes 6 chars 5
Some('é')
[104, 195, 169, 108, 108, 111]
0:h 1:é 3:l 4:l 5:o 
None Some("hé")
olléh
```

```rust
fn main() {
    let word = "héllo";
    println!("{}", &word[0..2]); // byte 2 is inside 'é'
}
```

```text

thread 'main' panicked at main.rs:3:25:
end byte index 2 is not a char boundary; it is inside 'é' (bytes 1..3 of string)
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

A visible character may consist of several `char` values (a letter plus a separate accent, for instance); for such boundaries use a crate like `unicode-segmentation`.

> ⚠️ Check: The `unicode-segmentation` crate was not run here.

## HashMap and HashSet

```rust
use std::collections::{BTreeMap, HashMap, HashSet};

fn main() {
    let mut ages = HashMap::new();
    ages.insert("Ann", 30);
    ages.insert("Bob", 25);
    println!("{:?} {:?}", ages.get("Ann"), ages.get("Eve"));
    println!("{:?}", ages.insert("Ann", 31)); // returns the old value
    println!("{} {}", ages.len(), ages.contains_key("Bob"));

    // HashMap has no defined order; BTreeMap keeps keys sorted.
    let sorted: BTreeMap<_, _> = ages.into_iter().collect();
    println!("{sorted:?}");

    let a: HashSet<i32> = [1, 2, 3].into();
    let b: HashSet<i32> = [2, 3, 4].into();
    let mut both: Vec<_> = a.intersection(&b).collect();
    both.sort();
    println!("{both:?}");
}
```

```text
Some(30) None
Some(30)
2 true
{"Ann": 31, "Bob": 25}
[2, 3]
```

## A scenario: word frequencies and grouping

A typical task for `HashMap`: count how many times each word occurs and group words by length. The technique is the method `entry` which finds a slot or creates it with one lookup.

```rust
use std::collections::HashMap;

fn main() {
    let text = "the quick brown fox jumps over the lazy dog the end";

    // entry() finds or creates the slot, so there is one lookup per word.
    let mut counts: HashMap<&str, usize> = HashMap::new();
    for word in text.split_whitespace() {
        *counts.entry(word).or_insert(0) += 1;
    }

    // HashMap order is unspecified: sort for a stable report.
    let mut report: Vec<(&str, usize)> = counts.into_iter().collect();
    report.sort_by(|a, b| b.1.cmp(&a.1).then(a.0.cmp(b.0)));
    for (word, n) in report.iter().take(3) {
        println!("{word}: {n}");
    }

    // Grouping words by length.
    let mut by_len: HashMap<usize, Vec<&str>> = HashMap::new();
    for word in text.split_whitespace() {
        by_len.entry(word.len()).or_default().push(word);
    }
    let mut lens: Vec<_> = by_len.keys().copied().collect();
    lens.sort();
    println!("lengths: {lens:?}, five-letter: {:?}", by_len[&5]);
}
```

```text
the: 3
brown: 1
dog: 1
lengths: [3, 4, 5], five-letter: ["quick", "brown", "jumps"]
```

### Walkthrough

- `counts.entry(word).or_insert(0)` returns a mutable reference to the counter; `*... += 1` increments it. Without `entry` one would first look the key up and then insert, which is two lookups.
- The `&str` keys refer to the original `text`: strings need not be copied and the compiler checks that `text` outlives the map ([module 02](../02-ownership-and-borrowing/basics.en.md)).
- The traversal order of a `HashMap` is undefined so for the report the pairs are collected into a `Vec` and sorted: first by descending frequency and then by word (`the: 3` is the only word with three, the rest go alphabetically).
- `or_default()` creates an empty `Vec` for a new key; `by_len[&5]` reads a value by key (it panics if the key is missing so `get` is more reliable).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an ordered set of variable length | `Vec<T>` | an array `[T; N]` (the length is known in advance) |
| lookup by key, order does not matter | `HashMap` | iterating a `Vec` |
| key order is needed | `BTreeMap` | `HashMap` with sorting every time |
| unique values | `HashSet` | a `Vec` with a `contains` check |
| a function parameter is text | `&str` | `String` (takes ownership) |
| the N-th character of a string | `chars().nth(n)` | indexing `s[n]` |

Comparison with analogues: `Vec` corresponds to `List<T>` in [C#](../../../csharp/modules/06-collections-and-generics/overview.en.md) and a slice with `append` in [Go](../../../golang/modules/02-slices-maps-strings/basics.en.md) but borrowing does not allow changing a vector while there are references to its elements. Go strings are also UTF-8 but are indexed by bytes; in Rust this is forbidden. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `v.get(100)` return for a vector of three elements and how does it differ from `v[100]`?
2. How many bytes and how many characters are in `"héllo"`?
3. What does `by_len.entry(5).or_default().push("x")` do for an empty map `HashMap<usize, Vec<&str>>` and what is `by_len.len()` then?

<details>
<summary>Answers</summary>

1. `None`; the index `v[100]` causes a panic `index out of bounds: the len is 3 but the index is 100` while `get` returns an `Option` and leaves the decision to the caller.
2. 6 bytes and 5 characters: `é` takes two bytes in UTF-8 (`[104, 195, 169, 108, 108, 111]`) so `len()` and `chars().count()` differ.
3. `1`: `entry(5)` creates the key `5` and an empty `Vec`, `or_default()` returns a mutable reference to it and `push` puts the value; the map contains one entry.

</details>

## Summary

- `Vec<T>` grows on `push`; an element is read through `get` (`Option`) and an out-of-bounds index causes a panic.
- `String` owns text on the heap and `&str` is a reference to text; both are UTF-8 so a string is not indexed but iterated with `chars()` and `char_indices()`.
- Slicing a string at byte positions that do not match character boundaries panics; the safe variant is `get(range)`.
- `HashMap` guarantees no order and `BTreeMap` keeps keys sorted; `entry(key).or_insert(..)` searches and inserts with one lookup.
- Function parameters with text are declared as `&str`: this accepts both `String` and literals.

**Next:** how to report failures — `Result`, the `?` operator and custom errors — in [module 05](../05-error-handling/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [Go slices, maps and strings](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- [C# collections](../../../csharp/modules/06-collections-and-generics/overview.en.md)

## Sources

- [std::collections](https://doc.rust-lang.org/std/collections/)
- [std::vec::Vec](https://doc.rust-lang.org/std/vec/struct.Vec.html)
- [std::string::String](https://doc.rust-lang.org/std/string/struct.String.html)
- [std::collections::HashMap](https://doc.rust-lang.org/std/collections/struct.HashMap.html)
- [The Book: strings](https://doc.rust-lang.org/book/ch08-02-strings.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
