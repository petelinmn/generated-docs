---
title: "Распределённая обработка: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (по документации)"
status: draft
updated: 2026-12-30
---

# Распределённая обработка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Соединения

| Вид | Когда | Пересылка |
|---|---|---|
| broadcast hash join | одна таблица мала | рассылается маленькая |
| sort-merge join | обе большие | shuffle обеих |

```python
orders.join(F.broadcast(customers), "customer_id")
```

## Узкие и широкие преобразования

`filter`, `select` — без пересылки; `groupBy`, `join`, `distinct`, `repartition` — с ней и образуют границы стадий.

## Число партиций

`spark.sql.shuffle.partitions` (по умолчанию 200). `coalesce` уменьшает без полного shuffle.

## Кэш

`cache()` полезен, если результат используется несколько раз.

## Лучшие практики

- Фильтровать и выбирать столбцы раньше.
- Смотреть на самые долгие задачи в Spark UI.

## Частые ошибки

- ❌ Broadcast большой таблицы — нехватка памяти.

## Связанные материалы

- [Форматы файлов](../02-file-formats/overview.ru.md)

## Источники

- [Spark: Join hints](https://spark.apache.org/docs/latest/sql-ref-syntax-qry-select-hints.html)
- [Spark: Web UI](https://spark.apache.org/docs/latest/web-ui.html)
