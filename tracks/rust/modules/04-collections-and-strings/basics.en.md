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
updated: 2026-12-08
---

# 04 · Collections and strings: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Vec, strings and HashMap.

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
