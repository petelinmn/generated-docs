---
title: "Exercises: 02 · Ownership and borrowing"
lang: en
track: rust
kind: module
doc: exercises
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 02 · Ownership and borrowing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. The longest word

**Task:** a function returns the longest word of a string without copying it.

**Expected result:** `borrowing`.

<details><summary>Hint</summary>

`&str` in and out, `max_by_key`.

</details>

<details><summary>Solution</summary>

```rust
fn longest(s: &str) -> &str {
    s.split_whitespace().max_by_key(|w| w.len()).unwrap_or("")
}

fn main() {
    let text = String::from("the borrowing rules");
    println!("{}", longest(&text));
}
```

```text
borrowing
```

</details>

## 2. Double in place

**Task:** a function doubles every element of a slice.

**Expected result:** `[2, 4, 6]`.

<details><summary>Hint</summary>

`&mut [i32]` and `iter_mut`.

</details>

<details><summary>Solution</summary>

```rust
fn double(values: &mut [i32]) {
    for v in values.iter_mut() {
        *v *= 2;
    }
}

fn main() {
    let mut data = vec![1, 2, 3];
    double(&mut data);
    println!("{data:?}");
}
```

```text
[2, 4, 6]
```

</details>

## 3. Moving finished items

**Task:** move tasks flagged `true` from `todo` to `done` without cloning strings.

**Expected result:** `["b"] ["a", "c"]`.

<details><summary>Hint</summary>

`mem::take` and iteration by value.

</details>

<details><summary>Solution</summary>

```rust
fn main() {
    let mut todo = vec![
        ("a".to_string(), true),
        ("b".to_string(), false),
        ("c".to_string(), true),
    ];
    let mut done = Vec::new();
    for (name, finished) in std::mem::take(&mut todo) {
        if finished {
            done.push(name);
        } else {
            todo.push((name, finished));
        }
    }
    let left: Vec<&str> = todo.iter().map(|(n, _)| n.as_str()).collect();
    println!("{left:?} {done:?}");
}
```

```text
["b"] ["a", "c"]
```

</details>
