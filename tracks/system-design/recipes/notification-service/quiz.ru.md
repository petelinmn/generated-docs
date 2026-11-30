---
title: "Квиз: сервис уведомлений"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Квиз: сервис уведомлений

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой код ответа у приёма?

- A) 200
- B) 202
- C) 204
- D) 302

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что защищает от повторной отправки запроса клиентом?

<details><summary>Ответ</summary>

Ключ идемпотентности. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Что повторять?

- A) Все ошибки
- B) Только временные
- C) Только неверные адреса
- D) Ничего

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Найдите проблему: одна очередь для кодов входа и рассылки.

<details><summary>Ответ</summary>

Коды встанут за миллионами писем. Разделить очереди. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Провайдер принял, ответ потерян. Что делать?

<details><summary>Ответ</summary>

Исход неизвестен: повторить с тем же ключом, если провайдер поддерживает, иначе выбрать между дублем и потерей. → [Экспертная теория](expert.ru.md)

</details>
