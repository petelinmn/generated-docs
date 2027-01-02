---
title: "Schema validation and evolution"
lang: en
track: mongodb
kind: module
doc: overview
slug: 10-schema-validation
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Schema validation and evolution

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A flexible schema does not mean "anything". A collection gets a **validator** with `$jsonSchema`; level and action set the strictness. The shape of data is changed gradually: document versioning and migrations.

## Key ideas

- Flexibility with rules
- Checked on write
- Check old data with a query
- Change in stages
- A document version helps

## Minimal example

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

## When you need this

- **Needed:** shared collections, several writers.
- **Excessive:** throwaway data.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a validator and an error |
| [2. Advanced](advanced.en.md) | levels, audit, migration |
| [3. Expert](expert.en.md) | evolution strategies |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: change streams](../11-change-streams/overview.en.md)
- [Replication](../09-replication/overview.en.md)
- [Contract tests](../../../testing/modules/07-contract-and-api-tests/overview.en.md)
- [Track glossary](../../glossary.en.md)
