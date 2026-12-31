---
title: "Квиз: 01 · axum, hyper и Tower"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# Квиз: 01 · axum, hyper и Tower

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто разбирает байты HTTP?

<details>
<summary>Ответ</summary>


hyper. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как записать параметр пути в axum 0.8?

- A) `:id`
- B) `{id}`
- C) `<id>`
- D) `*id`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `GET /products/abc` при `Path<u32>`?

<details>
<summary>Ответ</summary>


400, обработчик не вызывается. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `DELETE` на путь с одним `get`?

<details>
<summary>Ответ</summary>


405. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как проверить приложение без порта?

<details>
<summary>Ответ</summary>


`oneshot`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 В каком порядке слои видят ответ?

<details>
<summary>Ответ</summary>


Обратном порядку запроса. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Какой маршрут обслуживает `HEAD`?

<details>
<summary>Ответ</summary>


`GET`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Действует ли `layer` на маршрут, добавленный после него?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Что означает `{*path}`?

<details>
<summary>Ответ</summary>


Остаток пути целиком. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Сколько аргументов может иметь обработчик?

<details>
<summary>Ответ</summary>


До 16. → [Экспертная теория](expert.ru.md)


</details>
