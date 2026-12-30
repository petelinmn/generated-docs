---
title: "Моделирование хранилища"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 03-data-warehouse-modeling
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Моделирование хранилища

🌐 **Русский** · [English](overview.en.md)

## Коротко

База приложения устроена так, чтобы быстро и без противоречий записывать. Хранилище — так, чтобы понятно и быстро отвечать на вопросы. Основной приём — разделить числа (факты) и описания (измерения) и помнить историю описаний.

## Ключевые идеи

- Сначала зерно: что означает одна строка фактов.
- Звезда проще для запросов, чем нормализованная схема.
- SCD хранит, каким объект был в момент события.
- Неверное соединение тихо умножает суммы.

## Минимальный пример

```sql
SELECT d.city, sum(f.amount)
FROM fact_sales f JOIN dim_customer d USING (customer_key)
GROUP BY d.city;
```

## Когда это нужно

- ✅ Отчётность из нескольких источников с историей.
- ❌ Несколько таблиц и один потребитель — хватит представлений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | факты и измерения, зерно, звезда, SCD |
| [2. Продвинутая теория](advanced.ru.md) | типы фактов, снежинка, общие измерения |
| [3. Экспертная теория](expert.ru.md) | Data Vault, поздние измерения, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 03-data-warehouse-modeling level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 03-data-warehouse-modeling level 6` |

## Связанные материалы

- Раньше: [01 · Конвейеры данных](../01-data-pipelines/overview.ru.md)
- Дальше: [04 · Стратегии загрузки](../04-loading-strategies/overview.ru.md), [06 · dbt](../06-transformations-with-dbt/overview.ru.md)
- [SQL](../../../sql/overview.ru.md)
