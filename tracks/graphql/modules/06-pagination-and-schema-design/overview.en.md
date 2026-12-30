---
title: "Pagination and schema design"
lang: en
track: graphql
kind: module
doc: overview
slug: 06-pagination-and-schema-design
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Pagination and schema design

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Lists are returned in pages. A cursor points at a place in the list and survives data changes, unlike a page number.

## Key ideas

- A connection: `edges`, `node`, `cursor`, `pageInfo`.
- A cursor is opaque to a client.
- The server limits the page size.
- The schema describes the domain, not tables.

## Minimal example

```graphql
products(first: 2, after: "cursor") {
  edges { node { name } }
  pageInfo { hasNextPage endCursor }
}
```

## When you need it

- ✅ Any list that can grow.
- ❌ A short list of a few values.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | cursors and connections, page stability |
| [2. Advanced](advanced.en.md) | names and mutations design, filters |
| [3. Expert](expert.en.md) | composite sort keys, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 06-pagination-and-schema-design level 5` |
| 6. Tests | not generated yet — `/learn graphql 06-pagination-and-schema-design level 6` |

## Related materials

- Before: [05](../05-n-plus-one-and-dataloader/overview.en.md)
- Next: [07 · Access and security](../07-auth-and-security/overview.en.md)
- [SQL](../../../sql/overview.en.md)
