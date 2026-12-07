---
title: "Exercises: 03 · Structs, enums and patterns"
lang: en
track: rust
kind: module
doc: exercises
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 03 · Structs, enums and patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A traffic light

**Task:** a `next` method returns the following colour.

**Expected result:** `Green Yellow Red`.

<details><summary>Hint</summary>

`match self`.

</details>

<details><summary>Solution</summary>

```rust
#[derive(Debug, Clone, Copy)]
enum Light {
    Red,
    Yellow,
    Green,
}

impl Light {
    fn next(self) -> Self {
        match self {
            Light::Red => Light::Green,
            Light::Green => Light::Yellow,
            Light::Yellow => Light::Red,
        }
    }
}

fn main() {
    let mut light = Light::Red;
    for _ in 0..3 {
        light = light.next();
        print!("{light:?} ");
    }
    println!();
}
```

```text
Green Yellow Red 
```

</details>

## 2. An evaluator

**Task:** evaluate an expression tree of numbers, sums and products.

**Expected result:** `14`.

<details><summary>Hint</summary>

A recursive `enum` with `Box`.

</details>

<details><summary>Solution</summary>

```rust
enum Expr {
    Num(i64),
    Add(Box<Expr>, Box<Expr>),
    Mul(Box<Expr>, Box<Expr>),
}

fn eval(e: &Expr) -> i64 {
    match e {
        Expr::Num(n) => *n,
        Expr::Add(a, b) => eval(a) + eval(b),
        Expr::Mul(a, b) => eval(a) * eval(b),
    }
}

fn main() {
    use Expr::{Add, Mul, Num};
    let e = Add(
        Box::new(Num(2)),
        Box::new(Mul(Box::new(Num(3)), Box::new(Num(4)))),
    );
    println!("{}", eval(&e));
}
```

```text
14
```

</details>

## 3. Order states

**Task:** model an order so that a tracking number exists only for a shipped one.

**Expected result:** `new`, then `shipped TR-1`.

<details><summary>Hint</summary>

Data inside the variant instead of an `Option` field.

</details>

<details><summary>Solution</summary>

```rust
enum Order {
    New,
    Shipped { tracking: String },
}

fn describe(o: &Order) -> String {
    match o {
        Order::New => "new".into(),
        Order::Shipped { tracking } => format!("shipped {tracking}"),
    }
}

fn main() {
    let mut order = Order::New;
    println!("{}", describe(&order));
    order = Order::Shipped {
        tracking: "TR-1".into(),
    };
    println!("{}", describe(&order));
}
```

```text
new
shipped TR-1
```

</details>
