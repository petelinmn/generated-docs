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
updated: 2026-12-16
---

# Schema validation and evolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Data modeling](../04-data-modeling/overview.en.md) · **Time:** ~2 h

The module is about checking documents and safely changing their shape. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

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

## What to remember

- Flexibility with rules
- Checked on write
- Check old data with a query
- Change in stages
- A document version helps

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
