---
title: "Квиз: 01 · Основы и Cargo"
lang: ru
track: rust
kind: module
doc: quiz
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Квиз: 01 · Основы и Cargo

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `let x = 5; x = 6;`:

- A) Предупреждение
- B) Ошибка компиляции
- C) `x` станет 6
- D) Паника

<details><summary>Ответ</summary>

**B.** Нужно `mut`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `300_i32 as u8`:

- A) Паника
- B) Ошибка компиляции
- C) 44
- D) 255

<details><summary>Ответ</summary>

**C.** Берутся младшие 8 бит.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Тип литерала `10` без подсказок:

- A) `i64`
- B) `u32`
- C) `usize`
- D) `i32`

<details><summary>Ответ</summary>

**D.** Это значение по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `for i in 0..3` перебирает:

- A) 0, 1, 2
- B) 0, 1, 2, 3
- C) 1, 2, 3
- D) 1, 2

<details><summary>Ответ</summary>

**A.** Верхняя граница не включается.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `u8` 255 + 1 в `cargo build` (debug):

- A) Не определено
- B) Паника
- C) 0
- D) 255

<details><summary>Ответ</summary>

**B.** Проверки переполнения включены.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `255_u8.checked_add(1)`:

- A) 255
- B) Паника
- C) `None`
- D) `Some(0)`

<details><summary>Ответ</summary>

**C.** Переполнение выражено значением.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `7 % -2`:

- A) -1
- B) 3
- C) Ошибка
- D) 1

<details><summary>Ответ</summary>

**D.** Знак остатка — как у делимого.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `0.1 + 0.2 == 0.3`:

- A) `false`
- B) `true`
- C) Ошибка компиляции
- D) Паника

<details><summary>Ответ</summary>

**A.** Двоичное представление неточно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `-1.9_f64 as i32`:

- A) Паника
- B) -1
- C) -2
- D) 0

<details><summary>Ответ</summary>

**B.** Дробная часть отбрасывается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `size_of::<char>()`:

- A) 2
- B) 8
- C) 4
- D) 1

<details><summary>Ответ</summary>

**C.** `char` хранит любой скаляр Unicode.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Крейт на edition 2021 и зависимость на 2024:

- A) Не соберутся
- B) Требуют обновить крейт
- C) Работают только в release
- D) Работают вместе

<details><summary>Ответ</summary>

**D.** Редакция — свойство крейта.
→ [Экспертная теория](expert.ru.md)

</details>
