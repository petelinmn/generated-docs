---
title: "07 · Collections"
lang: en
track: rest
kind: module
doc: overview
slug: 07-collections
part: 2
levels: [1, 2, 3, 4]
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 07 · Collections

🌐 [Русский](overview.ru.md) · **English**

## In short

A collection grows, and returning all of it is not an option. The API returns a **page** and a link to the next one, and takes filters, sorting and field selection from the query string. **Offset pagination** is simple but repeats and skips items when data changes. A **cursor** remembers the place by the value of the last item.

## Key ideas

- The server limits the page size even when the client did not ask.
- The order must be unambiguous: `id` is added to the sort field.
- A cursor is an opaque string; the client passes it back and does not parse it.
- The server provides the address of the next page.
- The set of allowed parameters and sort fields is closed.

## Minimal example

```text
GET /products?sort=price&limit=2

{"items": [...], "next": "/products?sort=price&cursor=WzcwMCwgMV0%3D"}
```

## When to use it and when not

- ✅ Offset — small, rarely changing lists with page numbers.
- ✅ Cursor — feeds, logs, large and changing collections.
- ❌ A dictionary of a dozen values needs no pages.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | offset and cursor, filters, sorting, fields |
| [2. Advanced](advanced.en.md) | the database query, total count, complex search |
| [3. Expert](expert.en.md) | cursor pitfalls, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [03 · Resources and URIs](../03-resource-modeling/overview.en.md), [06 · Errors](../06-errors/overview.en.md)
- Inside the database: [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md)
