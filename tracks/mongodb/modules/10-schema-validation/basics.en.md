---
title: "Schema validation and evolution: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Schema validation and evolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Data modeling](../04-data-modeling/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 04](../04-data-modeling/basics.en.md) the schema of documents was chosen at the design stage but the collection itself did not prevent writing anything. Now the database checks the rules. By the end of the module the reader can:

- set field rules through `$jsonSchema` and read the reason for a rejection;
- introduce rules into an already filled collection and find violators;
- choose `validationLevel` and `validationAction` and repair data with an update pipeline.

## The model: a doorman at the entrance

By default MongoDB accepts any document and this is convenient for a prototype but as an application grows garbage accumulates: an age as a string, an email without `@`. **Schema validation** is a doorman at the entrance of a collection: every write passes a check against rules written as **JSON Schema** (`$jsonSchema`): which fields are required, what type they have and what bounds. The rules are stored in the collection itself. Two settings determine the strictness: **`validationAction`** (what to do with a violator: `error` rejects, `warn` lets it in and writes a warning to the log) and **`validationLevel`** (whom to check: `strict` all writes, `moderate` only documents that already match the rules). The flexibility of the schema is kept: rules can be added and changed on a live collection.

```mermaid
flowchart LR
  W["insert / update"] --> V{"validator: $jsonSchema"}
  V -->|"valid"| S["stored"]
  V -->|"invalid, action = error"| E["rejected: code 121"]
  V -->|"invalid, action = warn"| L["stored + log warning"]
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections use the collection `users` and the scenario `members`; to run the examples again the collections are reset with `db.users.drop()` and `db.members.drop()`.

```javascript
use shop
db.users.drop()
db.members.drop()
```

## A collection with rules

```javascript
db.createCollection("users", { validator: { $jsonSchema: {
  bsonType: "object",
  required: ["email", "age"],
  properties: {
    email: { bsonType: "string", pattern: "@" },
    age: { bsonType: "int", minimum: 0 }
  }
} } });
db.users.insertOne({ email: "a@x.com", age: NumberInt(30) })
```

```text
{
  acknowledged: true,
  insertedId: ObjectId('6b22b232d15a5634f53a0c0c')
}
```

## A rejected document

```javascript
try {
  db.users.insertOne({ email: "nope", age: NumberInt(-1) });
} catch (e) {
  print(e.code, e.message);
  printjson(e.errInfo.details.schemaRulesNotSatisfied[0].propertiesNotSatisfied.map(p => p.propertyName));
}
```

```text
121 Document failed validation
[
  'email',
  'age'
]
```

`errInfo` lists the properties that failed the check.

## A scenario: introducing rules into an already filled collection

The collection `members` already holds data and among it an invalid document: an email without `@` and an age as a string. The scenario shows how to switch a schema on the fly, find violators, how the levels `moderate` and `strict` differ, how to repair data with an update pipeline and what the action `warn` does.

```javascript
const schema = { bsonType: "object", required: ["email", "age"], properties: { email: { bsonType: "string", pattern: "@" }, age: { bsonType: "int", minimum: 0 } } }

db.members.insertMany([{ _id: 1, email: "ann@x.com", age: 30 }, { _id: 2, email: "bob", age: "41" }]).acknowledged

db.runCommand({ collMod: "members", validator: { $jsonSchema: schema }, validationLevel: "moderate", validationAction: "error" }).ok

db.members.find({ $nor: [{ $jsonSchema: schema }] }, { email: 1, age: 1 })

db.members.updateOne({ _id: 2 }, { $set: { note: "checked" } }).modifiedCount

db.runCommand({ collMod: "members", validationLevel: "strict" }).ok

db.members.updateOne({ _id: 2 }, { $set: { note: "checked again" } })

db.members.updateOne({ _id: 2 }, [{ $set: { age: { $toInt: "$age" }, email: { $concat: ["$email", "@x.com"] } } }]).modifiedCount

db.members.find({ $nor: [{ $jsonSchema: schema }] }).toArray().length

db.members.insertOne({ email: "eve@x.com", age: 25 }).acknowledged

db.members.insertOne({ email: "zed@x.com", age: 25.5 })

db.runCommand({ collMod: "members", validationAction: "warn" }).ok

db.members.insertOne({ email: "zed", age: -1 }).acknowledged

db.members.countDocuments()
```

```text
const schema = { bsonType: "object", required: ["email", "age"], properties: { email: { bsonType: "string", pattern: "@" }, age: { bsonType: "int", minimum: 0 } } }
db.members.insertMany([{ _id: 1, email: "ann@x.com", age: 30 }, { _id: 2, email: "bob", age: "41" }]).acknowledged
true
db.runCommand({ collMod: "members", validator: { $jsonSchema: schema }, validationLevel: "moderate", validationAction: "error" }).ok
1
db.members.find({ $nor: [{ $jsonSchema: schema }] }, { email: 1, age: 1 })
[ { _id: 2, email: 'bob', age: '41' } ]
db.members.updateOne({ _id: 2 }, { $set: { note: "checked" } }).modifiedCount
1
db.runCommand({ collMod: "members", validationLevel: "strict" }).ok
1
db.members.updateOne({ _id: 2 }, { $set: { note: "checked again" } })
Uncaught MongoServerError: Plan executor error during update :: caused by :: Document failed validation
db.members.updateOne({ _id: 2 }, [{ $set: { age: { $toInt: "$age" }, email: { $concat: ["$email", "@x.com"] } } }]).modifiedCount
1
db.members.find({ $nor: [{ $jsonSchema: schema }] }).toArray().length
0
db.members.insertOne({ email: "eve@x.com", age: 25 }).acknowledged
true
db.members.insertOne({ email: "zed@x.com", age: 25.5 })
Uncaught MongoServerError: Document failed validation
db.runCommand({ collMod: "members", validationAction: "warn" }).ok
1
db.members.insertOne({ email: "zed", age: -1 }).acknowledged
true
db.members.countDocuments()
4
```

### Walkthrough

- The rules were added with `collMod` to an existing collection: old documents are neither checked nor changed. The query `$nor: [{ $jsonSchema: schema }]` finds documents that violate the schema: document 2 was found.
- On the `moderate` level only inserts and changes of documents that already matched the schema are checked; the violator 2 was updated (`note`) without an error. After the switch to `strict` the same change is rejected: `Document failed validation`. The strict level checks any document on write.
- The repair with an update pipeline `[{ $set: { age: { $toInt: "$age" }, email: { $concat: [...] } } }]` computes new values from old ones in one operation. The resulting document matches the schema so `strict` accepted it; there are no violators any more (0).
- A new insert with `age: 25` is accepted and with `25.5` rejected: `bsonType: "int"` does not allow a fractional number. `mongosh` stores integer JavaScript numbers as `int`.
- `validationAction: "warn"` does not reject a document but writes a warning to the server log: a document with the email `zed` and the age `-1` was inserted and the collection has 4 documents. This mode is convenient for introducing rules safely: look at the log first and then switch `error` on.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| several applications write to one collection | validation in the database | an agreement “everyone writes correctly” |
| required fields, types, ranges | `$jsonSchema` | a check only in the application |
| the collection already holds old data | `moderate`, then a repair and `strict` | `strict` at once: old documents cannot be changed |
| introducing rules safely | `warn`, then `error` | `error` at once in production |
| repairing the shape of data | an update pipeline with `$set` and `$toInt` | a loop in the application |
| complex business logic (links between documents) | application code and transactions | a validator: it sees only one document |
| a prototype with an undefined schema | no validator | strict rules that change every day |

Comparison with analogues: In a relational database the schema is set by `CREATE TABLE` and the constraints `CHECK`, `NOT NULL` and foreign keys ([SQL: DDL](../../../sql/modules/06-ddl-and-constraints/basics.en.md)) and it cannot be changed without a migration. In MongoDB a schema is optional and changes on the fly and validation works on write and only within one document: there is no referential integrity. For typed clients a check in the application is added ([Pydantic](../../../python/libraries/pydantic/overview.en.md), [MongoDB in applications](../16-mongodb-in-applications/basics.en.md)); the two checks complement each other.

## Try it yourself

1. What does `collMod` do to the documents already in the collection?
2. How does `moderate` differ from `strict`?
3. What is the `warn` mode for?

<details>
<summary>Answers</summary>

1. It adds rules for future writes and neither checks nor changes existing documents; violators are found with the query `$nor: [{ $jsonSchema: ... }]` (scenario).
2. `moderate` checks only documents that already match the schema and a violator is updated without an error; `strict` checks any document on write (scenario).
3. It lets a violator in and writes a warning to the log so rules can be introduced without rejections and then switched to `error` (scenario).

</details>

## Summary

- Schema validation is stored in the collection and runs on write; rules are set through `$jsonSchema`.
- A rejection has the code `121` and details in `errInfo`.
- `validationAction` chooses to reject (`error`) or to warn (`warn`); `validationLevel` to check all writes (`strict`) or only those matching the rules (`moderate`).
- Rules can be introduced on a live collection through `collMod`; existing data is not changed.
- Data is repaired with an update pipeline; violators are found through `$nor` and `$jsonSchema`.

**Next:** rules check a write but what if it is necessary to react to changes? Change streams are in [module 11](../11-change-streams/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
