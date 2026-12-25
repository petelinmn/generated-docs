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
updated: 2026-12-24
---

# CRUD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [The document model](../01-document-model/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-document-model/basics.en.md) one document was written and read. Now all four operations are applied to documents: create, read, update and delete (CRUD). By the end of the module the reader can:

- insert documents and read them with filters, projections and sorting;
- change fields with the operators `$set`, `$inc`, `$push` and learn the result from counters;
- use `upsert` and understand that an operation on one document is atomic.

## The model: a command of a filter and an action

Almost every MongoDB operation has two parts: a **filter**, a condition document that selects which documents the action applies to, and an **action** that says what to do with them. In `find` the second part is a projection (which fields to return), in `updateOne` it is a document with **update operators** (`$set`, `$inc`, `$push`) and `deleteMany` has no action. The analogy is a warehouse request: “from the cells where X lies (filter) take Y or replace Z (action)”. The result of an operation is not an exception but a report document with counters of found and changed documents. A write to **one** document is atomic: other clients see it either before the change or after it and not in the middle.

```mermaid
flowchart LR
  F["filter: { age: { $gte: 18 } }"] --> M["matching documents"]
  M --> A["action: $set, $inc, $push, delete"]
  A --> R["result: matchedCount, modifiedCount"]
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as described in [module 01](../01-document-model/basics.en.md). The sections work with the collection `users`; to run them again the collection is reset with `db.users.drop()`. `ObjectId` values and times differ on another machine.

```javascript
use shop
db.users.drop()
```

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

## A scenario: result counters, upsert and atomicity

Orders and a visit counter. The experiment shows how to read the result of an operation (`matchedCount`, `modifiedCount`, `upsertedCount`), how `$addToSet` differs from `$push`, what `upsert` does and how `findOneAndUpdate` finds and changes a document atomically. The results are printed by the `print` function.

```javascript
db.orders.insertMany([{ _id: 101, status: "new", total: 40, items: ["pen"] }, { _id: 102, status: "new", total: 15, items: [] }])

db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })

db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })

db.orders.updateOne({ _id: 999 }, { $set: { status: "paid" } })

db.orders.updateOne({ _id: 101 }, { status: "shipped" })

db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "pen" } })

db.orders.updateOne({ _id: 101 }, { $push: { items: "pen" } })

db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "book" }, $push: { items: "book" } })

db.orders.findOne({ _id: 101 })

db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })

db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })

db.visits.findOne({ _id: "home" })

db.orders.findOneAndUpdate({ status: "new" }, { $set: { status: "picked" } }, { returnDocument: "after" })

db.orders.deleteOne({ _id: 102 })

db.orders.find({}, { _id: 1, status: 1 }).toArray()
```

```text
db.orders.insertMany([{ _id: 101, status: "new", total: 40, items: ["pen"] }, { _id: 102, status: "new", total: 15, items: [] }])
{ acknowledged: true, insertedIds: { '0': 101, '1': 102 } }
db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 0,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 999 }, { $set: { status: "paid" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 0,
  modifiedCount: 0,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { status: "shipped" })
Uncaught MongoInvalidArgumentError: Update document requires atomic operators
db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "pen" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 0,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { $push: { items: "pen" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "book" }, $push: { items: "book" } })
Uncaught MongoServerError: Updating the path 'items' would create a conflict at 'items'
db.orders.findOne({ _id: 101 })
{ _id: 101, status: 'paid', total: 40, items: [ 'pen', 'pen' ] }
db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })
{
  acknowledged: true,
  insertedId: 'home',
  matchedCount: 0,
  modifiedCount: 0,
  upsertedCount: 1
}
db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
db.visits.findOne({ _id: "home" })
{ _id: 'home', n: 2, since: '2026-01-01' }
db.orders.findOneAndUpdate({ status: "new" }, { $set: { status: "picked" } }, { returnDocument: "after" })
{ _id: 102, status: 'picked', total: 15, items: [] }
db.orders.deleteOne({ _id: 102 })
{ acknowledged: true, deletedCount: 1 }
db.orders.find({}, { _id: 1, status: 1 }).toArray()
[ { _id: 101, status: 'paid' } ]
```

### Walkthrough

- The first `updateOne` found the order and changed it: `matchedCount: 1`, `modifiedCount: 1`. A repeat of the same command found the document but there is nothing to change: `modifiedCount: 0`. The operation is not an error, so “success” is judged by the counters and not by the absence of an exception.
- A filter on the non-existent `_id: 999` returned `matchedCount: 0`: there is no exception, nothing was just found.
- An update without operators (`{ status: "shipped" }`) was rejected by the driver: `Update document requires atomic operators`. Replacing a whole document is a separate operation, `replaceOne`.
- `$addToSet` did not add `'pen'` because the element already exists (`modifiedCount: 0)` while `$push` added a duplicate. Two operators over one field in one command give a path conflict (`would create a conflict at 'items'`).
- `upsert: true` created the document `home` on the first call (`upsertedCount: 1`, the `$setOnInsert` fields are written only on creation) and updated it on the second (`modifiedCount: 1`, `n` became 2). The operation is atomic for one document so the counter does not lose increments.
- `findOneAndUpdate` with `returnDocument: "after"` changed the order and returned the new version and `deleteOne` returned `deletedCount: 1`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a counter, a balance, an increment | `$inc` in one `updateOne` | read, compute, write in the application: lost updates |
| create a document if it does not exist | `upsert: true` with a unique condition | “find, then insert”: a race |
| add an element without duplicates | `$addToSet` | `$push` if duplicates are acceptable |
| find and change in one action and get the result | `findOneAndUpdate` | `find` + `update`: the document could change in between |
| replace a document entirely | `replaceOne` | `updateOne` without operators: an error |
| changing several documents as one whole | a transaction ([module 08](../08-transactions-and-consistency/basics.en.md)) | `updateMany`: only each write is atomic separately |
| delete many documents | `deleteMany` with a precise filter | `deleteMany({})`: it deletes everything |

Comparison with analogues: In SQL the same operations are `INSERT`, `SELECT`, `UPDATE`, `DELETE` ([SQL module 05](../../../sql/modules/05-data-modification/basics.en.md)) but a filter is written there as the text `WHERE` and in MongoDB as a document; update operators replace expressions like `SET x = x + 1`. In a relational database any command is atomic and changing several rows is also done in one transaction; in MongoDB atomicity is guaranteed at the document level so related data is often nested into one document ([modelling](../04-data-modeling/basics.en.md)). Drivers in applications return the same counters ([MongoDB in applications](../16-mongodb-in-applications/basics.en.md)).

## Try it yourself

1. What does `updateOne` return if the filter found nothing and will there be an exception?
2. How does `$addToSet` differ from `$push`?
3. Why is `upsert` with `$inc` reliable as a visit counter?

<details>
<summary>Answers</summary>

1. A result document with `matchedCount: 0` and `modifiedCount: 0`; there is no exception (scenario).
2. `$addToSet` adds an element only if it is not there yet; `$push` always adds, a duplicate included (scenario).
3. An operation on one document is atomic and `upsert` creates the document if absent so increments are not lost and `$setOnInsert` is written only on creation (scenario).

</details>

## Summary

- A MongoDB operation is a filter plus an action; the result is a document with counters.
- A change is described by the operators `$set`, `$inc`, `$push`, `$addToSet`, `$unset`; without operators `updateOne` is rejected.
- Success is judged by `matchedCount`, `modifiedCount` and `deletedCount` and not by the absence of an error.
- `upsert` creates a document if absent; `findOneAndUpdate` finds and changes a document in one step.
- A write of one document is atomic; several documents change atomically only in a transaction.

**Next:** the filters in this module were simple. How to build conditions with logic, arrays and nested fields is in [module 03](../03-querying/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
