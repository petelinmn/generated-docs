---
title: "Data modeling"
lang: en
track: mongodb
kind: module
doc: overview
slug: 04-data-modeling
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Data modeling

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A model is built **from the queries**: what is read together lies together. **Embedding** gives fast reads and atomicity, **references** give no duplicates and unlimited growth. Arrays must not grow forever; the subset, bucket and computed patterns are for that.

## Key ideas

- Model from the queries
- Read together, stored together
- Bound your arrays
- Some duplicates are deliberate
- Integrity lives in the application

## Minimal example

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

## When you need this

- **Needed:** before creating collections.
- **Revisit:** when queries and volumes change.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | embedding and referencing |
| [2. Advanced](advanced.en.md) | subset, bucket, computed patterns |
| [3. Expert](expert.en.md) | duplication and integrity |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: indexes](../05-indexes/overview.en.md)
- [Aggregation pipeline](../06-aggregation/overview.en.md)
- [SQL](../../../sql/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
