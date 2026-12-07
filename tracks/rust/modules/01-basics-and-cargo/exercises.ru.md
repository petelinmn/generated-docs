---
title: "Упражнения: 01 · Основы и Cargo"
lang: ru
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

# Упражнения: 01 · Основы и Cargo

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Перевод температуры

**Задача:** функция переводит целые градусы Цельсия в Фаренгейты как `f64`.

**Ожидаемый результат:** `-40 32 212`.

<details><summary>Подсказка</summary>

`f64::from`.

</details>

<details><summary>Решение</summary>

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

## 2. FizzBuzz через match

**Задача:** выведите числа 1–15, заменяя кратные 3, 5 и 15.

**Ожидаемый результат:** Строка, заканчивающаяся на `FizzBuzz`.

<details><summary>Подсказка</summary>

`match (n % 3, n % 5)`.

</details>

<details><summary>Решение</summary>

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

## 3. Фибоначчи без переполнения

**Задача:** найдите наибольшее число Фибоначчи, помещающееся в `u32`.

**Ожидаемый результат:** `2971215073`.

<details><summary>Подсказка</summary>

`checked_add` и `while let`.

</details>

<details><summary>Решение</summary>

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
