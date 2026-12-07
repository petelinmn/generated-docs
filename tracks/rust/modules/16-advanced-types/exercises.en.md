---
title: "Exercises: 16 · Advanced type system"
lang: en
track: rust
kind: module
doc: exercises
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 16 · Advanced type system

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Units of measure

**Task:** make `Meters` and `Feet` with a conversion and addition of meters.

**Expected result:** `13.048`.

<details><summary>Hint</summary>

`From<Feet> for Meters` and `Add`.

</details>

<details><summary>Solution</summary>

```rust
use std::ops::Add;

#[derive(Clone, Copy)]
struct Meters(f64);

#[derive(Clone, Copy)]
struct Feet(f64);

impl From<Feet> for Meters {
    fn from(feet: Feet) -> Self {
        Meters(feet.0 * 0.3048)
    }
}

impl Add for Meters {
    type Output = Meters;

    fn add(self, other: Meters) -> Meters {
        Meters(self.0 + other.0)
    }
}

fn main() {
    let total = Meters(10.0) + Meters::from(Feet(10.0));
    println!("{:.3}", total.0);
}
```

```text
13.048
```

</details>

## 2. A builder with a required field

**Task:** `build` must exist only after `url`.

**Expected result:** `GET http://example.com`.

<details><summary>Hint</summary>

Two types: without and with the URL.

</details>

<details><summary>Solution</summary>

```rust
struct Builder;

struct WithUrl(String);

impl Builder {
    fn url(self, url: &str) -> WithUrl {
        WithUrl(url.to_string())
    }
}

impl WithUrl {
    fn build(self) -> String {
        format!("GET {}", self.0)
    }
}

fn main() {
    println!("{}", Builder.url("http://example.com").build());
}
```

```text
GET http://example.com
```

</details>

## 3. A heterogeneous registry

**Task:** store values of different types as `Box<dyn Any>` and add up only the `i32` ones.

**Expected result:** `42`.

<details><summary>Hint</summary>

`filter_map` with `downcast_ref`.

</details>

<details><summary>Solution</summary>

```rust
use std::any::Any;

fn main() {
    let items: Vec<Box<dyn Any>> = vec![Box::new(40i32), Box::new("text"), Box::new(2i32)];
    let total: i32 = items
        .iter()
        .filter_map(|item| item.downcast_ref::<i32>())
        .sum();
    println!("{total}");
}
```

```text
42
```

</details>
