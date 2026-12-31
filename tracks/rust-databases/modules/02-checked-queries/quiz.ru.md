---
title: "Квиз: 02 · Проверка запросов при компиляции"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 02 · Проверка запросов при компиляции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Откуда `query!` узнаёт типы?

<details>
<summary>Ответ</summary>


Из базы по `DATABASE_URL` или из офлайн-данных. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Тип обнуляемого `text`?

<details>
<summary>Ответ</summary>


`Option<String>`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда обнаружится несуществующий столбец?

<details>
<summary>Ответ</summary>


При сборке. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как передать параметры макросу?

<details>
<summary>Ответ</summary>


Аргументами после текста. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что даёт `query_as!`?

<details>
<summary>Ответ</summary>


Заполнение своей структуры с проверкой. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что означает `"total!"`?

<details>
<summary>Ответ</summary>


Значение не `NULL`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как собрать проект без базы?

<details>
<summary>Ответ</summary>


Заранее сохранить `.sqlx`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Проверяется ли уникальность при сборке?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Выполняется ли запрос при сборке?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Можно ли назвать тип строки `query!`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
