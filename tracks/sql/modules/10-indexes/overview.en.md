---
title: "Indexes"
lang: en
track: sql
kind: module
doc: overview
slug: 10-indexes
part: 2
levels: [1, 2, 3, 4]
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Indexes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An index is an auxiliary structure (most often a B-tree) that finds rows without reading the whole table. You pay with space and write speed. An index helps when the condition is selective and written so the planner can use it; composite indexes work by the leftmost prefix, partial and covering ones reduce reading.

## Key ideas

- Without an index — `Seq Scan` of the whole table; with one — `Index Scan` by the tree.
- An index slows writes and takes space: create for real queries.
- A composite index (a, b) is efficient for conditions on a and a+b, worse for b alone.
- A function or arithmetic over a column disables a plain index; an expression index is needed.
- If almost the whole table matches, an index is unneeded and unused.
- Partial and covering (`INCLUDE`) indexes reduce reading.
- GIN, GiST, BRIN, Hash are for special tasks; BRIN is tiny but needs ordering.

## Minimal example

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM users WHERE email = 'u50000@x.com';
```

```text
                            QUERY PLAN
-------------------------------------------------------------------
 Index Scan using users_email_idx on users (actual rows=1 loops=1)
   Index Cond: (email = 'u50000@x.com'::text)
(2 rows)
```

## When to use and when not to

- ✅ Columns in `WHERE`, `JOIN`, `ORDER BY` of selective queries; foreign keys.
- ✅ A partial index for a "rare" subset (inactive, unpaid).
- ❌ An index on a column with 2–3 evenly distributed values.
- ❌ Write-heavy tables with dozens of "just in case" indexes.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `Seq Scan`/`Index Scan`/`Bitmap`, index cost, composite indexes |
| [2. Advanced](advanced.en.md) | expression, partial, covering indexes, Index Only Scan |
| [3. Expert](expert.en.md) | GIN, BRIN, unique indexes, `CONCURRENTLY` |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: set operations and conditionals](../09-set-operations-and-conditionals/overview.en.md)
- [Next module: query plans](../11-query-plans/overview.en.md)
- [DDL and constraints](../06-ddl-and-constraints/overview.en.md)
- [Indexes in PostgreSQL (track)](../../../postgresql/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Track glossary](../../glossary.en.md)
