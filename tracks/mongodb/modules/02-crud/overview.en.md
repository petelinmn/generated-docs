---
title: "CRUD"
lang: en
track: mongodb
kind: module
doc: overview
slug: 02-crud
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# CRUD

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Four groups of operations: `insert…`, `find…`, `update…`/`replace…`, `delete…`. Updates use **operators** (`$set`, `$inc`, `$push`) rather than rewriting a document. A change of one document is atomic.

## Key ideas

- Update operators
- One document is atomic
- The condition in the filter
- Upsert with an index
- Check result counters

## Minimal example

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

## When you need this

- **Needed:** everyday data work.
- **Careful:** bulk changes without a filter.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | insert, read, change, delete |
| [2. Advanced](advanced.en.md) | upsert, replace, atomicity, ordered |
| [3. Expert](expert.en.md) | write guarantees |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: querying](../03-querying/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
