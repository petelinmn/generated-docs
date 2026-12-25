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
updated: 2026-12-24
---

# Aggregation pipeline: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Querying](../03-querying/overview.en.md), [Indexes](../05-indexes/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 05](../05-indexes/basics.en.md) queries returned whole documents. Now data is grouped, counted and transformed on the database side. By the end of the module the reader can:

- assemble a pipeline of the stages `$match`, `$unwind`, `$group`, `$project`, `$sort`, `$lookup`;
- map the stages to SQL and understand the order of their execution;
- compute expressions over arrays without unwinding.

## The model: a factory conveyor

An **aggregation pipeline** is a sequence of **stages**: documents enter the first stage and the result of each stage becomes the input of the next. The analogy is a factory belt: one station rejects parts, another sorts and a third packs them into boxes. `$match` selects documents, `$unwind` unwinds an array into separate documents, `$group` collects them by key and computes sums, `$project` selects and computes fields, `$sort` and `$limit` order and cut and `$lookup` joins another collection. The order matters: the earlier `$match` is, the fewer documents pass through the expensive stages and at the start of a pipeline it can use an index.

```mermaid
flowchart LR
  A["sales"] --> M["$match"]
  M --> U["$unwind"]
  U --> G["$group"]
  G --> S["$sort"]
  S --> R["result"]
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections use the collection `sales` from the section “Data”; the scenario additionally uses the reference collection `products` (`pen` — Pen, `pc` — Computer). To run the examples again the collections are reset with `db.sales.drop()` and `db.products.drop()`.

```javascript
use shop
db.sales.drop()
db.products.drop()
db.products.insertMany([{ _id: "pen", title: "Pen" }, { _id: "pc", title: "Computer" }])
```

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

## A scenario: pipeline after pipeline

The sales from the section “Data” plus the reference collection `products`. Six pipelines show what `$unwind` does to an empty array, how to group by month, how to join a reference collection through `$lookup` and how to compute an expression inside a document without unwinding the array.

```javascript
db.sales.aggregate([{ $unwind: "$items" }, { $group: { _id: null, lines: { $sum: 1 } } }])

db.sales.aggregate([{ $unwind: { path: "$items", preserveNullAndEmptyArrays: true } }, { $group: { _id: null, lines: { $sum: 1 } } }])

db.sales.aggregate([
  { $match: { day: { $gte: ISODate("2026-01-01") } } },
  { $unwind: "$items" },
  { $group: { _id: { month: { $dateToString: { format: "%Y-%m", date: "$day" } }, region: "$region" }, revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } } } },
  { $sort: { "_id.month": 1, "_id.region": 1 } }
])

db.sales.aggregate([
  { $unwind: "$items" },
  { $lookup: { from: "products", localField: "items.sku", foreignField: "_id", as: "p" } },
  { $group: { _id: { $first: "$p.title" }, qty: { $sum: "$items.qty" } } },
  { $sort: { qty: -1 } }
])

db.sales.aggregate([{ $project: { _id: 1, lines: { $size: "$items" }, revenue: { $sum: { $map: { input: "$items", as: "i", in: { $multiply: ["$$i.qty", "$$i.price"] } } } } } }, { $sort: { _id: 1 } }])

db.sales.aggregate([{ $group: { _id: "$region", orders: { $sum: 1 }, first: { $min: "$day" } } }, { $match: { orders: { $gte: 2 } } }, { $sort: { _id: 1 } }])
```

```text
db.sales.aggregate([{ $unwind: "$items" }, { $group: { _id: null, lines: { $sum: 1 } } }])
[ { _id: null, lines: 4 } ]
db.sales.aggregate([{ $unwind: { path: "$items", preserveNullAndEmptyArrays: true } }, { $group: { _id: null, lines: { $sum: 1 } } }])
[ { _id: null, lines: 5 } ]
db.sales.aggregate([
  { $match: { day: { $gte: ISODate("2026-01-01") } } },
  { $unwind: "$items" },
  { $group: { _id: { month: { $dateToString: { format: "%Y-%m", date: "$day" } }, region: "$region" }, revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } } } },
  { $sort: { "_id.month": 1, "_id.region": 1 } }
])
[
  { _id: { month: '2026-01', region: 'north' }, revenue: 6 },
  { _id: { month: '2026-01', region: 'south' }, revenue: 900 },
  { _id: { month: '2026-02', region: 'north' }, revenue: 920 }
]
db.sales.aggregate([
  { $unwind: "$items" },
  { $lookup: { from: "products", localField: "items.sku", foreignField: "_id", as: "p" } },
  { $group: { _id: { $first: "$p.title" }, qty: { $sum: "$items.qty" } } },
  { $sort: { qty: -1 } }
])
[ { _id: 'Pen', qty: 13 }, { _id: 'Computer', qty: 2 } ]
db.sales.aggregate([{ $project: { _id: 1, lines: { $size: "$items" }, revenue: { $sum: { $map: { input: "$items", as: "i", in: { $multiply: ["$$i.qty", "$$i.price"] } } } } } }, { $sort: { _id: 1 } }])
[
  { _id: 1, lines: 1, revenue: 6 },
  { _id: 2, lines: 1, revenue: 900 },
  { _id: 3, lines: 2, revenue: 920 },
  { _id: 4, lines: 0, revenue: 0 }
]
db.sales.aggregate([{ $group: { _id: "$region", orders: { $sum: 1 }, first: { $min: "$day" } } }, { $match: { orders: { $gte: 2 } } }, { $sort: { _id: 1 } }])
[
  {
    _id: 'north',
    orders: 2,
    first: ISODate('2026-01-05T00:00:00.000Z')
  },
  {
    _id: 'south',
    orders: 2,
    first: ISODate('2026-01-20T00:00:00.000Z')
  }
]
```

### Walkthrough

- By default `$unwind` drops a document with an empty array: four sales gave 4 rows (order 4 disappeared). With `preserveNullAndEmptyArrays: true` the document stays and there are 5 rows. If “empty” orders matter in a report this has to be switched on explicitly.
- Grouping by a compound key: `$dateToString` turns a date into the month `%Y-%m` and `_id` holds the month and the region. `$match` goes first and cuts documents off before the expensive stages.
- `$lookup` attached the product title from `products` by SKU; `{ $first: "$p.title" }` takes the first element of the found array. 13 pens were sold (3 + 10) and 2 computers.
- `$project` with `$map` and `$sum` computed the revenue of every order without `$unwind`: the arrays stay in the document and order 4 gets `0`. If a value per document is needed an expression over an array is cheaper than unwinding.
- `$match` after `$group` works as `HAVING`: both regions got 2 orders each.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| totals by groups (revenue by region) | `$group` | selecting and counting in the application |
| a value per document from an array (a sum of lines) | `$map` and `$sum` without unwinding | `$unwind` + `$group` by the `_id` of a document |
| join a reference collection | `$lookup` on an indexed field | nesting the reference data into every document |
| filter before grouping | `$match` at the start | `$match` after `$group` if the filter can be applied earlier |
| filter groups | `$match` after `$group` (an analogue of `HAVING`) | selection in the application |
| a report by weeks and months | `$dateToString`, `$dateTrunc` | grouping by manually assembled strings |
| heavy analytics over huge data | a columnar database ([ClickHouse](../../../clickhouse/overview.en.md)) | a pipeline over the whole collection |

Comparison with analogues: A pipeline expresses the same operations as SQL ([aggregation](../../../sql/modules/04-aggregation/basics.en.md), [joins](../../../sql/modules/03-joins/basics.en.md)): `$match` is `WHERE` and `HAVING`, `$group` is `GROUP BY`, `$lookup` is `LEFT JOIN` but the order of stages is set explicitly and the optimizer reorders stages only where the result does not change. `$lookup` is slower than a join of a relational database on large collections so reference data is often nested ([modelling](../04-data-modeling/basics.en.md)). For daily reports the result is saved with the `$merge` stage into a separate collection.

## Try it yourself

1. How many rows does `$unwind` by `items` give for the four sales and why not 5?
2. How to compute the revenue of every order without unwinding the array?
3. Why put `$match` at the start of a pipeline?

<details>
<summary>Answers</summary>

1. 4: `$unwind` drops order 4 with an empty array; with `preserveNullAndEmptyArrays: true` there would be 5 rows (scenario).
2. With a `$sum` expression over `$map` in `$project`: `$map` computes a line and `$sum` adds over the array (scenario).
3. It cuts documents off before the expensive stages and can use an index; a late `$match` handles the whole stream (section “Revenue by region”, scenario).

</details>

## Summary

- A pipeline is stages chained together: the input of each is the output of the previous one.
- The main stages: `$match`, `$unwind`, `$group`, `$project`, `$sort`, `$limit`, `$lookup`; they correspond to `WHERE`, array unwinding, `GROUP BY`, `SELECT`, `ORDER BY`, `LIMIT`, `LEFT JOIN`.
- A filter is put as early as possible; `$unwind` drops empty arrays by default.
- Expressions over arrays (`$map`, `$sum`, `$size`) replace `$unwind` where a value per document is needed.
- A document that a stage builds (for example `$group` into one array) is limited to 16 MiB so large volumes are filtered beforehand.

**Next:** a pipeline can be written in different ways and the speed depends on the plan. How to view and compare plans is in [module 07](../07-query-plans/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Aggregation pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [MongoDB Manual: Pipeline stages](https://www.mongodb.com/docs/manual/reference/operator/aggregation-pipeline/)
- [MongoDB Manual: Pipeline optimization](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-optimization/)
- [MongoDB Manual: Pipeline limits](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-limits/)
