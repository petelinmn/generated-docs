---
title: "Querying"
lang: en
track: mongodb
kind: module
doc: overview
slug: 03-querying
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Querying

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A filter is described by a document with operators. For arrays one must tell "any element satisfies each condition" from `$elemMatch` — "one element satisfies all". Sorting must be unambiguous, and deep pagination is done by key, not with `skip`.

## Key ideas

- A filter is a document
- `$elemMatch` for one element
- Unambiguous sorting
- Keyset instead of skip
- Check input types

## Minimal example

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

## When you need this

- **Needed:** any selections.
- **Unfit:** complex reports — the [aggregation pipeline](../06-aggregation/overview.en.md).

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | filters and sorting |
| [2. Advanced](advanced.en.md) | arrays, pagination, cursors |
| [3. Expert](expert.en.md) | cursor behaviour and indexes |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: data modeling](../04-data-modeling/overview.en.md)
- [Indexes](../05-indexes/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
