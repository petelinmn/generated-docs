---
title: "CRUD: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# CRUD: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Upsert

```javascript
const result = db.users.updateOne(
  { _id: 4 },
  { $set: { name: "Di" }, $setOnInsert: { createdBy: "import" } },
  { upsert: true });
printjson({ matched: result.matchedCount, upsertedId: result.insertedId });
db.users.findOne({ _id: 4 })
```

```text
{
  matched: 0,
  upsertedId: 4
}
{ _id: 4, createdBy: 'import', name: 'Di' }
```

If no document is found, one is created from the filter and operators; `$setOnInsert` acts only on creation.

## `replaceOne` replaces the whole document

```javascript
db.users.replaceOne({ _id: 3 }, { name: "Cy" });  // age is gone
db.users.findOne({ _id: 3 })
```

```text
{ _id: 3, name: 'Cy' }
```

## An atomic condition and change

```javascript
db.stock.insertOne({ _id: "mug", left: 1 });
const sell = () => db.stock.findOneAndUpdate(
  { _id: "mug", left: { $gt: 0 } },   // condition and change are one atomic step
  { $inc: { left: -1 } },
  { returnDocument: "after" });
printjson(sell());
printjson(sell())
```

```text
{
  _id: 'mug',
  left: 0
}
null
```

The check "there is stock left" and the decrement happen in one step, so two buyers do not get the last mug. `findOneAndUpdate` returns the document, the second call returns `null`.

## Ordered and unordered

```javascript
for (const ordered of [true, false]) {
  db.n.drop(); db.n.insertOne({ _id: 2 });
  try { db.n.insertMany([{ _id: 1 }, { _id: 2 }, { _id: 3 }], { ordered }); }
  catch (e) { print("ordered=" + ordered, "inserted:", e.result.insertedCount); }
  printjson(db.n.find().toArray().map(d => d._id));
}
```

```text
ordered=true inserted: 1
[
  2,
  1
]
ordered=false inserted: 2
[
  2,
  1,
  3
]
```

By default `insertMany` stops at the first error; with `ordered: false` it skips it and goes on.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
