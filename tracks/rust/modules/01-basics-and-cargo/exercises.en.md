---
title: "Exercises: 01 · Basics and Cargo"
lang: en
track: rust
kind: module
doc: exercises
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 01 · Basics and Cargo

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Temperature conversion

**Task:** a function converting integer Celsius to Fahrenheit as `f64`.

**Expected result:** `-40 32 212`.

<details><summary>Hint</summary>

`f64::from`.

</details>

<details><summary>Solution</summary>

```rust
fn to_fahrenheit(c: i32) -> f64 {
    f64::from(c) * 9.0 / 5.0 + 32.0
}

fn main() {
    for c in [-40, 0, 100] {
        print!("{} ", to_fahrenheit(c));
    }
    println!();
}
```

```text
-40 32 212 
```

</details>

## 2. FizzBuzz with match

**Task:** print 1–15 replacing multiples of 3, 5 and 15.

**Expected result:** A line ending in `FizzBuzz`.

<details><summary>Hint</summary>

`match (n % 3, n % 5)`.

</details>

<details><summary>Solution</summary>

```rust
fn main() {
    for n in 1..=15 {
        match (n % 3, n % 5) {
            (0, 0) => print!("FizzBuzz "),
            (0, _) => print!("Fizz "),
            (_, 0) => print!("Buzz "),
            _ => print!("{n} "),
        }
    }
    println!();
}
```

```text
1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz 
```

</details>

## 3. Fibonacci without overflow

**Task:** find the largest Fibonacci number that fits in a `u32`.

**Expected result:** `2971215073`.

<details><summary>Hint</summary>

`checked_add` and `while let`.

</details>

<details><summary>Solution</summary>

```rust
fn main() {
    let (mut a, mut b) = (0_u32, 1_u32);
    while let Some(next) = a.checked_add(b) {
        (a, b) = (b, next);
    }
    println!("{b}");
}
```

```text
2971215073
```

</details>
