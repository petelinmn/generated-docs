---
title: "Exercises: 19 · Performance and memory"
lang: en
track: rust
kind: module
doc: exercises
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 19 · Performance and memory

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. No needless allocations

**Task:** write a function returning the longest word as a `&str`.

**Expected result:** `allocation`.

<details><summary>Hint</summary>

`split_whitespace().max_by_key(...)`.

</details>

<details><summary>Solution</summary>

```rust
fn longest(text: &str) -> &str {
    text.split_whitespace()
        .max_by_key(|w| w.len())
        .unwrap_or("")
}

fn main() {
    println!("{}", longest("an allocation is slow"));
}
```

```text
allocation
```

</details>

## 2. Shrink an enum

**Task:** make `Message` take at most 16 bytes.

**Expected result:** `true`.

<details><summary>Hint</summary>

`Box<[u8; 256]>` for the large variant.

</details>

<details><summary>Solution</summary>

```rust
#[allow(dead_code)]
enum Message {
    Ping,
    Number(u64),
    Blob(Box<[u8; 256]>),
}

fn main() {
    println!("{}", size_of::<Message>() <= 16);
}
```

```text
true
```

</details>

## 3. A size known in advance

**Task:** collect squares into a vector with a single allocation and check the capacity.

**Expected result:** `100 100`.

<details><summary>Hint</summary>

`with_capacity` and `extend`.

</details>

<details><summary>Solution</summary>

```rust
fn main() {
    let mut squares = Vec::with_capacity(100);
    squares.extend((1..=100u64).map(|x| x * x));
    println!("{} {}", squares.len(), squares.capacity());
}
```

```text
100 100
```

</details>
