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
updated: 2026-12-08
---

# Квиз: 05 · Обработка ошибок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `"x".parse::<i32>()` возвращает:

- A) `None`
- B) `Err`
- C) 0
- D) Панику

<details><summary>Ответ</summary>

**B.** Разбор — это `Result`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `?` в функции, возвращающей `()`:

- A) Игнорирует ошибку
- B) Работает
- C) Ошибка компиляции
- D) Паника при ошибке

<details><summary>Ответ</summary>

**C.** Некуда вернуть ошибку.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `Err("x").unwrap_or(5)`:

- A) `x`
- B) Паника
- C) `Err`
- D) 5

<details><summary>Ответ</summary>

**D.** Значение по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Неиспользованный `Result`:

- A) Предупреждение компилятора
- B) Паника при ошибке
- C) Ошибка компиляции всегда
- D) Ничего

<details><summary>Ответ</summary>

**A.** Тип помечен `#[must_use]`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `?` преобразует тип ошибки через:

- A) `Clone`
- B) `From`
- C) `Display`
- D) `Debug`

<details><summary>Ответ</summary>

**B.** Вызывается `From::from`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `{:#}` у `anyhow::Error`:

- A) Стек вызовов
- B) JSON
- C) Вся цепочка причин
- D) Только контекст

<details><summary>Ответ</summary>

**C.** Причины через двоеточие.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для библиотеки, где вызывающий различает ошибки:

- A) `String`
- B) `anyhow::Error`
- C) `panic!`
- D) Свой `enum`

<details><summary>Ответ</summary>

**D.** Варианты можно разобрать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `["1","x","y"]` в `Result<Vec<i32>,_>`:

- A) Первая ошибка
- B) Список всех ошибок
- C) `Ok([1])`
- D) Паника

<details><summary>Ответ</summary>

**A.** Обход прерывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 С `panic = "abort"` деструкторы при панике:

- A) Выполняются в другом потоке
- B) Не выполняются
- C) Выполняются
- D) Выполняются только для `Box`

<details><summary>Ответ</summary>

**B.** Процесс завершается сразу.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Паника в порождённом потоке:

- A) Игнорируется без следа
- B) Переходит в главный поток
- C) `join` вернёт `Err`
- D) Всегда завершает процесс

<details><summary>Ответ</summary>

**C.** Поток умирает, остальные живут.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Огромная структура в варианте ошибки:

- A) Не влияет на успех
- B) Запрещена
- C) Автоматически уходит в кучу
- D) Увеличивает каждый `Result`

<details><summary>Ответ</summary>

**D.** `enum` по размеру самого большого варианта.
→ [Экспертная теория](expert.ru.md)

</details>
