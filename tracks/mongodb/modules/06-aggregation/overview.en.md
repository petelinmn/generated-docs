---
title: "Aggregation pipeline"
lang: en
track: mongodb
kind: module
doc: overview
slug: 06-aggregation
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Aggregation pipeline

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A pipeline is a list of stages; each gets the documents of the previous one: `$match` filters, `$unwind` expands an array, `$group` aggregates, `$lookup` joins, `$project` shapes the result. An early `$match` lets an index be used.

## Key ideas

- Stages as a conveyor
- Filter early
- `$unwind` + `$group`
- `$lookup` needs an index
- Remember 16 MiB

## Minimal example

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

## When you need this

- **Needed:** reports, transformations, joins.
- **Poor fit:** heavy analytics over billions of rows.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | grouping and unwinding |
| [2. Advanced](advanced.en.md) | joins, facet, windows, merge |
| [3. Expert](expert.en.md) | optimizer and memory |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: query plans](../07-query-plans/overview.en.md)
- [Data modeling](../04-data-modeling/overview.en.md)
- [SQL](../../../sql/overview.en.md)
- [ClickHouse](../../../clickhouse/overview.en.md)
- [Track glossary](../../glossary.en.md)
