---
title: "Квиз: сервис такси"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Квиз: сервис такси

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какова главная нагрузка?

- A) Заказы
- B) Обновления положения
- C) Регистрации
- D) Отчёты

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему смотрят соседние клетки?

<details><summary>Ответ</summary>

Водитель за границей клетки может быть ближе. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Водитель не ответил на предложение. Что дальше?

<details><summary>Ответ</summary>

Срок истекает, заказ предлагают следующему. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🔴 Нужно ли надёжно хранить текущие положения?

<details><summary>Ответ</summary>

Нет: они приходят заново за несколько интервалов. → [Экспертная теория](expert.ru.md)

</details>
