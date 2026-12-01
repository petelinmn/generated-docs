---
title: "T-SQL queries: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# T-SQL queries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `orders` table is from [basics](basics.en.md).

## Window functions

A window computes an aggregate without collapsing rows:

```sql
SELECT id, customer, total,
       SUM(total) OVER (PARTITION BY customer ORDER BY id) AS running,
       ROW_NUMBER() OVER (PARTITION BY customer ORDER BY total DESC) AS rn
FROM orders ORDER BY customer, id;
```

```text
id  customer  total  running  rn
1   ann       30.00  30.00    2
3   ann       50.00  80.00    1
2   bob       20.00  20.00    2
5   bob       70.00  90.00    1
4   cat       20.00  20.00    1
```

## CTE

A common table expression names an intermediate result:

```sql
WITH big AS (SELECT customer, SUM(total) AS t FROM orders GROUP BY customer)
SELECT * FROM big WHERE t >= 80 ORDER BY customer;
```

```text
customer  t
ann       80.00
bob       90.00
```

## String aggregation and set operations

```sql
SELECT STRING_AGG(customer, ',') WITHIN GROUP (ORDER BY id) AS names FROM orders;
SELECT customer FROM orders WHERE status = 'new' EXCEPT SELECT customer FROM orders WHERE status = 'paid';
```

```text
names
ann,bob,ann,cat,bob

customer
bob
cat
```

`UNION` removes duplicates, `UNION ALL` keeps them and is cheaper; `INTERSECT` returns common rows, `EXCEPT` the difference.

## NOT IN and NULL

```sql
SELECT id FROM orders WHERE id NOT IN (SELECT id FROM (VALUES (1), (NULL)) v(id));
```

The result is empty: comparison with `NULL` is unknown for every row. Use `NOT EXISTS`.

## Best practices

- List columns explicitly.
- Keep conditions on bare columns so an index can be used.
- For large offsets use keyset pagination.

## Common mistakes

- ❌ Using a `SELECT` alias in `WHERE` → error: `WHERE` runs first.
- ❌ `UNION` where `UNION ALL` is meant.

## Related materials

- [Pagination in PostgreSQL](../../../postgresql/recipes/pagination/overview.en.md)

## Sources

- [OVER clause](https://learn.microsoft.com/sql/t-sql/queries/select-over-clause-transact-sql?view=sql-server-ver16)
- [WITH common_table_expression](https://learn.microsoft.com/sql/t-sql/queries/with-common-table-expression-transact-sql?view=sql-server-ver16)
- [STRING_AGG](https://learn.microsoft.com/sql/t-sql/functions/string-agg-transact-sql?view=sql-server-ver16)
