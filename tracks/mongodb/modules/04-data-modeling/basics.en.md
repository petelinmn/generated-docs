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
updated: 2026-12-24
---

# Data modeling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Querying](../03-querying/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 03](../03-querying/basics.en.md) documents were queried and how they are built was taken as given. Now the structure of documents is chosen consciously. By the end of the module the reader can:

- decide whether to nest related data in a document or to store a reference;
- apply a snapshot of a value where history matters and be aware of the cost of duplication;
- join collections with `$lookup` and limit the growth of arrays.

## The model: what is read together is stored together

In a relational database the schema is designed from the data: entities, normal forms, links. In MongoDB it is designed **from the queries**: the data that is read together goes into one document. The analogy is a suitcase for a trip: things needed together lie in one compartment and rarely needed ones in another. There are two ways to link data. **Embedding**: child data lies inside the document and an order with its lines is read with one query. **A reference**: the document stores the identifier of another document and `$lookup` or a second query glues them. Embedding reads faster and changes atomically; a reference does not breed copies and does not inflate the document.

```mermaid
flowchart LR
  subgraph E["Embedding"]
    O1["order"] --- L1["lines inside"]
  end
  subgraph R["Reference"]
    P1["post"] -->|"authorId"| A1["author"]
  end
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections use the collections `orders`, `authors` and `posts`; to run them again the collections are reset with `db.orders.drop()`, `db.authors.drop()` and `db.posts.drop()`.

```javascript
use shop
db.orders.drop()
db.authors.drop()
db.posts.drop()
```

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

## A scenario: a snapshot and a reference, the cost of duplication

What happens to the order total if the price of a product changed later, when a copy of a value is better and when a reference, how much updating duplicates costs and why an array must not be unbounded. Document sizes are measured by the function `bsonsize`.

```javascript
db.products.insertOne({ _id: "pen", title: "Pen", price: 2 }).acknowledged

db.orders.insertMany([{ _id: 1, lines: [{ sku: "pen", qty: 3, price: 2 }] }, { _id: 2, lines: [{ sku: "pen", qty: 3 }] }])

db.products.updateOne({ _id: "pen" }, { $set: { price: 3 } }).modifiedCount

db.orders.findOne({ _id: 1 }).lines.reduce((s, l) => s + l.qty * l.price, 0)

db.orders.aggregate([{ $match: { _id: 2 } }, { $unwind: "$lines" }, { $lookup: { from: "products", localField: "lines.sku", foreignField: "_id", as: "p" } }, { $project: { _id: 0, total: { $multiply: ["$lines.qty", { $first: "$p.price" }] } } }])

db.authors.insertOne({ _id: 1, name: "Ada" }).acknowledged

db.posts.insertMany([{ _id: 1, authorId: 1, authorName: "Ada" }, { _id: 2, authorId: 1, authorName: "Ada" }])

db.authors.updateOne({ _id: 1 }, { $set: { name: "Ada Lovelace" } }).modifiedCount

db.posts.updateMany({ authorId: 1 }, { $set: { authorName: "Ada Lovelace" } }).modifiedCount

Math.floor(16 * 1024 * 1024 / bsonsize({ _id: ObjectId(), user: "ada", text: "Nice post!", at: ISODate("2026-01-01") }))

bsonsize({ lines: Array.from({ length: 1000 }, (_, i) => ({ sku: "s" + i, qty: 1, price: 2 })) })
```

```text
db.products.insertOne({ _id: "pen", title: "Pen", price: 2 }).acknowledged
true
db.orders.insertMany([{ _id: 1, lines: [{ sku: "pen", qty: 3, price: 2 }] }, { _id: 2, lines: [{ sku: "pen", qty: 3 }] }])
{ acknowledged: true, insertedIds: { '0': 1, '1': 2 } }
db.products.updateOne({ _id: "pen" }, { $set: { price: 3 } }).modifiedCount
1
db.orders.findOne({ _id: 1 }).lines.reduce((s, l) => s + l.qty * l.price, 0)
6
db.orders.aggregate([{ $match: { _id: 2 } }, { $unwind: "$lines" }, { $lookup: { from: "products", localField: "lines.sku", foreignField: "_id", as: "p" } }, { $project: { _id: 0, total: { $multiply: ["$lines.qty", { $first: "$p.price" }] } } }])
[ { total: 9 } ]
db.authors.insertOne({ _id: 1, name: "Ada" }).acknowledged
true
db.posts.insertMany([{ _id: 1, authorId: 1, authorName: "Ada" }, { _id: 2, authorId: 1, authorName: "Ada" }])
{ acknowledged: true, insertedIds: { '0': 1, '1': 2 } }
db.authors.updateOne({ _id: 1 }, { $set: { name: "Ada Lovelace" } }).modifiedCount
1
db.posts.updateMany({ authorId: 1 }, { $set: { authorName: "Ada Lovelace" } }).modifiedCount
2
Math.floor(16 * 1024 * 1024 / bsonsize({ _id: ObjectId(), user: "ada", text: "Nice post!", at: ISODate("2026-01-01") }))
243148
bsonsize({ lines: Array.from({ length: 1000 }, (_, i) => ({ sku: "s" + i, qty: 1, price: 2 })) })
43797
```

### Walkthrough

- Order 1 stores the price in the order line (a snapshot) and order 2 only the SKU. After the product price rose from 2 to 3 the total of order 1 stayed `6` (the price at the time of purchase) and the total of order 2 computed through `$lookup` became `9`: a reference always points to the current value. A historical fact needs a snapshot.
- The author's name is duplicated in the posts. Renaming the author touched one record in `authors` while the records in `posts` had to be updated separately: `updateMany` changed 2 documents. The more copies there are, the more expensive the update is and until it finishes the data diverges.
- A document is limited to 16 MiB. One comment weighs about 69 bytes (`bsonsize`), so about 243 thousand such comments would fit into a document; in practice an array that grows without bound gets in the way long before the limit: every read and write handles the whole document. A thousand order lines take about 43 KB.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| an order and its lines are read together | embedding | a reference: an extra query |
| a profile and three addresses | embedding (one to many but “few”) | a separate collection of addresses |
| an author and tens of thousands of posts | a reference from a post to the author | an array of posts in the author document |
| a value must keep history (a price, a name at the time of the order) | a snapshot: a copy in the document | a reference to a changing reference table |
| many-to-many data (students and courses) | references (an array of identifiers with a bounded size or a separate collection) | embedding on both sides |
| data changes often and separately | a reference | embedding: the whole document is rewritten |
| integrity between documents is needed | references and transactions | embedding duplicates without an update process |

Comparison with analogues: In a relational database ([SQL: schema design](../../../sql/modules/13-schema-design/basics.en.md)) normalization is the default choice and the database performs joins. In a document database data is nested by default and references are written where nesting does not suit; `$lookup` exists but on large collections costs more than a join with an index. The 16 MiB limit and the atomicity of one document make a document boundary a consistency boundary. Other document stores ([Redis](../../../redis/overview.en.md) with JSON, [OpenSearch](../../../opensearch/overview.en.md)) are similar but with different limits.

## Try it yourself

1. Why did the total of order 1 not change when the product price rose?
2. What has to be done if the author's name is copied into posts and the author changed the name?
3. Why is an array of comments inside a post document better limited even if 16 MiB is far away?

<details>
<summary>Answers</summary>

1. The order line stores a snapshot of the price at the time of purchase; a reference to the product would show the current price (scenario).
2. Update the name in every post, for example with `updateMany`; until the update finishes the copies diverge (scenario).
3. Every read and write handles the whole document so a growing array slows everything long before the size limit; such data is moved to a separate collection (scenario).

</details>

## Summary

- Documents are designed from queries: what is read together is stored together.
- Embedding gives a read in one query and an atomic change; a reference does not breed copies and suits unbounded and shared data.
- A copy of a value is justified where history matters (the price at the time of the order); other copies have to be updated.
- A document size is limited to 16 MiB and arrays must not grow without bounds.
- Integrity between documents is ensured by the application or a transaction and not by a foreign key.

**Next:** queries over large collections must be fast. How indexes are built and when they help is in [module 05](../05-indexes/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Schema design patterns](https://www.mongodb.com/docs/manual/data-modeling/design-patterns/)
- [MongoDB Manual: $lookup](https://www.mongodb.com/docs/manual/reference/operator/aggregation/lookup/)
