---
title: "Качество данных: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Качество данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Контракт данных

```yaml
dataset: orders
owner: shop-team
schema:
  id: {type: integer, unique: true, required: true}
  total: {type: decimal, min: 0, required: true}
freshness: 2h
```

Проверяется в CI поставщика: ломающее изменение не проходит незамеченным.

## Аномалии объёма

Сравнивают с тем же днём недели за прошлые недели, а не с фиксированным числом.

## Карантин

```sql
CREATE TABLE quarantine AS
SELECT *, 'negative total' AS reason FROM staging WHERE total < 0;
```

## Write–audit–publish

Записать во временное место, проверить, затем атомарно опубликовать.

## Лучшие практики

- Проверка появляется после каждого инцидента.
- История результатов проверок.

## Частые ошибки

- ❌ Молча фильтровать плохие строки.

## Связанные материалы

- [Конвейеры данных](../01-data-pipelines/overview.ru.md)

## Источники

- [Open Data Contract Standard](https://bitol-io.github.io/open-data-contract-standard/latest/)
- [Google SRE: Data processing pipelines](https://sre.google/workbook/data-processing/)
