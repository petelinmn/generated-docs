---
title: "Joins and subqueries"
lang: en
track: mssql
kind: module
doc: overview
slug: 04-joins-and-subqueries
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Joins and subqueries

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Joins combine tables; subqueries, `APPLY` and CTEs build complex queries from simple parts.

## Key ideas

- The join type decides what happens to rows without a pair.
- `ON` and `WHERE` differ in an outer join.
- `NOT EXISTS` instead of `NOT IN`.
- `APPLY` evaluates the right side per row.
- A CTE is not materialized.

## Minimal example

```sql
SELECT c.name, o.total
FROM customers c
JOIN orders o ON o.customer_id = c.id;
```

## When to use and when not

- ✅ Any query over related tables.
- ❌ Do not join the "many" side merely to test existence.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | kinds of joins, `EXISTS` |
| [2. Advanced](advanced.en.md) | `APPLY`, CTE, recursion, set operators |
| [3. Expert](expert.en.md) | join algorithms, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 04 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [T-SQL queries](../02-tsql-queries/overview.en.md)
- Next: [indexes](../05-indexes/overview.en.md)
- Counterpart: [PostgreSQL: joins](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)
