---
title: "Schema validation and evolution: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Schema validation and evolution: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Levels and action

```javascript
db.legacy.insertOne({ _id: 1, name: "old" });          // no validator yet
db.runCommand({ collMod: "legacy",
  validator: { $jsonSchema: { required: ["name", "version"] } },
  validationLevel: "moderate" });
printjson(db.legacy.updateOne({ _id: 1 }, { $set: { name: "still old" } }).modifiedCount);
try { db.legacy.insertOne({ name: "new" }); } catch (e) { print(e.code); }
```

```text
1
121
```

`moderate` does not touch already non-conforming documents on update but checks new ones.

```javascript
db.runCommand({ collMod: "legacy", validationAction: "warn", validationLevel: "strict" });
db.legacy.insertOne({ _id: 2, name: "accepted with a warning in the log" });
db.legacy.countDocuments()
```

```text
2
```

## Finding offenders

```javascript
db.legacy.find({ $nor: [{ $jsonSchema: { required: ["name", "version"] } }] }, { _id: 1 }).toArray()
```

```text
[ { _id: 1 }, { _id: 2 } ]
```

## A migration

```javascript
db.legacy.updateMany(
  { version: { $exists: false } },
  [{ $set: { version: 2, title: "$name" } }, { $unset: "name" }],
  { bypassDocumentValidation: true });
db.legacy.find().sort({ _id: 1 }).toArray()
```

```text
[
  { _id: 1, version: 2, title: 'still old' },
  { _id: 2, version: 2, title: 'accepted with a warning in the log' }
]
```

A pipeline update renames a field on the server.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
