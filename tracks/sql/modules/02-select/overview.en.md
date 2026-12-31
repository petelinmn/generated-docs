---
title: "SELECT"
lang: en
track: sql
kind: module
doc: overview
slug: 02-select
part: 1
levels: [1, 2, 3, 4]
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# SELECT

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`SELECT` is the core of SQL: pick columns and expressions, filter rows (`WHERE`), order (`ORDER BY`), limit (`LIMIT`). It is important to know the logical order of evaluation: `FROM` → `WHERE` → `SELECT` → `ORDER BY` → `LIMIT`; the rules about aliases, `NULL` and pagination follow from it.

## Key ideas

- Expressions in the select list are computed for each row; an alias is set with `AS`.
- `WHERE` filters rows before the select list is computed, so it does not see its aliases.
- `ORDER BY` runs after `SELECT` and sees aliases; order is not guaranteed without it.
- `LIMIT/OFFSET` are simple, but `OFFSET` reads and discards rows; for large pages use keyset.
- Operators: `BETWEEN`, `IN`, `LIKE`/`ILIKE`, `IS NULL`; with `NULL` — three-valued logic.
- `DISTINCT` removes duplicate result rows; `SELECT *` is undesirable in application code.
- Types matter: `7 / 2` is integer division.

## Minimal example

```sql
SELECT name, price FROM products WHERE price < 20 ORDER BY price;
```

```text
    name    | price
------------+-------
 Cable HDMI |  9.90
 Mouse      | 19.50
(2 rows)
```

## When to use and when not to

- ✅ Any data reading: reports, search, selections for an application.
- ✅ Simple on-the-fly transformations: expressions, `CASE`, type casts.
- ❌ `SELECT *` in production queries: breaks when the schema changes.
- ❌ `OFFSET` for deep pages on big tables.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the select list, `WHERE`, `ORDER BY`, `LIMIT` |
| [2. Advanced](advanced.en.md) | expressions, types, `CASE`, dates and strings, keyset pagination |
| [3. Expert](expert.en.md) | logical order, `WITH TIES`, gotchas |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: relational model](../01-relational-model/overview.en.md)
- [Next module: joins](../03-joins/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [04 · Selecting and filtering (pandas)](../../../pandas/modules/04-selecting-and-filtering/overview.en.md)
