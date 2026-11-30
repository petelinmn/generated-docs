---
title: "Квиз: платёжная система"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Квиз: платёжная система

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Каким типом хранить деньги?

- A) `double`
- B) целые минимальные единицы
- C) `float`
- D) строка с форматом

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тот же ключ идемпотентности с другой суммой — это

<details><summary>Ответ</summary>

Ошибка клиента: запрос отклоняют. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как исправляют ошибочную проводку?

<details><summary>Ответ</summary>

Сторнирующей операцией, а не правкой. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Провайдер не ответил за таймаут. Состояние?

- A) Отказ
- B) Успех
- C) Неизвестно
- D) Удалить платёж

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Зачем сверка?

<details><summary>Ответ</summary>

Найти расхождения, которые не поймали онлайн-механизмы. → [Экспертная теория](expert.ru.md)

</details>
