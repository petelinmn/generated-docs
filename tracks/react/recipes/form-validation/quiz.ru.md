---
title: "Квиз: проверка форм"
lang: ru
track: react
kind: recipe
doc: quiz
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Квиз: проверка форм

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [production](advanced.ru.md) · 🔴 [масштаб](expert.ru.md).

## 1. 🟢 Что делает `safeParse` при неверных данных?

- A) Бросает исключение
- B) Возвращает `success: false`
- C) Исправляет данные
- D) Ничего не возвращает

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Во что `z.coerce.number()` превращает `''`?

- A) `NaN`
- B) `0`
- C) `undefined`
- D) `null`

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟡 Где обязательна проверка?

<details><summary>Ответ</summary>

На сервере. → [Production](advanced.ru.md)

</details>

## 4. 🔴 Достаточно ли асинхронной проверки уникальности email в форме?

<details><summary>Ответ</summary>

Нет: нужна уникальность в базе. → [Масштаб](expert.ru.md)

</details>
