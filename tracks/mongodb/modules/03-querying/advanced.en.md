---
title: "Querying: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Querying: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Arrays

```javascript
const ids = f => db.orders.find(f, { _id: 1 }).toArray().map(d => d._id);
// conditions may be satisfied by different elements
printjson(ids({ "items.sku": "pen", "items.qty": { $gt: 1 } }));
// the same element must satisfy both
printjson(ids({ items: { $elemMatch: { sku: "pc", qty: { $gt: 1 } } } }));
printjson(ids({ items: { $size: 0 } }))
```

```text
[
  1,
  3
]
[
  3
]
[
  4
]
```

## The trap without `$elemMatch`

```javascript
printjson(db.orders.find({ "items.sku": "pc", "items.qty": { $gt: 5 } }, { _id: 1 }).toArray());
printjson(db.orders.find({ items: { $elemMatch: { sku: "pc", qty: { $gt: 5 } } } }, { _id: 1 }).toArray());
db.orders.insertOne({ _id: 5, customer: "Di", total: 1, items: [{ sku: "pc", qty: 1 }, { sku: "pad", qty: 9 }] });
printjson(db.orders.find({ "items.sku": "pc", "items.qty": { $gt: 5 } }, { _id: 1 }).toArray());
db.orders.deleteOne({ _id: 5 })
```

```text
[]
[]
[
  {
    _id: 5
  }
]
{ acknowledged: true, deletedCount: 1 }
```

Without `$elemMatch` document 5 matched although `pc` there has quantity 1: another element satisfied `qty > 5`.

## Keyset pagination

```javascript
const first = db.orders.find().sort({ total: -1, _id: 1 }).limit(2).toArray();
const last = first[first.length - 1];
const next = db.orders.find({ $or: [
  { total: { $lt: last.total } },
  { total: last.total, _id: { $gt: last._id } }] }).sort({ total: -1, _id: 1 }).limit(2).toArray();
printjson(first.map(d => d._id));
printjson(next.map(d => d._id))
```

```text
[
  2,
  3
]
[
  4,
  1
]
```

`skip(n)` reads and throws away `n` documents; a condition on the last key uses an index and does not miss records on inserts.

## Cursor and projection

```javascript
const c = db.orders.find().sort({ _id: 1 }).batchSize(2);
while (c.hasNext()) print(c.next()._id)
```

```text
1
2
3
4
```

```javascript
db.orders.findOne({ _id: 3 }, { items: { $elemMatch: { sku: "pc" } }, customer: 1 })
```

```text
{ _id: 3, customer: 'Ada', items: [ { sku: 'pc', qty: 2 } ] }
```

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Query documents](https://www.mongodb.com/docs/manual/tutorial/query-documents/)
- [MongoDB Manual: Query an array](https://www.mongodb.com/docs/manual/tutorial/query-arrays/)
- [MongoDB Manual: $elemMatch](https://www.mongodb.com/docs/manual/reference/operator/query/elemMatch/)
- [MongoDB Manual: cursor.sort](https://www.mongodb.com/docs/manual/reference/method/cursor.sort/)
