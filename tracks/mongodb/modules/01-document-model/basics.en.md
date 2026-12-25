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
updated: 2026-12-24
---

# The document model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md) · **Time:** ~2 h

## What this module is about

Knowledge of SQL is enough to compare the approaches to a document database: tables and rows are replaced by collections and documents. By the end of the module the reader can:

- write and read a document with nested objects and arrays;
- name the BSON types and understand why they matter;
- map SQL and MongoDB notions and explain what a “flexible schema” means.

## The model: a folder of documents

A relational database spreads data over tables and restores the links with joins. In MongoDB the unit of storage is a **document**: a JSON-like record that can hold nested objects and arrays. The analogy is a folder of papers for one order: the invoice, the list of goods and the address lie together and not in three different cabinets. Documents are kept in **collections**, the analogue of tables. A document is stored in the binary format **BSON** (binary JSON): it resembles JSON but adds types — a date, `ObjectId`, the exact decimal number `Decimal128` — and so a “number” in MongoDB comes in different kinds.

```mermaid
flowchart LR
  DB["database"] --> C["collection"]
  C --> D1["document"]
  C --> D2["document"]
  D1 --> F["fields: scalars, objects, arrays"]
```

## Preparation

The examples run in the `mongosh` shell against MongoDB 8.3. The server is convenient to start in a container with a single-node replica set (a replica set is needed by the modules about transactions and change streams and does not hinder the others). The container is disposable: `docker rm -f learn-mongo` removes it together with the data.

```bash
docker run -d --name learn-mongo -p 27017:27017 mongo:8 --replSet rs0 --bind_ip_all
docker exec learn-mongo mongosh --quiet --eval 'rs.initiate({_id: "rs0", members: [{_id: 0, host: "localhost:27017"}]})'
docker exec -it learn-mongo mongosh
```

In the opened `mongosh` prompt choose a database and run the examples one after another (the database is created on the first write):

```javascript
use shop
```

The sections below run in order on an empty collection `products`. The `mongosh` output is shown as the shell prints it; `ObjectId` values and times differ on another machine.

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

## A scenario: BSON types and a flexible schema

The collection `items` where the price of one product got in as a number and of another as a string. The experiment shows that the database does not reject such documents, how the type affects queries and sums and how `Decimal128` differs from an ordinary floating-point number. The results are printed by the `print` function, so arrays are shown more compactly than in interactive `mongosh`; `.acknowledged` hides the random insert identifier.

```javascript
db.items.insertOne({ title: "Pen", price: 1.1 }).acknowledged

db.items.insertOne({ title: "Pad", price: "1.10" }).acknowledged

db.items.find({}, { _id: 0, title: 1, price: 1 }).sort({ title: 1 })

db.items.find({ price: { $type: "string" } }, { _id: 0, title: 1 })

db.items.countDocuments({ _id: { $type: "objectId" } })

db.items.aggregate([{ $group: { _id: null, total: { $sum: "$price" } } }])

0.1 + 0.2

db.items.aggregate([{ $limit: 1 }, { $project: { _id: 0, s: { $add: [NumberDecimal("0.1"), NumberDecimal("0.2")] } } }])

db.items.insertOne({ _id: 7, title: "Cup" }).acknowledged

db.items.insertOne({ _id: 7, title: "Another cup" })
```

```text
db.items.insertOne({ title: "Pen", price: 1.1 }).acknowledged
true
db.items.insertOne({ title: "Pad", price: "1.10" }).acknowledged
true
db.items.find({}, { _id: 0, title: 1, price: 1 }).sort({ title: 1 })
[ { title: 'Pad', price: '1.10' }, { title: 'Pen', price: 1.1 } ]
db.items.find({ price: { $type: "string" } }, { _id: 0, title: 1 })
[ { title: 'Pad' } ]
db.items.countDocuments({ _id: { $type: "objectId" } })
2
db.items.aggregate([{ $group: { _id: null, total: { $sum: "$price" } } }])
[ { _id: null, total: 1.1 } ]
0.1 + 0.2
0.30000000000000004
db.items.aggregate([{ $limit: 1 }, { $project: { _id: 0, s: { $add: [NumberDecimal("0.1"), NumberDecimal("0.2")] } } }])
[ { s: Decimal128('0.3') } ]
db.items.insertOne({ _id: 7, title: "Cup" }).acknowledged
true
db.items.insertOne({ _id: 7, title: "Another cup" })
Uncaught MongoServerError: E11000 duplicate key error collection: m_01.items index: _id_ dup key: { _id: 7 }
```

### Walkthrough

- Both inserts passed: the schema is flexible and the collection does not require one type for the field `price`. `Pen` has the number `1.1` as the price and `Pad` the string `'1.10'`.
- The query by `$type: "string"` finds only `Pad`: types take part in comparison and `'1.10'` is not equal to `1.1`. The database does not catch errors of this kind; a validation schema does (the module about validation).
- An identifier that is not set explicitly is created by the driver or the server: both documents got an `ObjectId` (the counter shows 2).
- `$sum` ignores non-numeric values: the sum is `1.1` and the string `'1.10'` did not get into it. A silent understatement of a total is a typical trace of mixed types.
- `0.1 + 0.2` in JavaScript is `0.30000000000000004`: floating-point numbers are stored in binary form. For money `Decimal128` is used: `$add` of two `Decimal128` gives the exact `0.3`.
- An explicit `_id: 7` was accepted and a repeated insert with the same `_id` was rejected with the error `E11000 duplicate key`: `_id` is always unique in a collection.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| data naturally forms an aggregate (an order with lines, a profile with addresses) | a document with nested data | spreading over five tables |
| objects have different sets of fields (a product catalogue) | a flexible schema | a table with dozens of empty columns |
| complex many-to-many links, many joins | a relational database ([SQL](../../../sql/overview.en.md)) | documents referring to each other |
| strict transactions across many entities | a relational database although MongoDB has transactions | denormalized documents |
| money and exact sums | `Decimal128` | `double`: it accumulates error |
| a quick prototype with a changing structure | MongoDB | a schema that has to be migrated often |

Comparison with analogues: A relational database ([PostgreSQL](../../../postgresql/overview.en.md), [SQL](../../../sql/overview.en.md)) stores data in normalized form and ensures integrity with constraints; joins assemble data on reads. A document database stores data the way the application reads it and saves joins but duplicates and consistency are left to the developer. PostgreSQL can store JSON (`jsonb`) so a small share of “document” data does not need a separate DBMS. Graph, columnar ([ClickHouse](../../../clickhouse/overview.en.md)) and key-value ([Redis](../../../redis/overview.en.md)) databases solve other tasks.

## Try it yourself

1. What happens if a document without the field `_id` is inserted into a collection?
2. Why did `$sum` over the field `price` give `1.1` although there are two documents with a price?
3. Why is `Decimal128` chosen for money and not an ordinary number?

<details>
<summary>Answers</summary>

1. The driver or the server adds an `_id` of type `ObjectId`: every document has the field and it is unique in a collection (section “A document”, scenario).
2. In the second document `price` is the string `'1.10'` and `$sum` ignores non-numeric values (scenario).
3. A floating-point number is stored in binary form and gives errors (`0.1 + 0.2`) while `Decimal128` stores a decimal fraction exactly (scenario).

</details>

## Summary

- A document is a JSON-like record with nested objects and arrays; documents live in collections.
- BSON adds types to JSON: `ObjectId`, a date, `Decimal128`; the type of a value takes part in queries and sums.
- Every document has an `_id` that is unique in a collection; the maximum document size is 16 MiB.
- The schema is flexible but not absent: its uniformity is the responsibility of the application or validation.
- Links between data are either nested into a document or stored as references and assembled through `$lookup`.

**Next:** one document can be written and read. The full set of operations — insert, find, update and delete — is in [module 02](../02-crud/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
