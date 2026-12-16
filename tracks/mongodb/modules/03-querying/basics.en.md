---
title: "Querying: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Querying: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md) · **Time:** ~2 h

The module is about filters, arrays, sorting, cursors and pagination. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## Data

```javascript
db.orders.insertMany([
  { _id: 1, customer: "Ada", total: 30,  items: [{ sku: "pen", qty: 10 }, { sku: "pad", qty: 1 }] },
  { _id: 2, customer: "Bob", total: 120, items: [{ sku: "pc",  qty: 1 }] },
  { _id: 3, customer: "Ada", total: 75,  items: [{ sku: "pen", qty: 1 }, { sku: "pc", qty: 2 }] },
  { _id: 4, customer: "Cy",  total: 75,  items: [] }
]);
db.orders.countDocuments()
```

```text
4
```

## Filters

```javascript
const ids = f => db.orders.find(f, { _id: 1 }).toArray().map(d => d._id);
printjson(ids({ total: { $gt: 50, $lt: 100 } }));
printjson(ids({ $or: [{ customer: "Bob" }, { total: 30 }] }));
printjson(ids({ customer: { $in: ["Ada", "Cy"] } }));
printjson(ids({ customer: /^a/i }))
```

```text
[
  3,
  4
]
[
  1,
  2
]
[
  1,
  3,
  4
]
[
  1,
  3
]
```

Conditions on different fields are combined with AND; `$or` with OR.

## Sort and limit

```javascript
db.orders.find({}, { total: 1 }).sort({ total: -1, _id: 1 }).limit(3).toArray()
```

```text
[
  { _id: 2, total: 120 },
  { _id: 3, total: 75 },
  { _id: 4, total: 75 }
]
```

`_id` is added so that the order of equal totals is defined.

## What to remember

- A filter is a document
- `$elemMatch` for one element
- Unambiguous sorting
- Keyset instead of skip
- Check input types

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Query documents](https://www.mongodb.com/docs/manual/tutorial/query-documents/)
- [MongoDB Manual: Query an array](https://www.mongodb.com/docs/manual/tutorial/query-arrays/)
- [MongoDB Manual: $elemMatch](https://www.mongodb.com/docs/manual/reference/operator/query/elemMatch/)
- [MongoDB Manual: cursor.sort](https://www.mongodb.com/docs/manual/reference/method/cursor.sort/)
