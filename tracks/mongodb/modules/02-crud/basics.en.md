---
title: "CRUD: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# CRUD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [The document model](../01-document-model/overview.en.md) · **Time:** ~2 h

The module is about the basic operations and atomicity. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## Insert and read

```javascript
db.users.insertMany([
  { _id: 1, name: "Ada", age: 36, tags: ["admin"] },
  { _id: 2, name: "Bob", age: 17, tags: [] },
  { _id: 3, name: "Cy", age: 52 }
])
```

```text
{ acknowledged: true, insertedIds: { '0': 1, '1': 2, '2': 3 } }
```

```javascript
db.users.find({ age: { $gte: 18 } }, { _id: 0, name: 1 }).sort({ age: -1 }).toArray()
```

```text
[ { name: 'Cy' }, { name: 'Ada' } ]
```

A filter is a document; `$gte` is a comparison operator; the second argument is a projection.

## Update and delete

```javascript
db.users.updateOne({ _id: 1 }, { $set: { city: "London" }, $inc: { age: 1 }, $push: { tags: "author" } });
db.users.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Ada',
  age: 37,
  tags: [ 'admin', 'author' ],
  city: 'London'
}
```

```javascript
printjson(db.users.deleteMany({ age: { $lt: 18 } }));
db.users.countDocuments()
```

```text
{
  acknowledged: true,
  deletedCount: 1
}
2
```

## What to remember

- Update operators
- One document is atomic
- The condition in the filter
- Upsert with an index
- Check result counters

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
