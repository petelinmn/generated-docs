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
updated: 2026-12-07
---

# Квиз: 01 · Основы и Cargo

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `300_i32 as u8`:

- A) Ошибка компиляции
- B) 44
- C) 255
- D) Паника

<details><summary>Ответ</summary>

**B.** Берутся младшие 8 бит.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тип литерала `10` без подсказок:

- A) `u32`
- B) `usize`
- C) `i32`
- D) `i64`

<details><summary>Ответ</summary>

**C.** Это значение по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `for i in 0..3` перебирает:

- A) 0, 1, 2, 3
- B) 1, 2, 3
- C) 1, 2
- D) 0, 1, 2

<details><summary>Ответ</summary>

**D.** Верхняя граница не включается.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `u8` 255 + 1 в `cargo build` (debug):

- A) Паника
- B) 0
- C) 255
- D) Не определено

<details><summary>Ответ</summary>

**A.** Проверки переполнения включены.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `255_u8.checked_add(1)`:

- A) Паника
- B) `None`
- C) `Some(0)`
- D) 255

<details><summary>Ответ</summary>

**B.** Переполнение выражено значением.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `7 % -2`:

- A) 3
- B) Ошибка
- C) 1
- D) -1

<details><summary>Ответ</summary>

**C.** Знак остатка — как у делимого.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `0.1 + 0.2 == 0.3`:

- A) `true`
- B) Ошибка компиляции
- C) Паника
- D) `false`

<details><summary>Ответ</summary>

**D.** Двоичное представление неточно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `-1.9_f64 as i32`:

- A) -1
- B) -2
- C) 0
- D) Паника

<details><summary>Ответ</summary>

**A.** Дробная часть отбрасывается.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `size_of::<char>()`:

- A) 8
- B) 4
- C) 1
- D) 2

<details><summary>Ответ</summary>

**B.** `char` хранит любой скаляр Unicode.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Крейт на edition 2021 и зависимость на 2024:

- A) Требуют обновить крейт
- B) Работают только в release
- C) Работают вместе
- D) Не соберутся

<details><summary>Ответ</summary>

**C.** Редакция — свойство крейта.
→ [Экспертная теория](expert.ru.md)

</details>
