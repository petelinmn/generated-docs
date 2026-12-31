---
title: "Квиз: 01 · sqlx: запросы и пул"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 01 · sqlx: запросы и пул

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как передать значение в запрос?

<details>
<summary>Ответ</summary>


`bind`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт `fetch_optional` без строк?

- A) ошибку
- B) `Ok(None)`
- C) пустой вектор
- D) панику

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Тип для `bigserial`?

<details>
<summary>Ответ</summary>


`i64`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Сколько пулов нужно приложению?

<details>
<summary>Ответ</summary>


Обычно один на базу. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как узнать число изменённых строк?

<details>
<summary>Ответ</summary>


`rows_affected` после `execute`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Код нарушения уникальности?

<details>
<summary>Ответ</summary>


`23505`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что при исчерпанном пуле?

<details>
<summary>Ответ</summary>


`PoolTimedOut` по истечении `acquire_timeout`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Как выразить `IN` со списком?

<details>
<summary>Ответ</summary>


`= ANY($1)`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Можно ли передать `u32`?

<details>
<summary>Ответ</summary>


Напрямую нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что читает `NULL`?

<details>
<summary>Ответ</summary>


`Option<T>`. → [Экспертная теория](expert.ru.md)


</details>
