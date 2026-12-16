---
title: "Search and time series: basics"
lang: en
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

# Search and time series: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../05-indexes/overview.en.md), [Aggregation pipeline](../06-aggregation/overview.en.md) · **Time:** ~3 h

The module is about two special tasks: series of measurements and text search. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## A time series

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

Outside it is an ordinary collection, inside there are buckets:

```javascript
db.getCollection("system.buckets.temps").countDocuments()
```

```text
2
```

240 measurements of two sensors lie in a few internal documents.

## Aggregation by hour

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

## What to remember

- Series go to time series
- The source goes to metaField
- One text index
- No substrings
- Vectors need Atlas

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
