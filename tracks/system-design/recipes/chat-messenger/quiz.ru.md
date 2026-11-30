---
title: "Квиз: мессенджер"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: chat-messenger
part: 3
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Квиз: мессенджер

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где нужен единый порядок?

- A) Во всей системе
- B) Внутри чата
- C) Внутри устройства
- D) Нигде

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Зачем `clientId`?

<details><summary>Ответ</summary>

Чтобы повторная отправка не создала дубль. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Что раньше: сохранить или доставить?

<details><summary>Ответ</summary>

Сохранить. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Пришли отметки «прочитано до 5», затем «до 3». Итог?

- A) 3
- B) 5
- C) 8
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Водяной знак только растёт. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Клиент получил сообщения 1 и 3. Что дальше?

<details><summary>Ответ</summary>

Показать 1, придержать 3 и запросить всё после 1. → [Экспертная теория](expert.ru.md)

</details>
