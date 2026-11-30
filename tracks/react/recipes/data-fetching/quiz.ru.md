---
title: "Квиз: загрузка данных"
lang: ru
track: react
kind: recipe
doc: quiz
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Квиз: загрузка данных

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [production](advanced.ru.md) · 🔴 [масштаб](expert.ru.md).

## 1. 🟢 `fetch` при ответе 500

- A) Отклоняется
- B) Выполняется, `ok` равно `false`
- C) Повторяется
- D) Зависает

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Что делает очистка эффекта в рецепте?

<details><summary>Ответ</summary>

Отменяет предыдущий запрос. → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟡 Найдите ошибку: `useEffect(async () => { ... }, [])`

<details><summary>Ответ</summary>

Колбэк возвращает промис вместо функции очистки. → [Production](advanced.ru.md)

</details>

## 4. 🔴 Что такое водопад запросов?

<details><summary>Ответ</summary>

Последовательные зависимые по времени загрузки, задержки складываются. → [Масштаб](expert.ru.md)

</details>
