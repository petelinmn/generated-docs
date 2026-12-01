---
title: "T-SQL queries: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# T-SQL queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL Server basics](../01-mssql-basics/basics.en.md) · **Time:** ~3 h

## Sample data

```sql
CREATE TABLE orders (
    id int PRIMARY KEY, customer nvarchar(50) NOT NULL, status varchar(20) NOT NULL,
    total decimal(10,2) NOT NULL, discount decimal(10,2) NULL
);
INSERT INTO orders VALUES
    (1, N'ann', 'paid', 30, NULL), (2, N'bob', 'new', 20, 5), (3, N'ann', 'paid', 50, 0),
    (4, N'cat', 'new', 20, NULL), (5, N'bob', 'canceled', 70, NULL);
```

## SELECT, filter, order

`TOP` limits the number of rows. Without `ORDER BY` the order is not guaranteed.

```sql
SELECT TOP (3) id, total FROM orders ORDER BY total DESC;
```

```text
id  total
5   70.00
3   50.00
1   30.00
```

`WITH TIES` also returns rows equal to the last one:

```sql
SELECT TOP (1) WITH TIES id, total FROM orders ORDER BY total;
```

```text
id  total
2   20.00
4   20.00
```

## Paging

```sql
SELECT id, total FROM orders ORDER BY total DESC, id
OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
```

```text
id  total
1   30.00
2   20.00
```

`OFFSET` requires `ORDER BY`. Add a unique column (`id`) so the order is unambiguous.

## NULL

`NULL` is an unknown value: comparisons with it are not true.

```sql
SELECT id FROM orders WHERE discount <> 5;
SELECT id, discount FROM orders ORDER BY discount, id;
```

```text
id
3

id  discount
1   NULL
4   NULL
5   NULL
3   .00
2   5.00
```

Rows with `NULL` did not match `<> 5`; test with `IS NULL`. Ascending order puts `NULL` **first** (PostgreSQL puts it last). `sqlcmd` shows `0.00` as `.00`.

## Aggregates and grouping

```sql
SELECT COUNT(*) AS all_rows, COUNT(discount) AS non_null, SUM(discount) AS s, AVG(discount) AS a FROM orders;
SELECT customer, COUNT(*) AS n, SUM(total) AS total FROM orders
GROUP BY customer HAVING SUM(total) > 50 ORDER BY total DESC;
```

```text
all_rows  non_null  s     a
5         2         5.00  2.500000

customer  n  total
bob       2  90.00
ann       2  80.00
```

Aggregates other than `COUNT(*)` skip `NULL`: the average is over two values. `WHERE` filters rows before grouping, `HAVING` filters groups after.

## Beginner mistakes

- ❌ A column in `SELECT` that is in neither `GROUP BY` nor an aggregate → error 8120.
- ❌ `= NULL` → ✅ `IS NULL`.
- ❌ `TOP` without `ORDER BY` expecting the "first" rows.

## Related materials

- [Queries in PostgreSQL](../../../postgresql/modules/02-sql-queries/overview.en.md)

## Sources

- [SELECT](https://learn.microsoft.com/sql/t-sql/queries/select-transact-sql?view=sql-server-ver16)
- [TOP](https://learn.microsoft.com/sql/t-sql/queries/top-transact-sql?view=sql-server-ver16)
- [ORDER BY, OFFSET, FETCH](https://learn.microsoft.com/sql/t-sql/queries/select-order-by-clause-transact-sql?view=sql-server-ver16)
