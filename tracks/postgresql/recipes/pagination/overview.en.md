---
title: "Pagination"
lang: en
track: postgresql
kind: recipe
doc: overview
slug: pagination
part: 2
levels: [1, 2, 3, 4]
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Pagination

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Keyset pagination continues a list after the last row shown and does not slow down on far pages, unlike `OFFSET`.

## Key ideas

- The order is total: add a unique key.
- The condition is a row comparison `(a, id) < (...)`, with an index on the same columns.
- `OFFSET` reads skipped rows and repeats rows when data is inserted.

## Minimal example

```sql
SELECT id, title FROM posts
WHERE (created_at, id) < ($1, $2)
ORDER BY created_at DESC, id DESC LIMIT 20;
```

## When to use and when not

- ✅ Feeds and APIs.
- ❌ You need to jump to an arbitrary page number.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | the cursor and total order |
| [2. Production](advanced.en.md) | comparison with `OFFSET`, the cursor in an API |
| [3. Scale](expert.en.md) | edge cases, alternatives, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql pagination level 5` |
| 6. Tests | not created yet — `/learn postgresql pagination level 6` |

## Related materials

- Prerequisites: [indexes](../../modules/05-indexes/overview.en.md)
- The same idea in other tracks: [API design](../../../system-design/modules/05-api-design/overview.en.md)
