---
title: "Квиз: Основы GraphQL"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Основы GraphQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кто выбирает поля ответа?

<details><summary>Ответ</summary>

Клиент.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что описывает схема?

<details><summary>Ответ</summary>

Типы и операции.

</details>

## 3. 🟢 Что будет при запросе несуществующего поля?

<details><summary>Ответ</summary>

Ошибка проверки без `data`.

</details>

## 4. 🟢 Что вернёт `product(id: "9")` в примере?

<details><summary>Ответ</summary>

`null` без ошибки.

</details>

## 5. 🟡 Какой код HTTP был у ошибочного запроса в примере?

<details><summary>Ответ</summary>

200.

</details>

## 6. 🟡 Можно ли запросить объект без выбора полей?

<details><summary>Ответ</summary>

Нет.

</details>

## 7. 🟡 Для чего `variables`?

<details><summary>Ответ</summary>

Передавать значения отдельно от текста.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: клиент проверяет только `response.ok`

<details><summary>Ответ</summary>

Пропустит `errors`.

</details>

## 9. 🔴 Почему HTTP-кеш GraphQL сложнее, чем REST?

<details><summary>Ответ</summary>

Один адрес и `POST`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Когда GraphQL не стоит выбирать?

<details><summary>Ответ</summary>

Простой API, файлы, опора на HTTP-кеш.

</details>
