---
title: "Квиз: Подписки"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Подписки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что возвращает `subscribe`?

<details><summary>Ответ</summary>

Асинхронный поток ответов.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько сообщений получил клиент?

<details><summary>Ответ</summary>

Два.

</details>

## 3. 🟢 Почему не три?

<details><summary>Ответ</summary>

Заказ 2 отфильтрован.

</details>

## 4. 🟢 Когда поток закончился?

<details><summary>Ответ</summary>

После `DELIVERED`.

</details>

## 5. 🟡 Что показывает `listeners left: 0`?

<details><summary>Ответ</summary>

Подписка на шину снята.

</details>

## 6. 🟡 Что нужно при нескольких серверах?

<details><summary>Ответ</summary>

Общая шина.

</details>

## 7. 🟡 Сохраняются ли прошлые события?

<details><summary>Ответ</summary>

Нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: права проверяются только при подключении

<details><summary>Ответ</summary>

Они могли измениться.

</details>

## 9. 🔴 Когда выбрать SSE?

<details><summary>Ответ</summary>

Поток только от сервера.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как не потерять изменения при переподключении?

<details><summary>Ответ</summary>

Подписаться и перечитать состояние.

</details>
