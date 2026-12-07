---
title: "Exercises: 04 · Collections and strings"
lang: en
track: rust
kind: module
doc: exercises
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 04 · Collections and strings

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Frequent letters

**Task:** find the two most frequent letters; break ties alphabetically.

**Expected result:** `[('s', 4), ('i', 3)]`.

<details><summary>Hint</summary>

A `BTreeMap`, then `sort_by`.

</details>

<details><summary>Solution</summary>

```rust
use std::collections::BTreeMap;

fn main() {
    let mut counts = BTreeMap::new();
    for c in "mississipp".chars() {
        *counts.entry(c).or_insert(0) += 1;
    }
    let mut pairs: Vec<(char, i32)> = counts.into_iter().collect();
    pairs.sort_by(|a, b| b.1.cmp(&a.1).then(a.0.cmp(&b.0)));
    println!("{:?}", &pairs[..2]);
}
```

```text
[('s', 4), ('i', 3)]
```

</details>

## 2. Capitalize words

**Task:** capitalize each word, correctly for non-ASCII too.

**Expected result:** `Éclair And Crème`.

<details><summary>Hint</summary>

`chars().next()` and `to_uppercase`.

</details>

<details><summary>Solution</summary>

```rust
fn capitalize(word: &str) -> String {
    let mut chars = word.chars();
    match chars.next() {
        Some(first) => first.to_uppercase().chain(chars).collect(),
        None => String::new(),
    }
}

fn main() {
    let out: Vec<String> = "éclair and crème".split(' ').map(capitalize).collect();
    println!("{}", out.join(" "));
}
```

```text
Éclair And Crème
```

</details>

## 3. A moving average

**Task:** a window on a `VecDeque` keeps the last three values and returns the average.

**Expected result:** `1 1.5 2 3`.

<details><summary>Hint</summary>

`push_back`, then `pop_front`.

</details>

<details><summary>Solution</summary>

```rust
use std::collections::VecDeque;

fn main() {
    let mut window = VecDeque::new();
    for value in [1.0, 2.0, 3.0, 4.0] {
        window.push_back(value);
        if window.len() > 3 {
            window.pop_front();
        }
        print!("{} ", window.iter().sum::<f64>() / window.len() as f64);
    }
    println!();
}
```

```text
1 1.5 2 3 
```

</details>
