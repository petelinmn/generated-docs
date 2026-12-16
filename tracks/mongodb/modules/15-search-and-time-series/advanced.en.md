---
title: "Search and time series: advanced theory"
lang: en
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

# Search and time series: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A text index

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

The `title` weight is higher. Stemming unites `index`, `indexes`, `indexing`.

## Query syntax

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

Words are combined with OR, `-` excludes, quotes search for a phrase.

## Atlas Search and Vector Search

```javascript
// Atlas Search / Vector Search stages (need the mongot process)
db.articles.aggregate([{ $search: { index: "default", text: { query: "replica", path: "body" } } }]);
db.items.aggregate([{ $vectorSearch: { index: "vec", path: "embedding", queryVector: [0.1, 0.2], numCandidates: 100, limit: 5 } }]);
```

> ⚠️ Verify: `$search` and `$vectorSearch` need the `mongot` process (Atlas or the `mongodb-atlas-local` image) and were not run here.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
