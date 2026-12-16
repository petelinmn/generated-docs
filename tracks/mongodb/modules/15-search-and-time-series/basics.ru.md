---
title: "Поиск и временные ряды: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Поиск и временные ряды: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../05-indexes/overview.ru.md), [Aggregation pipeline](../06-aggregation/overview.ru.md) · **Время:** ~3 ч

Модуль о двух специальных задачах: ряды измерений и поиск по тексту. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Временной ряд

```javascript
db.createCollection("temps", { timeseries: { timeField: "at", metaField: "sensor", granularity: "minutes" } });
const docs = [];
for (let i = 0; i < 240; i++) docs.push({ at: new Date(Date.UTC(2026, 0, 1, 0, i)), sensor: { id: i % 2 }, value: 20 + (i % 10) });
db.temps.insertMany(docs);
printjson(db.temps.countDocuments());
db.getCollectionInfos({ name: "temps" })[0].type
```

```text
240
timeseries
```

Снаружи это обычная коллекция, внутри — корзины:

```javascript
db.getCollection("system.buckets.temps").countDocuments()
```

```text
2
```

240 измерений двух датчиков лежат в нескольких внутренних документах.

## Агрегация по часам

```javascript
db.temps.aggregate([
  { $match: { "sensor.id": 0 } },
  { $group: { _id: { $dateTrunc: { date: "$at", unit: "hour" } }, avg: { $avg: "$value" }, n: { $sum: 1 } } },
  { $sort: { _id: 1 } }, { $limit: 2 }
]).toArray()
```

```text
[
  { _id: ISODate('2026-01-01T00:00:00.000Z'), avg: 24, n: 30 },
  { _id: ISODate('2026-01-01T01:00:00.000Z'), avg: 24, n: 30 }
]
```

## Что запомнить

- Ряды — в time series
- Источник — в metaField
- Text-индекс один
- Подстроки не ищет
- Векторы — Atlas

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
