---
title: "Indexes: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Indexes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Querying](../03-querying/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 03](../03-querying/basics.en.md) queries found documents by scanning the whole collection and in [module 04](../04-data-modeling/basics.en.md) documents were designed for queries. Now queries are sped up with indexes. By the end of the module the reader can:

- create single and compound indexes and check through `explain` whether an index was used;
- choose the order of fields in a compound index by the ESR rule;
- recognise a covered query and understand the cost of indexes.

## The model: a table of contents

An **index** in MongoDB is a separate structure (a B-tree) where field values are stored sorted and with references to documents. The analogy is the table of contents or the alphabetical index of a book: a topic is found without turning all the pages. Without an index the database reads the whole collection (the `COLLSCAN` stage); with an index it walks the tree (`IXSCAN`) and fetches the documents (`FETCH`). The price is space and write time: every insert and every change of an indexed field updates all indexes. What the planner did is shown by `explain("executionStats")`: how many keys and documents were examined for how many results.

```mermaid
flowchart LR
  Q["query"] --> P{"planner"}
  P -->|"no index"| C["COLLSCAN: read all documents"]
  P -->|"index"| I["IXSCAN: walk the index"]
  I --> F["FETCH documents"]
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections use the collection `orders`; to run them again it is reset with `db.orders.drop()`. The function `plan` from the section “Data and a helper” is defined once and is needed by all sections and the scenario. Identifiers in error messages differ on another machine.

```javascript
use shop
db.orders.drop()
```

## Data and a helper

```javascript
const docs = [];
for (let i = 1; i <= 10000; i++)
  docs.push({ _id: i, status: i % 4 ? "done" : "new", user: i % 100, total: (i * 37) % 1000, tags: ["t" + (i % 3), "all"] });
db.orders.insertMany(docs);
db.orders.countDocuments()
```

```text
10000
```

The `plan` function prints the stages of the winning plan and counters from `explain`:

```javascript
const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "");
const plan = c => { const e = c.explain("executionStats"); const s = e.executionStats;
  print(stages(e.queryPlanner.winningPlan), "| returned", s.nReturned, "keys", s.totalKeysExamined, "docs", s.totalDocsExamined); };
```

## A scan and an index

```javascript
plan(db.orders.find({ user: 7 }));
db.orders.createIndex({ user: 1 });
plan(db.orders.find({ user: 7 }))
```

```text
COLLSCAN | returned 100 keys 0 docs 10000
FETCH <- IXSCAN(user_1) | returned 100 keys 100 docs 100
```

Before it read 10000 documents for 100 results, after it 100.

## A scenario: the order of fields in a compound index

The query “new orders with a total of 900 or more sorted by user” and two compound indexes with the same set of fields in a different order. The function `plan` prints the stages of the winning plan and counters from `explain`. At the end there are a unique index and the trap with a missing field.

```javascript
db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, status: (i + 1) % 4 ? "done" : "new", user: (i + 1) % 100, total: ((i + 1) * 37) % 1000 }))).acknowledged

plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))

db.orders.createIndex({ status: 1, total: 1, user: 1 })

plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))

db.orders.dropIndex("status_1_total_1_user_1").ok

db.orders.createIndex({ status: 1, user: 1, total: 1 })

plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))

plan(db.orders.find({ user: 5 }))

plan(db.orders.find({ status: "new", user: 8 }, { _id: 0, status: 1, user: 1 }))

db.orders.getIndexes().map(i => i.name)

db.orders.createIndex({ code: 1 }, { unique: true })

db.orders.createIndex({ code: 1 }, { unique: true, partialFilterExpression: { code: { $exists: true } } })

db.orders.updateOne({ _id: 1 }, { $set: { code: "A" } }).modifiedCount

db.orders.updateOne({ _id: 2 }, { $set: { code: "A" } })
```

```text
db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, status: (i + 1) % 4 ? "done" : "new", user: (i + 1) % 100, total: ((i + 1) * 37) % 1000 }))).acknowledged
true
plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))
SORT <- COLLSCAN | returned 250 keys 0 docs 10000
db.orders.createIndex({ status: 1, total: 1, user: 1 })
status_1_total_1_user_1
plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))
FETCH <- SORT <- IXSCAN(status_1_total_1_user_1) | returned 250 keys 250 docs 250
db.orders.dropIndex("status_1_total_1_user_1").ok
1
db.orders.createIndex({ status: 1, user: 1, total: 1 })
status_1_user_1_total_1
plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))
FETCH <- IXSCAN(status_1_user_1_total_1) | returned 250 keys 275 docs 250
plan(db.orders.find({ user: 5 }))
COLLSCAN | returned 100 keys 0 docs 10000
plan(db.orders.find({ status: "new", user: 8 }, { _id: 0, status: 1, user: 1 }))
PROJECTION_COVERED <- IXSCAN(status_1_user_1_total_1) | returned 100 keys 100 docs 0
db.orders.getIndexes().map(i => i.name)
[ '_id_', 'status_1_user_1_total_1' ]
db.orders.createIndex({ code: 1 }, { unique: true })
Uncaught MongoServerError: Index build failed: <uuid>: Collection shop.orders ( <uuid> ) :: caused by :: E11000 duplicate key error collection: shop.orders index: code_1 dup key: { code: null }
db.orders.createIndex({ code: 1 }, { unique: true, partialFilterExpression: { code: { $exists: true } } })
code_1
db.orders.updateOne({ _id: 1 }, { $set: { code: "A" } }).modifiedCount
1
db.orders.updateOne({ _id: 2 }, { $set: { code: "A" } })
Uncaught MongoServerError: Plan executor error during update :: caused by :: E11000 duplicate key error collection: shop.orders index: code_1 dup key: { code: "A" }
```

### Walkthrough

- Without an index the plan is `SORT <- COLLSCAN`: all 10,000 documents were read for 250 results and then the result is sorted in memory.
- The index `{ status, total, user }` (equality, range, sort) uses keys (`keys 250`) but the `SORT` stage remains: the range on `total` breaks the order by `user` and the index does not give rows in the needed order.
- The index `{ status, user, total }` (equality, sort, range) removes `SORT`: rows come from the index already ordered by `user` and the range on `total` is checked inside the index. 275 keys and 250 documents were read. This is the ESR rule: equality, then sort, then range.
- A query by `user` without `status` cannot use an index that starts with `status` (the prefix): `COLLSCAN`.
- A query that needs only the index fields and a projection without `_id` is covered by the index: `PROJECTION_COVERED`, documents are not read (`docs 0`).
- A unique index on the field `code` was not created: no document has the field, i.e. the value “empty” repeats. A partial unique index with the condition `$exists` was created; the repeated value `"A"` was rejected with the error `E11000`.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a frequent query on one field | a single index | scanning the collection |
| a filter by equality and range plus a sort | a compound index by ESR: equality, sort, range | separate indexes on each field |
| a query reads only indexed fields | a covering index and a projection without `_id` | reading documents for two fields |
| a unique value (email, SKU) | a unique index | a uniqueness check in the application: races |
| uniqueness only among documents with the field | a partial unique index | a plain unique one: “empty” repeats |
| a collection of hundreds of documents | no index needed | indexes “just in case” |
| many writes and few reads | as few indexes as possible | an index on every field |

Comparison with analogues: The idea is the same as with indexes in a relational database ([SQL: indexes](../../../sql/modules/10-indexes/basics.en.md)): a B-tree, the leftmost-prefix rule, the price of writes. The differences: the order of fields in a compound index here follows ESR (equality, sort, range) and `explain` shows stages instead of a tree of nodes ([query plans](../07-query-plans/basics.en.md)). For text and time series there are special indexes ([module 15](../15-search-and-time-series/basics.en.md)); for arrays an index is built over the values of the elements.

## Try it yourself

1. Why did the index `{ status: 1, total: 1, user: 1 }` not remove the sort by `user` while `{ status: 1, user: 1, total: 1 }` did?
2. Can the index `{ status: 1, user: 1, total: 1 }` speed up a query only by `user`?
3. Why was the plain unique index on `code` not created?

<details>
<summary>Answers</summary>

1. The range on `total` stands before `user` and breaks the sort order; the order “equality, sort, range” (ESR) keeps it (scenario).
2. No: the index starts with `status` and the query does not use it; the plan is `COLLSCAN` (scenario).
3. The documents have no field `code` and the absence of a value counts as `null` for a unique index: it repeats. A partial index with the condition `$exists` helps (scenario).

</details>

## Summary

- An index is a sorted structure: without it a query reads the whole collection and with it walks the tree.
- The result is viewed through `explain("executionStats")`: the stages (`COLLSCAN`, `IXSCAN`, `FETCH`, `SORT`) and the numbers of examined keys and documents.
- The order of fields in a compound index: equality, sort, range (ESR); an index works by a prefix of fields.
- A covered query takes data from the index and does not read documents.
- Indexes cost space and write time: create them for real queries.

**Next:** an index speeds up queries but grouping and calculations need pipelines. Aggregation is in [module 06](../06-aggregation/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Indexes](https://www.mongodb.com/docs/manual/indexes/)
- [MongoDB Manual: ESR guideline](https://www.mongodb.com/docs/manual/tutorial/equality-sort-range-guideline/)
- [MongoDB Manual: TTL indexes](https://www.mongodb.com/docs/manual/core/index-ttl/)
- [MongoDB Manual: Partial indexes](https://www.mongodb.com/docs/manual/core/index-partial/)
