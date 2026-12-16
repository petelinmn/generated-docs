---
title: "Aggregation pipeline: basics"
lang: en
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

# Aggregation pipeline: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Querying](../03-querying/overview.en.md), [Indexes](../05-indexes/overview.en.md) · **Time:** ~3 h

The module is about pipeline stages, joins, windows and optimization. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## Data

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

## Revenue by region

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

`$unwind` makes a document per line, `$group` collects them by `_id`.

| Stage | SQL |
|---|---|
| `$match` | `WHERE` / `HAVING` |
| `$group` | `GROUP BY` |
| `$sort`, `$limit` | `ORDER BY`, `LIMIT` |
| `$lookup` | `LEFT JOIN` |
| `$project` | `SELECT` |

## What to remember

- Stages as a conveyor
- Filter early
- `$unwind` + `$group`
- `$lookup` needs an index
- Remember 16 MiB

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Aggregation pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [MongoDB Manual: Pipeline stages](https://www.mongodb.com/docs/manual/reference/operator/aggregation-pipeline/)
- [MongoDB Manual: Pipeline optimization](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-optimization/)
- [MongoDB Manual: Pipeline limits](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-limits/)
