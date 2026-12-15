---
title: "Joins"
lang: en
track: sql
kind: module
doc: overview
slug: 03-joins
part: 1
levels: [1, 2, 3, 4]
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Joins

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A join combines rows of two tables by a condition. `INNER JOIN` keeps only matching pairs, `LEFT/RIGHT/FULL` keep unmatched rows of one or both sides (with `NULL` in place of the missing), `CROSS JOIN` builds all combinations. The main mistakes: a condition in `WHERE` instead of `ON` for outer joins, row multiplication and `NULL` confusion.

## Key ideas

- `INNER JOIN` — only matching rows.
- `LEFT JOIN` keeps all rows of the left table; for unmatched ones the right columns are `NULL`.
- `FULL JOIN` keeps unmatched rows from both sides.
- `CROSS JOIN` is the Cartesian product: n × m rows.
- A self join joins a table with itself (hierarchies, pairs).
- An anti-join ("no related rows") is `LEFT JOIN ... IS NULL` or `NOT EXISTS`.
- An outer join's condition lives in `ON`; a filter in `WHERE` turns it into an inner one.

## Minimal example

```sql
SELECT c.name, o.id FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | id
-------+----
 Anna  | 10
 Anna  | 11
 Clara | 12
(3 rows)
```

## When to use and when not to

- ✅ Data is normalized across tables and a combined report is needed.
- ✅ Find rows without relations (customers without orders).
- ❌ `CROSS JOIN` on big tables without a reason.
- ❌ Joining on non-indexed columns of big tables.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | INNER, LEFT, RIGHT, FULL, CROSS, self join |
| [2. Advanced](advanced.en.md) | `ON` versus `WHERE`, row multiplication, anti/semi join |
| [3. Expert](expert.en.md) | join algorithms, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: SELECT](../02-select/overview.en.md)
- [Next module: aggregation](../04-aggregation/overview.en.md)
- [Subqueries and CTEs](../07-subqueries-and-cte/overview.en.md)
- [Query plans](../11-query-plans/overview.en.md)
- [Track glossary](../../glossary.en.md)
