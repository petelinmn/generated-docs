---
title: "Data modeling: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Data modeling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Querying](../03-querying/overview.en.md) · **Time:** ~3 h

The module is about choosing between embedding and referencing and about typical schema patterns. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## Embedding

```javascript
db.orders.insertOne({
  _id: 100,
  customer: { id: 7, name: "Ada" },          // a snapshot of the name
  lines: [{ sku: "pen", title: "Pen", qty: 3, price: 2 }],
  status: "new"
});
db.orders.findOne({ _id: 100 }).lines
```

```text
[ { sku: 'pen', title: 'Pen', qty: 3, price: 2 } ]
```

An order is read with one query. The customer name and price are **snapshots** at order time: not a duplicate by mistake but history.

## A reference

```javascript
db.authors.insertOne({ _id: 1, name: "Ada" });
db.posts.insertMany([{ _id: 1, authorId: 1, title: "One" }, { _id: 2, authorId: 1, title: "Two" }]);
db.posts.aggregate([
  { $match: { authorId: 1 } },
  { $lookup: { from: "authors", localField: "authorId", foreignField: "_id", as: "author" } },
  { $unwind: "$author" },
  { $project: { _id: 0, title: 1, "author.name": 1 } }
]).toArray()
```

```text
[
  { title: 'One', author: { name: 'Ada' } },
  { title: 'Two', author: { name: 'Ada' } }
]
```

Posts point to the author by `_id`; `$lookup` joins them.

## How to choose

| Question | Embed | Reference |
|---|---|---|
| read together? | yes | no |
| relation | one to few | one to very many, many to many |
| do children grow without bound? | no | yes |
| changed separately and often? | rarely | often |

## What to remember

- Model from the queries
- Read together, stored together
- Bound your arrays
- Some duplicates are deliberate
- Integrity lives in the application

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Schema design patterns](https://www.mongodb.com/docs/manual/data-modeling/design-patterns/)
- [MongoDB Manual: $lookup](https://www.mongodb.com/docs/manual/reference/operator/aggregation/lookup/)
