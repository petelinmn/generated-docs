---
title: "Квиз: 02 · Извлекатели и ответы"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# Квиз: 02 · Извлекатели и ответы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Откуда читает `Query`?

<details>
<summary>Ответ</summary>


Из строки запроса. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 JSON верен, но нет обязательного поля. Статус?

- A) 400
- B) 415
- C) 422
- D) 500

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 JSON без `content-type`?

<details>
<summary>Ответ</summary>


415. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как вернуть статус с заголовком и телом?

<details>
<summary>Ответ</summary>


Кортежем. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Какой трейт реализует извлекатель заголовка?

<details>
<summary>Ответ</summary>


`FromRequestParts`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Где стоит `Json` среди аргументов?

<details>
<summary>Ответ</summary>


Последним. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Лимит тела по умолчанию?

<details>
<summary>Ответ</summary>


2 МБ. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Что будет с лишними полями JSON?

<details>
<summary>Ответ</summary>


Пропускаются. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Какой статус при отсутствующем `Extension`?

<details>
<summary>Ответ</summary>


500. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Любой ли извлекатель можно обернуть в `Option`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
