---
title: "Joins and subqueries: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Joins and subqueries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## NOT IN and NULL

If the subquery returns at least one `NULL`, `NOT IN` returns no rows: a comparison with `NULL` is "unknown".

```sql
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders);  -- no rows
```

Use `NOT EXISTS`.

## APPLY

`APPLY` evaluates the right side **for each left row** and may refer to it. `CROSS APPLY` drops rows with no result, `OUTER APPLY` keeps them. A typical task is "the largest order of each customer":

```sql
SELECT c.name, x.id, x.total
FROM customers c
CROSS APPLY (SELECT TOP (1) id, total FROM orders o
             WHERE o.customer_id = c.id ORDER BY total DESC) AS x;
-- Ada 10 50.00, Bob 12 70.00   (OUTER APPLY also returns Eve NULL NULL)
```

`CROSS APPLY (VALUES ...)` turns columns into rows:

```sql
SELECT o.id, v.k, v.val
FROM orders o
CROSS APPLY (VALUES ('total', o.total), ('double', o.total * 2)) AS v(k, val)
WHERE o.id = 10;
-- 10 total 50.00
-- 10 double 100.00
```

## CTE

A common table expression names a subquery within one statement. A CTE result is **not materialized**: each reference runs the query again. To reuse a large result use a temporary table.

```sql
WITH totals AS (SELECT customer_id, SUM(total) AS s FROM orders GROUP BY customer_id)
SELECT c.name, t.s FROM totals t JOIN customers c ON c.id = t.customer_id;
```

The statement before `WITH` must end with a semicolon.

## Recursive CTE

```sql
CREATE TABLE emp (id int PRIMARY KEY, boss int NULL, name nvarchar(20));
INSERT emp VALUES (1, NULL, N'Root'), (2, 1, N'Lead'), (3, 2, N'Dev');
GO
WITH tree AS (
    SELECT id, name, 0 AS lvl FROM emp WHERE boss IS NULL      -- anchor
    UNION ALL
    SELECT e.id, e.name, t.lvl + 1 FROM emp e JOIN tree t ON e.boss = t.id
)
SELECT name, lvl FROM tree ORDER BY lvl;                       -- Root 0, Lead 1, Dev 2
```

By default recursion is limited to 100 levels, otherwise error 530. The `OPTION (MAXRECURSION n)` hint accepts 0 to 32767; 0 removes the limit, and then a cycle in the data gives an endless query.

## Set operators

| Operator | Result | Duplicates |
|---|---|---|
| `UNION` | union | removed |
| `UNION ALL` | union | kept, cheaper |
| `INTERSECT` | common rows | removed |
| `EXCEPT` | in the first, not in the second | removed |

They treat two `NULL`s as the same, unlike `=`.

## Best practices

- Check cardinality: one row per customer or several.
- Index foreign key columns: SQL Server does not create such an [index](../05-indexes/overview.en.md) for you.

## Sources

- [FROM: APPLY](https://learn.microsoft.com/sql/t-sql/queries/from-transact-sql?view=sql-server-ver16)
- [WITH common_table_expression](https://learn.microsoft.com/sql/t-sql/queries/with-common-table-expression-transact-sql?view=sql-server-ver16)

## Related materials

- [Indexes](../05-indexes/overview.en.md)
