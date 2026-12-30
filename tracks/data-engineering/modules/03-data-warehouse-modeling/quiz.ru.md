---
title: "Квиз: Моделирование хранилища"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Квиз: Моделирование хранилища

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что лежит в таблице фактов?

- A) описания товаров
- B) события с числами
- C) настройки
- D) копии источника

<details><summary>Ответ</summary>

**B.** Описания — в измерениях.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что определяют первым?

<details><summary>Ответ</summary>

Зерно после выбора процесса.

</details>

## 3. 🟢 Как выглядит звезда?

<details><summary>Ответ</summary>

Факт в центре, измерения вокруг.

</details>

## 4. 🟢 Что делает SCD 1?

<details><summary>Ответ</summary>

Перезаписывает значение.

</details>

## 5. 🟡 Анна переехала. Как сохранить отчёты за прошлое?

<details><summary>Ответ</summary>

SCD 2.

</details>

## 6. 🟡 Почему получилось 140 вместо 75?

<details><summary>Ответ</summary>

Соединение по `customer_id` совпало с двумя версиями и умножило строки.

</details>

## 7. 🟡 Можно ли складывать остатки склада за все дни месяца?

<details><summary>Ответ</summary>

Нет: остаток неаддитивен по времени.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: факт с `customer_key = NULL`

<details><summary>Ответ</summary>

Внутреннее соединение потеряет продажу; нужна строка «неизвестно».

</details>

## 9. 🔴 Почему нельзя усреднить средние чеки по городам?

<details><summary>Ответ</summary>

Веса городов разные; складывать нужно суммы и количества.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте модель доставки заказов

<details><summary>Ключевые пункты ответа</summary>

- зерно: один заказ в накопительном снимке;
- даты этапов как ролевые измерения;
- длительности как факты;
- измерения покупателя и службы доставки.

</details>
