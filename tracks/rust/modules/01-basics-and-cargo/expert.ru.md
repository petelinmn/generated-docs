---
title: "01 · Основы и Cargo: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 01 · Основы и Cargo: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Скалярные типы

| Тип | Размер | Замечание |
|---|---|---|
| `i8`…`i128`, `u8`…`u128` | 1–16 байт | `i32` — тип целых по умолчанию |
| `isize`, `usize` | размер указателя | индексы и длины — `usize` |
| `f32`, `f64` | 4 и 8 байт | по умолчанию `f64` |
| `bool` | 1 байт | только `true` и `false`, не число |
| `char` | 4 байта | Unicode scalar value, не байт |
| `()` | 0 | «пустое» значение |
| `!` | — | «никогда не возвращается» |

С Rust 1.100 тип `!` (never) — полноправный тип: можно писать, например, `Option<!>`; раньше он допускался только как тип результата функции.

## Выражения и расходящиеся ветви

`panic!`, `return`, `break`, `continue` и бесконечный `loop` имеют тип `!`, который подходит любому типу. Поэтому можно писать:

```rust
let n: i32 = match text.parse() {
    Ok(v) => v,
    Err(_) => return,
};
```

То же короче записывает `let … else`:

```rust
let Ok(n) = text.parse::<i32>() else {
    return;
};
```

## Редакции языка

Редакция (edition: 2015, 2018, 2021, 2024) задаётся для крейта и позволяет менять синтаксис и умолчания без поломки старого кода. Крейты разных редакций свободно работают вместе. Переход помогает выполнить `cargo fix --edition`. Новые версии компилятора выходят каждые шесть недель.

> ⚠️ Проверить: 

## Целые литералы и вывод типа

- Суффикс задаёт тип: `10u64`, `1.5f32`; `_` разделяет разряды.
- Префиксы: `0x`, `0o`, `0b`; `b'A'` — байт типа `u8`.
- Тип выводится по использованию внутри функции; параметры и результаты функций пишутся явно.
- Целый литерал не становится вещественным: `let x: f64 = 1;` — ошибка, нужно `1.0`.

## Вопросы с собеседований

<details><summary>1. Чем затенение отличается от `mut`?</summary>

Затенение создаёт новую переменную.

→ [основы](basics.ru.md#переменные)

</details>

<details><summary>2. Есть ли неявные числовые преобразования?</summary>

Нет.

→ [основы](basics.ru.md#типы)

</details>

<details><summary>3. Что делает `;` в конце функции?</summary>

Значением блока становится `()`.

→ [основы](basics.ru.md#функции-и-выражения)

</details>

<details><summary>4. Как вернуть значение из `loop`?</summary>

`break значение`.

→ [основы](basics.ru.md#циклы)

</details>

<details><summary>5. Что будет без полного покрытия в `match`?</summary>

Ошибка компиляции.

→ [основы](basics.ru.md#match)

</details>

<details><summary>6. Что делает переполнение в debug и release?</summary>

Паника и перенос по модулю соответственно.

→ [продвинутая](advanced.ru.md#переполнение)

</details>

<details><summary>7. Как округляет целое деление?</summary>

К нулю.

→ [продвинутая](advanced.ru.md#вещественные-числа-и-деление)

</details>

<details><summary>8. Чем `const` отличается от `static`?</summary>

`const` подставляется, `static` имеет адрес.

→ [продвинутая](advanced.ru.md#const-и-static)

</details>

<details><summary>9. Почему `return` можно писать в ветви `match`?</summary>

У него тип `!`.

→ [эксперт](expert.ru.md#выражения-и-расходящиеся-ветви)

</details>

<details><summary>10. Зачем редакции?</summary>

Менять язык без поломки старого кода.

→ [эксперт](expert.ru.md#редакции-языка)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [Основы Go](../../../golang/modules/01-basics-and-toolchain/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [The Book: common programming concepts](https://doc.rust-lang.org/book/ch03-00-common-programming-concepts.html)
- [Reference: numeric types](https://doc.rust-lang.org/reference/types/numeric.html)
- [Reference: type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)
- [std::fmt](https://doc.rust-lang.org/std/fmt/)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Edition Guide](https://doc.rust-lang.org/edition-guide/)
