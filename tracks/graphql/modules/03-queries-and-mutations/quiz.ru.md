---
title: "Квиз: Запросы и мутации"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Запросы и мутации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как объявить переменную?

<details><summary>Ответ</summary>

`($id: ID!)` в заголовке операции.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое фрагмент?

<details><summary>Ответ</summary>

Набор полей.

</details>

## 3. 🟢 Для чего алиас?

<details><summary>Ответ</summary>

Два вызова одного поля.

</details>

## 4. 🟢 Какое `quantity` получил первый заказ?

<details><summary>Ответ</summary>

1.

</details>

## 5. 🟡 Где отказ при `quantity: 0`?

<details><summary>Ответ</summary>

В `userErrors`.

</details>

## 6. 🟡 Вызывался ли резолвер без `item`?

<details><summary>Ответ</summary>

Нет.

</details>

## 7. 🟡 Почему `second` равен `null`?

<details><summary>Ответ</summary>

Второй заказ не создан.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: мутация возвращает `Boolean`

<details><summary>Ответ</summary>

Клиент не получает объект и причину.

</details>

## 9. 🔴 Что будет при сбое второй мутации в документе?

<details><summary>Ответ</summary>

Первая останется выполненной.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте отмену заказа

<details><summary>Ответ</summary>

`cancelOrder(input)` → payload с заказом и `userErrors`, ключ идемпотентности.

</details>
