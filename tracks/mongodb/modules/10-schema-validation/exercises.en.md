---
title: "Exercises: schema validation and evolution"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
status: draft
updated: 2026-12-16
---

# Exercises: schema validation and evolution

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Enum

Limit `status` to the values new, paid.

<details><summary>Hint</summary>

`enum`.

</details>

<details><summary>Solution</summary>

```javascript
properties: { status: { enum: ["new", "paid"] } }
```

</details>

## 2. A version

Read documents of both versions in the application.

<details><summary>Hint</summary>

The `version` field.

</details>

<details><summary>Solution</summary>

```javascript
const title = doc.version >= 2 ? doc.title : doc.name;
```

</details>

## 3. Batches

Migrate 1000 documents at a time.

<details><summary>Hint</summary>

A filter on the missing version and a limit.

</details>

<details><summary>Solution</summary>

```javascript
let ids;
do {
  ids = db.legacy.find({ version: { $exists: false } }, { _id: 1 }).limit(1000).toArray().map(d => d._id);
  db.legacy.updateMany({ _id: { $in: ids } }, { $set: { version: 2 } });
} while (ids.length);
```

</details>
