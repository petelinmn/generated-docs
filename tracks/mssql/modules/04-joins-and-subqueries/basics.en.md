---
title: "Joins and subqueries: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Joins and subqueries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [T-SQL queries](../02-tsql-queries/basics.en.md), [data modeling](../03-data-modeling-ddl/basics.en.md) · **Time:** ~3 h

## Sample data

```sql
CREATE TABLE customers (id int PRIMARY KEY, name nvarchar(50));
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NULL, total decimal(10,2));
INSERT customers VALUES (1, N'Ada'), (2, N'Bob'), (3, N'Eve');
INSERT orders VALUES (10, 1, 50), (11, 1, 20), (12, 2, 70), (13, NULL, 5);
```

## Kinds of joins

| Join | Result | Rows here |
|---|---|---|
| `INNER JOIN` | only pairs satisfying the condition | 3 |
| `LEFT JOIN` | everything on the left, `NULL` on the right when there is no pair | 4 |
| `RIGHT JOIN` | the mirror image | |
| `FULL JOIN` | everything from both sides | 5 |
| `CROSS JOIN` | every combination | 12 |

```sql
SELECT c.name, o.id
FROM customers AS c
LEFT JOIN orders AS o ON o.customer_id = c.id
ORDER BY c.id, o.id;
-- Ada 10, Ada 11, Bob 12, Eve NULL
```

## ON versus WHERE in an outer join

A condition in `ON` decides what counts as a pair. A condition in `WHERE` filters the result and discards the `NULL` rows.

```sql
SELECT c.name, o.id FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id AND o.total > 30;   -- Ada 10, Bob 12, Eve NULL

SELECT c.name, o.id FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id WHERE o.total > 30; -- Ada 10, Bob 12
```

## Aggregates after a join

```sql
SELECT c.name, COUNT(*) AS rows_count, COUNT(o.id) AS orders_count, SUM(o.total) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name;
-- Ada 2 2 70.00
-- Bob 1 1 70.00
-- Eve 1 0 NULL
```

`COUNT(*)` counts the empty row of an outer join too; for "how many orders" use `COUNT(o.id)`.

## EXISTS: are there related rows

```sql
SELECT name FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);      -- Ada, Bob

SELECT name FROM customers c
WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);  -- Eve
```

`EXISTS` does not multiply rows, while joining the "many" side does.

## Beginner mistakes

- ❌ A forgotten join condition: a Cartesian product.
- ❌ Filtering the right table in `WHERE` after a `LEFT JOIN`.
- ❌ A column without a table alias when both have it: `Ambiguous column name`.
- ❌ `USING (...)` syntax: T-SQL has none, write `ON`.

## Related materials

- [T-SQL queries](../02-tsql-queries/overview.en.md)
- [PostgreSQL: joins](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)

## Sources

- [Joins](https://learn.microsoft.com/sql/relational-databases/performance/joins?view=sql-server-ver16)
- [EXISTS](https://learn.microsoft.com/sql/t-sql/language-elements/exists-transact-sql?view=sql-server-ver16)
