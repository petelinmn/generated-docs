---
title: "The document model: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# The document model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md) · **Time:** ~2 h

The module is about documents, BSON types and the differences from tables. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## A document

```javascript
db.products.insertOne({
  _id: 1,
  name: "Laptop",
  price: NumberDecimal("999.90"),
  tags: ["computer", "office"],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate("2026-01-15")
});
db.products.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Laptop',
  price: Decimal128('999.90'),
  tags: [ 'computer', 'office' ],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate('2026-01-15T00:00:00.000Z')
}
```

The nested object `spec` and the array `tags` are part of the document, no joins are needed. `_id` is unique in a collection; if you do not set it, the driver adds an `ObjectId`.

## How the notions correspond

| SQL | MongoDB |
|---|---|
| database | database |
| table | collection |
| row | document |
| column | field |
| primary key | `_id` |
| join | embedding or `$lookup` |

## Different fields

```javascript
db.products.insertOne({ _id: 2, name: "Mug", price: NumberDecimal("7.50"), colour: "red" });
db.products.find({}, { _id: 0, name: 1, colour: 1, "spec.ramGb": 1 }).toArray()
```

```text
[
  { name: 'Laptop', spec: { ramGb: 16 } },
  { name: 'Mug', colour: 'red' }
]
```

`Mug` has no `spec`, and that is allowed.

## What to remember

- A document is an aggregate
- The schema is flexible but not absent
- Types matter
- `_id` is always unique
- At most 16 MiB

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
