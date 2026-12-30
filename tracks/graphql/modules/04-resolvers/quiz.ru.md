---
title: "Квиз: Резолверы"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Резолверы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что получает резолвер первым аргументом?

<details><summary>Ответ</summary>

Значение родителя.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где лежат общие для запроса объекты?

<details><summary>Ответ</summary>

В context.

</details>

## 3. 🟢 Какой резолвер вызвался первым в примере?

<details><summary>Ответ</summary>

`products`.

</details>

## 4. 🟢 Что стало с отзывами чёрного чая?

<details><summary>Ответ</summary>

`null` и ошибка.

</details>

## 5. 🟡 Почему оба `start` раньше `end`?

<details><summary>Ответ</summary>

Соседи выполняются одновременно.

</details>

## 6. 🟡 Что показывает `path`?

<details><summary>Ответ</summary>

Где ошибка.

</details>

## 7. 🟡 Нужен ли резолвер для `Review.text`?

<details><summary>Ответ</summary>

Нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: кеш в модуле на все запросы

<details><summary>Ответ</summary>

Утечка чужих и устаревших данных.

</details>

## 9. 🔴 Как не пропустить внутренние сообщения клиенту?

<details><summary>Ответ</summary>

Маскировать неожиданные ошибки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что поставить для поля из ненадёжного сервиса?

<details><summary>Ответ</summary>

Nullable-тип.

</details>
