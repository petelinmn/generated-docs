---
title: "Упражнения: 05 · Обработка ошибок"
lang: ru
track: rust
kind: module
doc: exercises
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-07
---

# Упражнения: 05 · Обработка ошибок

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Безопасное деление

**Задача:** функция делит два числа из строк и возвращает свой `enum` ошибок.

**Ожидаемый результат:** `Ok(4)`, `Err(Zero)`, `Err(Parse)`.

<details><summary>Подсказка</summary>

`map_err` и `checked_div`.

</details>

<details><summary>Решение</summary>

```rust
#[derive(Debug)]
enum DivError {
    Parse,
    Zero,
}

fn divide(a: &str, b: &str) -> Result<i32, DivError> {
    let a: i32 = a.parse().map_err(|_| DivError::Parse)?;
    let b: i32 = b.parse().map_err(|_| DivError::Parse)?;
    a.checked_div(b).ok_or(DivError::Zero)
}

fn main() {
    println!(
        "{:?} {:?} {:?}",
        divide("8", "2"),
        divide("1", "0"),
        divide("a", "1")
    );
}
```

```text
Ok(4) Err(Zero) Err(Parse)
```

</details>

## 2. Все ошибки формы

**Задача:** проверьте имя и возраст и верните все нарушения сразу.

**Ожидаемый результат:** Две строки ошибок.

<details><summary>Подсказка</summary>

Накапливайте в `Vec`.

</details>

<details><summary>Решение</summary>

```rust
fn validate(name: &str, age: u32) -> Result<(), Vec<&'static str>> {
    let mut errors = Vec::new();
    if name.is_empty() {
        errors.push("name is required");
    }
    if age < 18 {
        errors.push("must be an adult");
    }
    if errors.is_empty() {
        Ok(())
    } else {
        Err(errors)
    }
}

fn main() {
    println!("{:?}", validate("Ann", 30));
    println!("{:?}", validate("", 5));
}
```

```text
Ok(())
Err(["name is required", "must be an adult"])
```

</details>

## 3. Повтор с лимитом

**Задача:** повторяйте операцию до трёх раз и верните последнюю ошибку.

**Ожидаемый результат:** `Ok(3)` и `Err("attempt 3")`.

<details><summary>Подсказка</summary>

Обобщённая функция с `FnMut`.

</details>

<details><summary>Решение</summary>

```rust
fn retry<T, E>(times: u32, mut op: impl FnMut(u32) -> Result<T, E>) -> Result<T, E> {
    let mut attempt = 1;
    loop {
        match op(attempt) {
            Err(_) if attempt < times => attempt += 1,
            result => return result,
        }
    }
}

fn main() {
    let ok: Result<u32, String> = retry(3, |n| {
        if n == 3 {
            Ok(n)
        } else {
            Err(format!("attempt {n}"))
        }
    });
    let failed: Result<u32, String> = retry(3, |n| Err(format!("attempt {n}")));
    println!("{ok:?} {failed:?}");
}
```

```text
Ok(3) Err("attempt 3")
```

</details>
