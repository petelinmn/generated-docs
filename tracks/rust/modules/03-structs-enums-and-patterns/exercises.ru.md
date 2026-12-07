---
title: "Упражнения: 03 · Структуры, перечисления, шаблоны"
lang: ru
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

# Упражнения: 03 · Структуры, перечисления, шаблоны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Светофор

**Задача:** метод `next` возвращает следующий цвет.

**Ожидаемый результат:** `Green Yellow Red`.

<details><summary>Подсказка</summary>

`match self`.

</details>

<details><summary>Решение</summary>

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

## 2. Вычислитель

**Задача:** вычислите дерево выражения из чисел, сумм и произведений.

**Ожидаемый результат:** `14`.

<details><summary>Подсказка</summary>

Рекурсивный `enum` с `Box`.

</details>

<details><summary>Решение</summary>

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

## 3. Состояния заказа

**Задача:** смоделируйте заказ так, чтобы номер отправления существовал только у отправленного.

**Ожидаемый результат:** `new`, затем `shipped TR-1`.

<details><summary>Подсказка</summary>

Данные внутри варианта вместо `Option`-поля.

</details>

<details><summary>Решение</summary>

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
