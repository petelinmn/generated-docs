---
title: "Квиз: Пагинация и дизайн схемы"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Пагинация и дизайн схемы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое курсор?

<details><summary>Ответ</summary>

Метка позиции.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что в `pageInfo` примера?

<details><summary>Ответ</summary>

`hasNextPage` и `endCursor`.

</details>

## 3. 🟢 Кто разбирает курсор?

<details><summary>Ответ</summary>

Только сервер.

</details>

## 4. 🟢 С чего началась вторая страница?

<details><summary>Ответ</summary>

С Tea 3.

</details>

## 5. 🟡 Что случилось бы с offset?

<details><summary>Ответ</summary>

Tea 3 пропущен.

</details>

## 6. 🟡 Зачем читать лишнюю строку?

<details><summary>Ответ</summary>

Для `hasNextPage`.

</details>

## 7. 🟡 Когда offset допустим?

<details><summary>Ответ</summary>

Номера страниц и редкие изменения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: нет предела `first`

<details><summary>Ответ</summary>

Можно запросить всё.

</details>

## 9. 🔴 Как листать по цене?

<details><summary>Ответ</summary>

Курсор из цены и id.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему base64 не защита?

<details><summary>Ответ</summary>

Легко декодируется и подделывается.

</details>
