---
title: "N+1 and DataLoader"
lang: en
track: graphql
kind: module
doc: overview
slug: 05-n-plus-one-and-dataloader
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# N+1 and DataLoader

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A resolver going to the database for every list item gives N+1 queries. A DataLoader gathers keys and makes one.

## Key ideas

- N+1 comes from resolver independence.
- A DataLoader groups calls of one tick.
- A batch function returns results in key order.
- A loader is created per request.

## Minimal example

```js
const authorLoader = new DataLoader(ids => db.authors(ids));
await authorLoader.load(1);
```

## When you need it

- ✅ Linked data in lists.
- ❌ A single object without lists: no gain.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the N+1 problem, batching, a per-request cache |
| [2. Advanced](advanced.en.md) | key order, one-to-many, alternatives |
| [3. Expert](expert.en.md) | batch scheduling, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 05-n-plus-one-and-dataloader level 5` |
| 6. Tests | not generated yet — `/learn graphql 05-n-plus-one-and-dataloader level 6` |

## Related materials

- Before: [04](../04-resolvers/overview.en.md)
- Next: [06 · Pagination](../06-pagination-and-schema-design/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md), [SQL](../../../sql/overview.en.md)
