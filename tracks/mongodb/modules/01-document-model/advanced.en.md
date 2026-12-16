---
title: "The document model: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# The document model: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Uniqueness of `_id`

```javascript
try {
  db.products.insertOne({ _id: 1, name: "Duplicate" });
} catch (e) {
  print(e.code, e.message.split(" dup key")[0]);
}
```

```text
11000 E11000 duplicate key error collection: learnmongo01.products index: _id_
```

Code 11000 is a unique index violation; `_id` is always indexed.

## Types matter

```javascript
db.t.insertOne({ _id: 1, a: 1, b: NumberInt(1), c: NumberLong("1"), d: NumberDecimal("0.1"), e: "1", f: null });
db.t.aggregate([{ $project: {
  _id: 0, a: { $type: "$a" }, b: { $type: "$b" }, c: { $type: "$c" },
  d: { $type: "$d" }, e: { $type: "$e" }, f: { $type: "$f" }, g: { $type: "$g" } } }]).toArray()
```

```text
[
  {
    a: 'int',
    b: 'int',
    c: 'long',
    d: 'decimal',
    e: 'string',
    f: 'null',
    g: 'missing'
  }
]
```

`1`, `NumberInt(1)` and `"1"` are different types: `mongosh` stores a small JavaScript integer as `int` and a fraction as `double`. Take `decimal` for money. A missing field is `missing`, which is not the same as `null`.

## ObjectId

```javascript
const id = ObjectId("65a4f0000000000000000000");
printjson(id.getTimestamp());
printjson(ObjectId().toString().length)
```

```text
ISODate('2024-01-15T08:42:40.000Z')
24
```

12 bytes: 4 of creation time, 5 of a random value of the process, 3 of a counter. The string form is 24 hexadecimal digits.

## The size limit

```javascript
try {
  db.big.insertOne({ data: "x".repeat(16 * 1024 * 1024) });
} catch (e) {
  print(e.name + ": " + e.message.slice(0, 80));
}
```

```text
MongoServerError: object to insert too large. size in bytes: 16777249, max size: 16777216
```

A document is at most 16 MiB; an array that grows forever is a modelling mistake.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
