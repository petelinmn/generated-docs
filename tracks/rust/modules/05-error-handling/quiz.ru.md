---
title: "Квиз: 05 · Обработка ошибок"
lang: ru
track: rust
kind: module
doc: quiz
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-07
---

# Квиз: 05 · Обработка ошибок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `?` в функции, возвращающей `()`:

- A) Работает
- B) Ошибка компиляции
- C) Паника при ошибке
- D) Игнорирует ошибку

<details><summary>Ответ</summary>

**B.** Некуда вернуть ошибку.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `Err("x").unwrap_or(5)`:

- A) Паника
- B) `Err`
- C) 5
- D) `x`

<details><summary>Ответ</summary>

**C.** Значение по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Неиспользованный `Result`:

- A) Паника при ошибке
- B) Ошибка компиляции всегда
- C) Ничего
- D) Предупреждение компилятора

<details><summary>Ответ</summary>

**D.** Тип помечен `#[must_use]`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `?` преобразует тип ошибки через:

- A) `From`
- B) `Display`
- C) `Debug`
- D) `Clone`

<details><summary>Ответ</summary>

**A.** Вызывается `From::from`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `{:#}` у `anyhow::Error`:

- A) JSON
- B) Вся цепочка причин
- C) Только контекст
- D) Стек вызовов

<details><summary>Ответ</summary>

**B.** Причины через двоеточие.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Для библиотеки, где вызывающий различает ошибки:

- A) `anyhow::Error`
- B) `panic!`
- C) Свой `enum`
- D) `String`

<details><summary>Ответ</summary>

**C.** Варианты можно разобрать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `["1","x","y"]` в `Result<Vec<i32>,_>`:

- A) Список всех ошибок
- B) `Ok([1])`
- C) Паника
- D) Первая ошибка

<details><summary>Ответ</summary>

**D.** Обход прерывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 С `panic = "abort"` деструкторы при панике:

- A) Не выполняются
- B) Выполняются
- C) Выполняются только для `Box`
- D) Выполняются в другом потоке

<details><summary>Ответ</summary>

**A.** Процесс завершается сразу.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Паника в порождённом потоке:

- A) Переходит в главный поток
- B) `join` вернёт `Err`
- C) Всегда завершает процесс
- D) Игнорируется без следа

<details><summary>Ответ</summary>

**B.** Поток умирает, остальные живут.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Огромная структура в варианте ошибки:

- A) Запрещена
- B) Автоматически уходит в кучу
- C) Увеличивает каждый `Result`
- D) Не влияет на успех

<details><summary>Ответ</summary>

**C.** `enum` по размеру самого большого варианта.
→ [Экспертная теория](expert.ru.md)

</details>
