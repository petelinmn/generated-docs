---
title: "Indexes"
lang: en
track: mongodb
kind: module
doc: overview
slug: 05-indexes
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Indexes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Without an index a query reads the whole collection. A compound index is built by the **ESR** guideline: first the equality fields, then sort, then range. There are multikey, partial, unique, TTL and other kinds.

## Key ideas

- An index for a query
- ESR
- The prefix matters
- Check explain
- Indexes are not free

## Minimal example

```javascript
const q = () => db.orders.find({ status: "new", total: { $gt: 500 } }).sort({ user: 1 });
db.orders.createIndex({ status: 1, total: 1, user: 1 }, { name: "ERS" });
plan(q().hint("ERS"));
db.orders.createIndex({ status: 1, user: 1, total: 1 }, { name: "ESR" });
plan(q().hint("ESR"))
```

```text
FETCH <- SORT <- IXSCAN(ERS) | returned 1240 keys 1240 docs 1240
FETCH <- IXSCAN(ESR) | returned 1240 keys 1265 docs 1240
```

## When you need this

- **Needed:** frequent queries and sorts.
- **Excessive:** rare queries on small collections.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a scan and an index |
| [2. Advanced](advanced.en.md) | ESR, covering, partial, unique, TTL |
| [3. Expert](expert.en.md) | B-tree and price |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Query plans](../07-query-plans/overview.en.md)
- [Next module: aggregation](../06-aggregation/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
