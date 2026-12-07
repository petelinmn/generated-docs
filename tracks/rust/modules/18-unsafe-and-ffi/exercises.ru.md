---
title: "Упражнения: 18 · Unsafe и FFI"
lang: ru
track: rust
kind: module
doc: exercises
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 18 · Unsafe и FFI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Сумма по указателю

**Задача:** напишите безопасную функцию, складывающую срез через арифметику указателей.

**Ожидаемый результат:** `10`.

<details><summary>Подсказка</summary>

`as_ptr().add(i)` при `i < len`.

</details>

<details><summary>Решение</summary>

```rust
fn sum(values: &[i32]) -> i32 {
    let start = values.as_ptr();
    let mut total = 0;
    for index in 0..values.len() {
        // SAFETY: index < len, so the element is inside the slice.
        total += unsafe { *start.add(index) };
    }
    total
}

fn main() {
    println!("{}", sum(&[1, 2, 3, 4]));
}
```

```text
10
```

</details>

## 2. Обёртка над strlen

**Задача:** сделайте безопасную функцию `c_length(&str)`, возвращающую `None` для строки с нулём внутри.

**Ожидаемый результат:** `Some(4) None`.

<details><summary>Подсказка</summary>

`CString::new(...).ok()?`.

</details>

<details><summary>Решение</summary>

```rust
use std::ffi::{CString, c_char};

unsafe extern "C" {
    fn strlen(text: *const c_char) -> usize;
}

fn c_length(text: &str) -> Option<usize> {
    let owned = CString::new(text).ok()?; // must stay alive during the call
    // SAFETY: nul-terminated and alive.
    Some(unsafe { strlen(owned.as_ptr()) })
}

fn main() {
    println!("{:?} {:?}", c_length("rust"), c_length("a\0b"));
}
```

```text
Some(4) None
```

</details>

## 3. Паника в код ошибки

**Задача:** экспортируемая функция деления возвращает `-1` вместо аварийного завершения.

**Ожидаемый результат:** `5 -1`.

<details><summary>Подсказка</summary>

`checked_div` лучше, чем `catch_unwind`.

</details>

<details><summary>Решение</summary>

```rust
#[unsafe(no_mangle)]
pub extern "C" fn divide(a: i32, b: i32) -> i32 {
    a.checked_div(b).unwrap_or(-1) // never panics, so nothing can cross the boundary
}

fn main() {
    println!("{} {}", divide(10, 2), divide(1, 0));
}
```

```text
5 -1
```

</details>
