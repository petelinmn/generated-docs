---
title: "Aggregation pipeline: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Aggregation pipeline: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Запросы](../03-querying/overview.ru.md), [Индексы](../05-indexes/overview.ru.md) · **Время:** ~3 ч

Модуль о стадиях конвейера, соединениях, окнах и оптимизации. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Данные

```javascript
db.sales.insertMany([
  { _id: 1, day: ISODate("2026-01-05"), region: "north", items: [{ sku: "pen", qty: 3, price: 2 }] },
  { _id: 2, day: ISODate("2026-01-20"), region: "south", items: [{ sku: "pc",  qty: 1, price: 900 }] },
  { _id: 3, day: ISODate("2026-02-02"), region: "north", items: [{ sku: "pc", qty: 1, price: 900 }, { sku: "pen", qty: 10, price: 2 }] },
  { _id: 4, day: ISODate("2026-02-09"), region: "south", items: [] }
]);
db.sales.countDocuments()
```

```text
4
```

## Выручка по регионам

```javascript
db.sales.aggregate([
  { $unwind: "$items" },
  { $group: { _id: "$region", revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } }, lines: { $sum: 1 } } },
  { $sort: { revenue: -1 } }
]).toArray()
```

```text
[
  { _id: 'north', revenue: 926, lines: 3 },
  { _id: 'south', revenue: 900, lines: 1 }
]
```

`$unwind` делает по документу на каждую позицию, `$group` собирает их по `_id`.

| Стадия | SQL |
|---|---|
| `$match` | `WHERE` / `HAVING` |
| `$group` | `GROUP BY` |
| `$sort`, `$limit` | `ORDER BY`, `LIMIT` |
| `$lookup` | `LEFT JOIN` |
| `$project` | `SELECT` |

## Что запомнить

- Стадии как конвейер
- Фильтруйте рано
- `$unwind` + `$group`
- `$lookup` требует индекса
- Помните про 16 МиБ

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Aggregation pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [MongoDB Manual: Pipeline stages](https://www.mongodb.com/docs/manual/reference/operator/aggregation-pipeline/)
- [MongoDB Manual: Pipeline optimization](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-optimization/)
- [MongoDB Manual: Pipeline limits](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-limits/)
