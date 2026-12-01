---
title: "Pagination"
lang: en
track: mssql
kind: recipe
doc: overview
slug: pagination
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Pagination

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`OFFSET/FETCH` is simple, keyset is fast at any depth.

## Key ideas

- An unambiguous `ORDER BY`.
- A large `OFFSET` is expensive.
- Keyset continues from a key.

## Minimal example

```sql
SELECT id FROM posts ORDER BY created DESC, id DESC OFFSET 0 ROWS FETCH NEXT 20 ROWS ONLY;
```

## When to use and when not

- ✅ `OFFSET` for small lists with page numbers.
- ❌ `OFFSET` for an endless feed over a large table.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | `OFFSET/FETCH` |
| [2. Production](advanced.en.md) | keyset |
| [3. Scale](expert.en.md) | comparison and gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql pagination level 6` |

## Related materials

- Prerequisites: [indexes](../../modules/05-indexes/overview.en.md)
- Alongside: [pagination in C#](../../../csharp/recipes/pagination-filtering/overview.en.md)
