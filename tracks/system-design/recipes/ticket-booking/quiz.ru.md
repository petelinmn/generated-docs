---
title: "Квиз: бронирование"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Квиз: бронирование

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Найдите ошибку: прочитали «свободно», потом отдельным запросом записали бронь.

<details><summary>Ответ</summary>

Между чтением и записью место заберёт другой. Нужна атомарная операция. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что с удержанием после срока?

- A) Остаётся навсегда
- B) Место считается свободным
- C) Билет выдаётся
- D) Удаляется зал

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Запись с устаревшей версией

<details><summary>Ответ</summary>

Отклоняется; нужно перечитать и повторить. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Зачем очередь ожидания?

<details><summary>Ответ</summary>

Впускать столько покупателей, сколько выдержит система, и по порядку. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Деньги списаны, удержание истекло. Что делать?

<details><summary>Ответ</summary>

Вернуть деньги автоматически; а лучше проектировать так, чтобы списывать после подтверждения места. → [Экспертная теория](expert.ru.md)

</details>
