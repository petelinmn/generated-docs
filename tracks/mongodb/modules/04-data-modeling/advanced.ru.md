---
title: "Моделирование данных: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Моделирование данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Неограниченный массив

```javascript
db.device.insertOne({ _id: 1, readings: [] });
for (let i = 0; i < 1000; i++)
  db.device.updateOne({ _id: 1 }, { $push: { readings: { t: i, v: 20 } } });
print("bytes:", bsonsize(db.device.findOne({ _id: 1 })))
```

```text
bytes: 23919
```

1000 маленьких записей уже занимают десятки килобайт, и весь документ переписывается при каждом изменении. Предел — 16 МиБ.

## Subset

```javascript
db.products.insertOne({ _id: 1, name: "Pen", reviews: [], reviewCount: 0 });
for (let i = 1; i <= 5; i++)
  db.products.updateOne({ _id: 1 }, {
    $push: { reviews: { $each: [{ n: i }], $slice: -3 } },  // keep only the last 3
    $inc: { reviewCount: 1 } });
db.products.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Pen',
  reviews: [ { n: 3 }, { n: 4 }, { n: 5 } ],
  reviewCount: 5
}
```

В документе остаются три последних отзыва, остальные живут в своей коллекции.

## Bucket

```javascript
const add = (t, v) => db.buckets.updateOne(
  { device: 1, count: { $lt: 3 } },
  { $push: { readings: { t, v } }, $inc: { count: 1 } },
  { upsert: true });
for (let i = 1; i <= 7; i++) add(i, 20 + i);
db.buckets.find({}, { _id: 0, count: 1 }).toArray()
```

```text
[ { count: 3 }, { count: 3 }, { count: 1 } ]
```

Измерения сгруппированы по 3: меньше документов и записей индекса. Для временных рядов есть [time series коллекции](../15-search-and-time-series/overview.ru.md).

## Computed

```javascript
db.books.insertOne({ _id: 1, ratings: 0, sum: 0 });
for (const r of [5, 4, 3])
  db.books.updateOne({ _id: 1 }, { $inc: { ratings: 1, sum: r } });
const b = db.books.findOne({ _id: 1 });
print("average:", b.sum / b.ratings)
```

```text
average: 4
```

Сумму и количество поддерживают при записи, чтобы не пересчитывать на чтении.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Schema design patterns](https://www.mongodb.com/docs/manual/data-modeling/design-patterns/)
- [MongoDB Manual: $lookup](https://www.mongodb.com/docs/manual/reference/operator/aggregation/lookup/)
