---
title: "SQL queries: fundamentals"
lang: en
track: postgresql
kind: module
doc: basics
slug: 02-sql-queries
part: 1
tags: [sql, select, where, group-by, having, order-by, limit]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# SQL queries: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PostgreSQL basics](../01-postgresql-basics/overview.en.md) · **Time:** ~2 h

## Sample data

All results in this module were produced on PostgreSQL 17.11 with this table. Order 4 has an unknown (`NULL`) amount.

```sql
CREATE TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');
```

## SELECT, WHERE, ORDER BY

```sql
SELECT id, customer, amount
FROM orders
WHERE amount >= 30
ORDER BY amount DESC, id;
```

```text
 id | customer | amount
----+----------+--------
  5 | Grace    |  90.00
  6 | Grace    |  90.00
  2 | Ada      |  40.00
```

`SELECT` lists columns and expressions, `FROM` names the source, `WHERE` keeps rows for which the condition is true, `ORDER BY` sets the order. Without `ORDER BY` the order is not guaranteed. The second key (`id`) makes the order unambiguous when amounts are equal.

| Condition | Example |
|---|---|
| comparison | `amount >= 30`, `status <> 'new'` |
| range (inclusive) | `created BETWEEN '2026-01-20' AND '2026-02-10'` |
| list | `customer IN ('Ada','Grace')` |
| pattern | `customer LIKE 'A%'`, case-insensitive `ILIKE 'a%'` |
| missing value | `amount IS NULL` |
| connectives | `AND`, `OR`, `NOT`; `AND` binds tighter than `OR` |

## Aggregates and groups

```sql
SELECT customer, count(*), count(amount), sum(amount), round(avg(amount),2) AS avg
FROM orders GROUP BY customer ORDER BY customer;
```

```text
 customer | count | count |  sum   |  avg
----------+-------+-------+--------+-------
 Ada      |     2 |     2 |  65.00 | 32.50
 Grace    |     2 |     2 | 180.00 | 90.00
 Linus    |     2 |     1 |  10.00 | 10.00
```

`count(*)` counts rows, `count(amount)` counts non-`NULL` values only; `sum` and `avg` skip `NULL` too.

`WHERE` filters rows before grouping, `HAVING` filters the resulting groups:

```sql
SELECT customer, sum(amount) AS total
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY total DESC;
-- Grace 90.00 | Ada 65.00
```

## Limiting output

```sql
SELECT id FROM orders ORDER BY id LIMIT 2 OFFSET 2;        -- 3, 4
SELECT id FROM orders WHERE id > 2 ORDER BY id LIMIT 2;    -- 3, 4
```

The first form computes and discards the skipped rows, so far pages get more expensive. The second (keyset pagination) resumes from the last key seen and can use an index.

## Common beginner mistakes

- ❌ `amount = NULL` → ✅ `amount IS NULL`.
- ❌ An aggregate in `WHERE` → ✅ put it in `HAVING`.
- ❌ `LIMIT` without `ORDER BY` → ✅ an unambiguous sort.
- ❌ `a OR b AND c` without parentheses → ✅ add parentheses.
- ❌ Double quotes around a string → ✅ strings use single quotes.
- ❌ Pulling a whole table to sum it in application code → ✅ filter and aggregate in the query.

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Joins and subqueries](../04-joins-and-subqueries/overview.en.md)

## Sources

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
