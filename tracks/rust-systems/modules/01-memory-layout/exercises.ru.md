---
title: "Упражнения: 01 · Память и размещение"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Память и размещение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Сжать запись

**Задача:** структура `repr(C)` занимает 32 байта. Переставьте поля так, чтобы стало 16.

<details>
<summary>Подсказка</summary>


От большего выравнивания к меньшему.


</details>

<details>
<summary>Решение</summary>


```rust
use std::mem::offset_of;

#[repr(C)]
struct Before {
    kind: u8,
    created: u64,
    deleted: bool,
    count: u32,
    shelf: u16,
}

#[repr(C)]
struct After { // from big to small
    created: u64,
    count: u32,
    shelf: u16,
    kind: u8,
    deleted: bool,
}

fn main() {
    println!("{} → {}", size_of::<Before>(), size_of::<After>());
    println!("the last field of After ends at {}", offset_of!(After, deleted) + 1);
}
```

```text
32 → 16
the last field of After ends at 16
```

Если `repr(C)` не нужен, Rust сделает это сам.


</details>

## 2. Сколько пустых байт

**Задача:** запись в файле должна начинаться с адреса, кратного 8. Напишите функцию, возвращающую число байт для дополнения.

<details>
<summary>Подсказка</summary>


Выравнивание — степень двойки, остаток от деления берётся через `&`.


</details>

<details>
<summary>Решение</summary>


```rust
/// Number of padding bytes to put after `len` bytes so that the next record is aligned.
const fn padding(len: usize, align: usize) -> usize {
    assert!(align.is_power_of_two());
    len.wrapping_neg() & (align - 1)
}

fn main() {
    for len in [0, 1, 7, 8, 13] {
        println!("{len} + {} = {}", padding(len, 8), len + padding(len, 8));
    }
}
```

```text
0 + 0 = 0
1 + 7 = 8
7 + 1 = 8
8 + 0 = 8
13 + 3 = 16
```

То же делает `len.next_multiple_of(8) - len`.


</details>

## 3. Оценить память

**Задача:** в хранилище 10 миллионов ключей по 12 букв и чисел `u64`. Сколько памяти займёт `Vec<(String, u64)>`? Что выбрать, чтобы сократить?

<details>
<summary>Подсказка</summary>


Заголовок строки, число, выделение в куче.


</details>

<details>
<summary>Решение</summary>

- Кортеж: 24 + 8 = 32 байта → 320 МБ.
- Текст: 12 байт, но обычный аллокатор округляет до 16 и больше и может хранить свой заголовок → около 160–320 МБ.

Итого 500–600 МБ и 10 миллионов выделений.

Лучше: все тексты в одном `Vec<u8>` (120 МБ), запись — `{ value: u64, start: u32, len: u32 }`, 16 байт (160 МБ). Итого 280 МБ и два выделения. Для коротких ключей есть готовые типы, хранящие текст внутри заголовка (`compact_str`).

</details>
