---
title: "Exercises: 09 · Lifetimes"
lang: en
track: rust
kind: module
doc: exercises
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 09 · Lifetimes

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A common prefix

**Task:** return the common leading part of two strings without copying.

**Expected result:** `inter`.

<details><summary>Hint</summary>

Tie the result to the first string only.

</details>

<details><summary>Solution</summary>

```rust
fn common_prefix<'a>(a: &'a str, b: &str) -> &'a str {
    let end = a
        .char_indices()
        .zip(b.chars())
        .take_while(|((_, x), y)| x == y)
        .map(|((i, x), _)| i + x.len_utf8())
        .last()
        .unwrap_or(0);
    &a[..end]
}

fn main() {
    println!("{}", common_prefix("internet", "interval"));
}
```

```text
inter
```

</details>

## 2. Record fields

**Task:** parse `k=v;k=v` into structs borrowing from the source text.

**Expected result:** Two fields.

<details><summary>Hint</summary>

A `struct Field<'a>` and `split_once`.

</details>

<details><summary>Solution</summary>

```rust
#[derive(Debug)]
struct Field<'a> {
    key: &'a str,
    value: &'a str,
}

fn parse(line: &str) -> Vec<Field<'_>> {
    line.split(';')
        .filter_map(|part| part.split_once('='))
        .map(|(key, value)| Field { key, value })
        .collect()
}

fn main() {
    let line = String::from("a=1;b=2");
    for f in parse(&line) {
        println!("{}:{}", f.key, f.value);
    }
}
```

```text
a:1
b:2
```

</details>

## 3. Own instead of borrow

**Task:** build a cache that outlives the strings it was filled from.

**Expected result:** `["a", "b"]`.

<details><summary>Hint</summary>

Store `String`, not `&str`.

</details>

<details><summary>Solution</summary>

```rust
#[derive(Default)]
struct Cache {
    keys: Vec<String>,
}

impl Cache {
    fn add(&mut self, key: &str) {
        self.keys.push(key.to_owned());
    }
}

fn main() {
    let mut cache = Cache::default();
    for name in ["a", "b"] {
        let temporary = name.to_string();
        cache.add(&temporary);
    }
    println!("{:?}", cache.keys);
}
```

```text
["a", "b"]
```

</details>
