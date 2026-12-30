---
title: "Квиз: Федерация и развитие"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Федерация и развитие

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как убирают поле?

<details><summary>Ответ</summary>

Через устаревание.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `@deprecated`?

<details><summary>Ответ</summary>

Предупреждает.

</details>

## 3. 🟢 Почему `Float!` → `Float` ломает?

<details><summary>Ответ</summary>

Возможен `null`.

</details>

## 4. 🟢 Почему новый аргумент `locale: String!` ломает?

<details><summary>Ответ</summary>

Старые запросы его не передают.

</details>

## 5. 🟡 Как названо новое значение enum?

<details><summary>Ответ</summary>

Опасное.

</details>

## 6. 🟡 Что такое subgraph?

<details><summary>Ответ</summary>

Схема сервиса.

</details>

## 7. 🟡 Кто объединяет ответы?

<details><summary>Ответ</summary>

Роутер.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: удалить поле в одном PR с добавлением замены

<details><summary>Ответ</summary>

Клиенты не успеют перейти.

</details>

## 9. 🔴 Нужна ли федерация одной команде?

<details><summary>Ответ</summary>

Обычно нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спланируйте переименование

<details><summary>Ответ</summary>

Добавить, пометить, перевести клиентов, измерить, удалить.

</details>
