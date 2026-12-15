---
title: "Subqueries and CTEs"
lang: en
track: sql
kind: module
doc: overview
slug: 07-subqueries-and-cte
part: 2
levels: [1, 2, 3, 4]
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Subqueries and CTEs

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A subquery is a `SELECT` inside a query; a CTE (`WITH`) names a subquery and lets you write a complex query in steps. `EXISTS` checks for rows, a correlated subquery depends on the outer row, a recursive CTE walks hierarchies and graphs, `LATERAL` lets a `FROM` subquery see tables to its left.

## Key ideas

- A scalar subquery returns one value; more rows is an error, zero is `NULL`.
- `EXISTS` / `NOT EXISTS` are safer than `IN` / `NOT IN` with `NULL`.
- A correlated subquery refers to the outer row.
- CTEs read top to bottom; PostgreSQL may inline them.
- A recursive CTE is an anchor plus a recursive part; a cycle in data breaks it without `CYCLE`.
- `LATERAL` is a subquery depending on the row to its left (top-N per group).
- `WITH ... DELETE ... RETURNING` moves rows in one statement.

## Minimal example

```sql
SELECT name, salary FROM emps WHERE salary > (SELECT avg(salary) FROM emps) ORDER BY salary DESC;
```

```text
 name | salary
------+--------
 Ann  |    300
 Bob  |    200
 Dee  |    180
(3 rows)
```

## When to use and when not to

- ✅ A query made of steps: a CTE makes it readable.
- ✅ Hierarchies (org charts, categories): a recursive CTE.
- ❌ `NOT IN` over a column that may contain `NULL`.
- ❌ Deep trees over millions of rows without indexes.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Scalar, list, correlated subqueries, `EXISTS`, `ANY`/`ALL` |
| [2. Advanced](advanced.en.md) | `WITH`, recursion, `CYCLE`, `MATERIALIZED` |
| [3. Expert](expert.en.md) | `LATERAL`, data-modifying CTEs, `generate_series` |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: DDL and constraints](../06-ddl-and-constraints/overview.en.md)
- [Next module: window functions](../08-window-functions/overview.en.md)
- [JOINs](../03-joins/overview.en.md)
- [Advanced queries](../14-advanced-queries/overview.en.md)
- [Algorithms: graphs](../../../algorithms/overview.en.md)
- [Track glossary](../../glossary.en.md)
