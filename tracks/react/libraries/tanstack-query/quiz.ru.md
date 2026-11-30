---
title: "Квиз: TanStack Query"
lang: ru
track: react
kind: library
doc: quiz
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# Квиз: TanStack Query

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что обязательно в ключе?

- A) Всё, от чего зависит запрос
- B) Только имя
- C) Время
- D) Ничего

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько запросов у двух компонентов с одним ключом?

- A) 2
- B) 1
- C) 4
- D) 0

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Сколько попыток по умолчанию у падающего запроса?

- A) 1
- B) 3
- C) 4
- D) Бесконечно

<details><summary>Ответ</summary>

**C.** Первая и три повтора. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Фоновое обновление: `status` и `isFetching`

<details><summary>Ответ</summary>

`success` и `true`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Где в оптимистичном обновлении делают снимок?

- A) `onMutate`
- B) `onSuccess`
- C) `queryFn`
- D) `onSettled`

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>
