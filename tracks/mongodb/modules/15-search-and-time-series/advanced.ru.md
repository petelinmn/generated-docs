---
title: "Поиск и временные ряды: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Поиск и временные ряды: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Текстовый индекс

```javascript
db.articles.insertMany([
  { _id: 1, title: "Indexing in MongoDB", body: "compound indexes and the ESR rule" },
  { _id: 2, title: "Replication", body: "replica sets elect a primary" },
  { _id: 3, title: "Query tuning", body: "read the explain output and add an index" }
]);
db.articles.createIndex({ title: "text", body: "text" }, { weights: { title: 5 } });
db.articles.find({ $text: { $search: "index" } }, { _id: 1, score: { $meta: "textScore" } })
  .sort({ score: { $meta: "textScore" } }).toArray()
```

```text
[ { _id: 1, score: 4.375 }, { _id: 3, score: 0.6 } ]
```

Вес `title` выше. Стемминг объединяет `index`, `indexes`, `indexing`.

## Синтаксис запроса

```javascript
const ids = q => db.articles.find({ $text: { $search: q } }, { _id: 1 }).toArray().map(d => d._id).sort();
printjson(ids("indexes replica"));
printjson(ids("index -explain"));
printjson(ids('"replica sets"'));
printjson(ids("indexing"))
```

```text
[
  1,
  2,
  3
]
[
  1
]
[
  2
]
[
  1,
  3
]
```

Слова объединяются по ИЛИ, `-` исключает, кавычки ищут фразу.

## Atlas Search и Vector Search

```javascript
// Atlas Search / Vector Search stages (need the mongot process)
db.articles.aggregate([{ $search: { index: "default", text: { query: "replica", path: "body" } } }]);
db.items.aggregate([{ $vectorSearch: { index: "vec", path: "embedding", queryVector: [0.1, 0.2], numCandidates: 100, limit: 5 } }]);
```

> ⚠️ Проверить: `$search` и `$vectorSearch` требуют процесса `mongot` (Atlas или образ `mongodb-atlas-local`) и здесь не запускались.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
