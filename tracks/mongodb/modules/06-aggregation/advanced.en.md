---
title: "Aggregation pipeline: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Aggregation pipeline: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Empty arrays

```javascript
printjson(db.sales.aggregate([{ $unwind: "$items" }, { $count: "n" }]).toArray());
db.sales.aggregate([{ $unwind: { path: "$items", preserveNullAndEmptyArrays: true } }, { $count: "n" }]).toArray()
```

```text
[
  {
    n: 4
  }
]
[ { n: 5 } ]
```

By default `$unwind` drops documents with an empty or missing array.

## A join

```javascript
db.regions.insertMany([{ _id: "north", manager: "Ada" }, { _id: "south", manager: "Bob" }]);
db.sales.aggregate([
  { $match: { day: { $gte: ISODate("2026-02-01") } } },
  { $lookup: { from: "regions", localField: "region", foreignField: "_id", as: "r" } },
  { $project: { _id: 1, manager: { $first: "$r.manager" }, items: { $size: "$items" } } }
]).toArray()
```

```text
[
  { _id: 3, manager: 'Ada', items: 2 },
  { _id: 4, manager: 'Bob', items: 0 }
]
```

## Several results in one pass

```javascript
db.sales.aggregate([{ $facet: {
  byMonth: [{ $group: { _id: { $dateToString: { format: "%Y-%m", date: "$day" } }, n: { $sum: 1 } } }, { $sort: { _id: 1 } }],
  total: [{ $count: "n" }]
} }]).toArray()
```

```text
[
  {
    byMonth: [ { _id: '2026-01', n: 2 }, { _id: '2026-02', n: 2 } ],
    total: [ { n: 4 } ]
  }
]
```

## Window functions

```javascript
db.sales.aggregate([
  { $setWindowFields: {
      partitionBy: "$region", sortBy: { day: 1 },
      output: { running: { $sum: { $size: "$items" }, window: { documents: ["unbounded", "current"] } } } } },
  { $project: { region: 1, running: 1 } },
  { $sort: { region: 1, _id: 1 } }
]).toArray()
```

```text
[
  { _id: 1, region: 'north', running: 1 },
  { _id: 3, region: 'north', running: 3 },
  { _id: 2, region: 'south', running: 1 },
  { _id: 4, region: 'south', running: 1 }
]
```

## Materialising a result

```javascript
db.sales.aggregate([
  { $group: { _id: "$region", docs: { $sum: 1 } } },
  { $merge: { into: "salesByRegion", whenMatched: "replace" } }
]);
db.salesByRegion.find().sort({ _id: 1 }).toArray()
```

```text
[ { _id: 'north', docs: 2 }, { _id: 'south', docs: 2 } ]
```

`$merge` writes into a collection (incrementally), `$out` replaces it entirely.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Aggregation pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [MongoDB Manual: Pipeline stages](https://www.mongodb.com/docs/manual/reference/operator/aggregation-pipeline/)
- [MongoDB Manual: Pipeline optimization](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-optimization/)
- [MongoDB Manual: Pipeline limits](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-limits/)
