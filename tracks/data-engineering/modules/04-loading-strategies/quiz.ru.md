---
title: "Квиз: Стратегии загрузки"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Квиз: Стратегии загрузки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое водяной знак?

- A) подпись файла
- B) граница уже загруженных данных
- C) тип индекса
- D) формат даты

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Видит ли запрос по `updated_at` жёсткое удаление?

<details><summary>Ответ</summary>

Нет: строки больше нет.

</details>

## 3. 🟢 Что делает upsert?

<details><summary>Ответ</summary>

Вставляет или обновляет по ключу.

</details>

## 4. 🟢 Когда уместна полная загрузка?

<details><summary>Ответ</summary>

Когда таблица мала и укладывается в окно.

</details>

## 5. 🟡 Почему потерялся заказ 4?

<details><summary>Ответ</summary>

Зафиксирован позже, с временем раньше отметки.

</details>

## 6. 🟡 Что делает загрузку с перекрытием безопасной?

<details><summary>Ответ</summary>

Upsert по ключу.

</details>

## 7. 🟡 Что выберете для неизменяемых событий с растущим `id`?

<details><summary>Ответ</summary>

Добавление по `id` с перекрытием и дедупликацией: значения `id` тоже фиксируются не по порядку.

</details>

## 8. 🟡 Найдите ошибку: отметка сохраняется до записи данных

<details><summary>Ответ</summary>

При сбое данные пропущены навсегда.

</details>

## 9. 🔴 Почему остановленный потребитель CDC опасен для источника?

<details><summary>Ответ</summary>

Слот удерживает журнал, диск заполняется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Сумма в хранилище меньше, чем в источнике. Как искать?

<details><summary>Ключевые пункты ответа</summary>

- сверить по периодам и найти ключи;
- поздние фиксации, строки без обновления `updated_at`;
- соединения и фильтры преобразования;
- backfill и защита от повторения.

</details>
