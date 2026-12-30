---
title: "Квиз: Схема и типы"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Схема и типы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой тип может быть `null` по умолчанию?

<details><summary>Ответ</summary>

Любой без `!`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выбрать для статуса заказа?

<details><summary>Ответ</summary>

`enum`.

</details>

## 3. 🟢 Как выбрать поле только у `Tea`?

<details><summary>Ответ</summary>

`... on Tea`.

</details>

## 4. 🟢 Есть ли у union общие поля?

<details><summary>Ответ</summary>

Нет.

</details>

## 5. 🟡 Что вернёт `partly` из примера?

<details><summary>Ответ</summary>

`["a", null]`.

</details>

## 6. 🟡 Почему `data` стала `null`?

<details><summary>Ответ</summary>

Все уровни non-null.

</details>

## 7. 🟡 Что показывает `path` ошибки?

<details><summary>Ответ</summary>

Место в ответе.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: `price: Float!` для денег

<details><summary>Ответ</summary>

Неточность двоичных дробей.

</details>

## 9. 🔴 Что обнулится, если `me.avatar: String!` не нашёлся, а `me: User`?

<details><summary>Ответ</summary>

`me` целиком.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Когда interface лучше union?

<details><summary>Ответ</summary>

Когда клиенту нужны общие поля.

</details>
