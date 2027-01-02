---
title: "T-SQL queries"
lang: en
track: mssql
kind: module
doc: overview
slug: 02-tsql-queries
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# T-SQL queries

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

T-SQL queries select, filter, sort and aggregate rows; windows and CTEs handle harder tasks.

## Key ideas

- `TOP` and `OFFSET ... FETCH` with `ORDER BY`.
- `NULL` is unknown; first in ascending order.
- `WHERE` before grouping, `HAVING` after.
- Windows do not collapse rows.

## Minimal example

```sql
CREATE TABLE sales (customer nvarchar(20), amount int);
INSERT INTO sales VALUES (N'ann', 5), (N'ann', 7), (N'bob', 1);
SELECT customer, SUM(amount) AS total FROM sales GROUP BY customer ORDER BY total DESC;
```

## When to use and when not

- ✅ Any data reading.
- ❌ Row-by-row cursors where one query is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `SELECT`, `TOP`, `NULL`, grouping |
| [2. Advanced](advanced.en.md) | windows, CTEs, set operations |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn mssql 02-tsql-queries level 5` |
| 6. Tests | not created yet — `/learn mssql 02-tsql-queries level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [basics](../01-mssql-basics/overview.en.md)
- The same idea in other tracks: [PostgreSQL queries](../../../postgresql/modules/02-sql-queries/overview.en.md)
