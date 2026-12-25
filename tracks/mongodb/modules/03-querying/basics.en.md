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
updated: 2026-12-24
---

# Querying: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 02](../02-crud/basics.en.md) the filters were simple. Real queries contain logic, nested fields and arrays. By the end of the module the reader can:

- build conditions with comparison operators, `$or`, `$in` and regular expressions;
- search arrays, including several fields of one element (`$elemMatch`);
- sort unambiguously and split a result into pages by key.

## The model: a filter as a pattern

A filter in MongoDB is a **pattern**: a document where conditions can be written instead of values. `{ total: 75 }` means “the field `total` equals 75” and `{ total: { $gt: 50, $lt: 100 } }` means “greater than 50 and less than 100”. Conditions on different fields are joined with **AND** and `$or` expresses **OR**. The analogy is a stencil: documents that “fall into the cut-outs” of the stencil join the result. The search goes over nested fields (the dotted notation `"address.city"`) and over arrays: a condition on an array field is satisfied if **at least one** element satisfies it. The main trap follows from this rule: two conditions on an array of documents are checked separately and not for one and the same element.

```mermaid
flowchart LR
  P["filter pattern"] --> C["compare each document"]
  C -->|"match"| R["result cursor"]
  R --> S["sort, skip, limit"]
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections use the collection `orders` from the section “Data”; to run them again the collection is reset with `db.orders.drop()`.

```javascript
use shop
db.orders.drop()
```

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

## A scenario: arrays, missing fields and key-based pages

The same four orders. The experiment analyses the trap of conditions on elements of an array of documents, the meaning of `null` and `$exists`, negation over an array and paging by key instead of `skip`. The results are printed by the `print` function; identifiers are obtained with `.map(d => d._id)`.

```javascript
db.orders.find({ "items.sku": "pen", "items.qty": { $gt: 5 } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ "items.sku": "pen", "items.qty": 2 }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ items: { $elemMatch: { sku: "pen", qty: { $gt: 5 } } } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ items: { $elemMatch: { sku: "pen", qty: 2 } } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ "items.sku": { $ne: "pen" } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ items: { $size: 0 } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ coupon: null }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ coupon: { $exists: true } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({}, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()

db.orders.find({ $or: [{ total: { $lt: 75 } }, { total: 75, _id: { $gt: 3 } }] }, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()
```

```text
db.orders.find({ "items.sku": "pen", "items.qty": { $gt: 5 } }, { _id: 1 }).toArray().map(d => d._id)
[ 1 ]
db.orders.find({ "items.sku": "pen", "items.qty": 2 }, { _id: 1 }).toArray().map(d => d._id)
[ 3 ]
db.orders.find({ items: { $elemMatch: { sku: "pen", qty: { $gt: 5 } } } }, { _id: 1 }).toArray().map(d => d._id)
[ 1 ]
db.orders.find({ items: { $elemMatch: { sku: "pen", qty: 2 } } }, { _id: 1 }).toArray().map(d => d._id)
[]
db.orders.find({ "items.sku": { $ne: "pen" } }, { _id: 1 }).toArray().map(d => d._id)
[ 2, 4 ]
db.orders.find({ items: { $size: 0 } }, { _id: 1 }).toArray().map(d => d._id)
[ 4 ]
db.orders.find({ coupon: null }, { _id: 1 }).toArray().map(d => d._id)
[ 1, 2, 3, 4 ]
db.orders.find({ coupon: { $exists: true } }, { _id: 1 }).toArray().map(d => d._id)
[]
db.orders.find({}, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()
[ { _id: 2, total: 120 }, { _id: 3, total: 75 } ]
db.orders.find({ $or: [{ total: { $lt: 75 } }, { total: 75, _id: { $gt: 3 } }] }, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()
[ { _id: 4, total: 75 }, { _id: 1, total: 30 } ]
```

### Walkthrough

- Two conditions on array fields without `$elemMatch` are checked independently of each other: `{ "items.sku": "pen", "items.qty": 2 }` found order 3 although it has no pen with quantity 2: `sku: "pen"` is satisfied by the first element and `qty: 2` by the second (`pc`). A condition on one and the same element is set by `$elemMatch`: it returned an empty result for `pen` with `qty: 2` and order 1 for `pen` with `qty > 5`.
- `{ "items.sku": { $ne: "pen" } }` means “no element has `pen`”: orders 2 and 4 got in, the order with an empty array among them.
- `{ coupon: null }` matched all four orders because none has the field `coupon`: `null` matches a missing field too. The check “the field exists” is expressed by `$exists` (an empty result).
- Paging by key: the first page is sorted by `total` descending and `_id` (the identifier resolves equal totals). The second page continues after the last row of the first with the condition `total < 75` or (`total = 75` and `_id > 3`): the database does not scan skipped rows as `skip` would and pages do not jump on inserts.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a range of a number or a date | `{ $gte, $lt }` in one condition | two separate filters in the application |
| one of several values | `$in` | a chain of `$or` of equalities |
| several conditions on one element of an array of documents | `$elemMatch` | dotted paths: the conditions are met by different elements |
| “the field is absent” | `$exists: false` | `null`: it matches an empty value too |
| paging of large selections | a condition on the sort key | a large `skip`: the database scans the skipped rows |
| text search by a prefix | the regular expression `^abc` with an index | an arbitrary regular expression on a large collection |
| text search by meaning | a text or full-text search index ([module 15](../15-search-and-time-series/basics.en.md)) | `$regex` |

Comparison with analogues: In SQL a condition is written as the `WHERE` clause; an array is usually moved to a separate table and a condition on its elements is written with a join or `EXISTS` ([subqueries](../../../sql/modules/07-subqueries-and-cte/basics.en.md)). In MongoDB the array lies inside the document and is filtered in place but `$elemMatch` has to be specified explicitly. Paging by key (keyset) is faster than `OFFSET`/`skip` in both systems. For complex selections with grouping the aggregation pipeline is used ([module 06](../06-aggregation/basics.en.md)) and indexes for speed ([module 05](../05-indexes/basics.en.md)).

## Try it yourself

1. Which order does `{ "items.sku": "pen", "items.qty": 2 }` find and why is it not what was expected?
2. Why did `{ coupon: null }` match all orders?
3. Why does the second page need a condition on `total` and `_id` and not only on `total`?

<details>
<summary>Answers</summary>

1. Order 3: `sku: "pen"` and `qty: 2` are satisfied by different elements; `$elemMatch` gives the needed result (scenario).
2. `null` matches a missing field too and none of the orders has the field `coupon`; “the field exists” is checked by `$exists` (scenario).
3. Several orders have the same `total` (75): without `_id` some rows disappear or repeat at the page boundary (section “Sort and limit”, scenario).

</details>

## Summary

- A filter is a pattern document: conditions on different fields are joined with AND and `$or` gives OR.
- Nested fields are addressed with a dot and arrays match if at least one element fits.
- Several conditions on one element of an array of documents are written with `$elemMatch`.
- `null` matches a missing field too; the presence of a field is checked by `$exists`.
- Sorting must be unambiguous (add `_id`) and pages are better split by key and not with `skip`.

**Next:** filters find documents but is it worth nesting data into each other or referring to it? How to design documents is in [module 04](../04-data-modeling/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Query documents](https://www.mongodb.com/docs/manual/tutorial/query-documents/)
- [MongoDB Manual: Query an array](https://www.mongodb.com/docs/manual/tutorial/query-arrays/)
- [MongoDB Manual: $elemMatch](https://www.mongodb.com/docs/manual/reference/operator/query/elemMatch/)
- [MongoDB Manual: cursor.sort](https://www.mongodb.com/docs/manual/reference/method/cursor.sort/)
