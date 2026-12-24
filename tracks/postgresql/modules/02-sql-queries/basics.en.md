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
status: draft
updated: 2026-11-30
---

# SQL queries: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PostgreSQL basics](../01-postgresql-basics/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-postgresql-basics/basics.en.md) a table of customers was created. The shop needs answers to questions: which orders cost more than 30, how many orders each customer has, who brought the most revenue. These questions are phrased as `SELECT` queries. By the end of the module the reader can:

- select columns and rows by a condition, sort the result and limit its size;
- count, sum and average by groups;
- tell the condition `WHERE` from `HAVING`;
- understand how the value `NULL` affects comparisons and aggregates.

## The model: a query is a pipeline of steps

A query is not executed in the order in which it is written. First the server picks a table (`FROM`), then drops rows by a condition (`WHERE`), then gathers the rest into groups (`GROUP BY`), computes aggregates for each group, drops unneeded groups (`HAVING`), evaluates the expressions of the `SELECT` list, sorts (`ORDER BY`) and finally limits the size (`LIMIT`). Hence the rule: `WHERE` does not see aggregates because there are no groups yet. **`NULL`** is not a value but a mark "unknown": any comparison with it gives neither "true" nor "false" but "unknown" and the row does not pass the condition. An **aggregate function** folds a set of rows into one value: `count`, `sum`, `avg`, `min`, `max`.

An analogy: a query is the work of an accountant with a folder of invoices: first take the folder, set aside unneeded invoices, lay out the rest in piles, count each pile, throw away small piles and only then write the totals into the report.

```mermaid
flowchart LR
  F[FROM: pick the table] --> W[WHERE: filter rows]
  W --> G[GROUP BY: make groups]
  G --> A[aggregates per group]
  A --> H[HAVING: filter groups]
  H --> S[SELECT: compute columns]
  S --> O[ORDER BY]
  O --> L[LIMIT / OFFSET]
```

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

## A scenario: a revenue report

The script uses the table `orders` from the section "Sample data" (a temporary one so as not to leave traces in the database). It shows the trap with `NULL`, the difference of `count(*)` and `count(amount)`, a revenue report by customers, the error of an aggregate in `WHERE` and the priority of `AND` over `OR`. The results were obtained on PostgreSQL 17.12:

`report.sql`:

```sql
CREATE TEMP TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');

-- the NULL trap: amount = NULL never matches
SELECT count(*) AS eq_null FROM orders WHERE amount = NULL;
SELECT count(*) AS is_null FROM orders WHERE amount IS NULL;

-- count(*) versus count(amount)
SELECT count(*) AS rows, count(amount) AS with_amount, sum(amount) AS total FROM orders;

-- the report: revenue per customer from paid orders, at least 50
SELECT customer, count(*) AS orders, sum(amount) AS revenue
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY revenue DESC;

-- an aggregate in WHERE is an error
SELECT customer FROM orders WHERE sum(amount) > 50 GROUP BY customer;

-- AND binds tighter than OR
SELECT id FROM orders WHERE status = 'new' OR status = 'paid' AND amount > 30 ORDER BY id;
SELECT id FROM orders WHERE (status = 'new' OR status = 'paid') AND amount > 30 ORDER BY id;
```

```text
CREATE TEMP TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
CREATE TABLE
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');
INSERT 0 6

-- the NULL trap: amount = NULL never matches
SELECT count(*) AS eq_null FROM orders WHERE amount = NULL;
 eq_null 
---------
       0
(1 row)

SELECT count(*) AS is_null FROM orders WHERE amount IS NULL;
 is_null 
---------
       1
(1 row)


-- count(*) versus count(amount)
SELECT count(*) AS rows, count(amount) AS with_amount, sum(amount) AS total FROM orders;
 rows | with_amount | total  
------+-------------+--------
    6 |           5 | 255.00
(1 row)


-- the report: revenue per customer from paid orders, at least 50
SELECT customer, count(*) AS orders, sum(amount) AS revenue
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY revenue DESC;
 customer | orders | revenue 
----------+--------+---------
 Grace    |      1 |   90.00
 Ada      |      2 |   65.00
(2 rows)


-- an aggregate in WHERE is an error
SELECT customer FROM orders WHERE sum(amount) > 50 GROUP BY customer;

-- AND binds tighter than OR
SELECT id FROM orders WHERE status = 'new' OR status = 'paid' AND amount > 30 ORDER BY id;
ERROR:  aggregate functions are not allowed in WHERE
LINE 1: SELECT customer FROM orders WHERE sum(amount) > 50 GROUP BY ...
                                          ^
 id 
----
  2
  3
  4
  5
(4 rows)

SELECT id FROM orders WHERE (status = 'new' OR status = 'paid') AND amount > 30 ORDER BY id;
 id 
----
  2
  5
(2 rows)
```

### Walkthrough

- `amount = NULL` found 0 rows and `amount IS NULL` found one: a comparison with `NULL` gives "unknown" and the row is dropped. To check for an absent value `IS NULL` is needed.
- `count(*)` counted 6 rows while `count(amount)` counted 5: `NULL` is not counted by column aggregates. The sum `255.00` is the sum of five known values.
- The report: from paid orders (`WHERE status = 'paid'`) groups by customers were built, groups with revenue of at least 50 were kept (`HAVING`) and the order is by descending revenue. Grace — 1 order for 90.00, Ada — 2 orders for 65.00; Linus was dropped at the `WHERE` step.
- `sum(amount)` in `WHERE` is the error `aggregate functions are not allowed in WHERE`: there are no groups yet at this step.
- Without parentheses `status = 'new' OR status = 'paid' AND amount > 30` reads as `new OR (paid AND amount > 30)` and returns orders 2, 3, 4, 5; with parentheses — only 2 and 5.

## When to filter in the database and not in code

| Task | Suits | Does not suit, better |
|---|---|---|
| sum, count, average by groups | `GROUP BY` and aggregates in the query | loading the table and counting in the application |
| selection by a condition | `WHERE` (with an index — [module 05](../05-indexes/basics.en.md)) | filtering in code after a full selection |
| paging | selection by key (`WHERE id > …`) | `OFFSET` for deep pages |
| conditions across several tables | joins ([module 04](../04-joins-and-subqueries/basics.en.md)) | several queries and gluing in code |
| complex business logic with external calls | application code | stored procedures for everything |

Comparison with analogues: the same steps work in other relational databases ([SQL track](../../../sql/overview.en.md)); in query languages over collections (LINQ, list comprehensions of [Python](../../../python/overview.en.md)) `where`, `group by` and aggregates also exist but `NULL` with three-valued logic is a feature of SQL.

## Try it yourself

1. Run `SELECT id, amount FROM orders ORDER BY amount DESC LIMIT 2`. Where will the order with `NULL` land?
2. Compare `customer LIKE 'a%'` and `customer ILIKE 'a%'`. How many rows does each condition find?
3. How does `avg(amount)` differ from `sum(amount) / count(*)`?

<details>
<summary>Answers</summary>

1. First: with descending sorting `NULL` is considered the biggest and comes first (the result: order 4 and order 5). To remove it `WHERE amount IS NOT NULL` or `NULLS LAST` is needed.
2. `LIKE` finds 0 rows (case matters) and `ILIKE` finds 2 (both rows of Ada) (checked by running).
3. `avg` divides by the number of known values (255 / 5 = 51.00) and `sum / count(*)` by the number of all rows (255 / 6 = 42.50).

</details>

## Common beginner mistakes

- ❌ `amount = NULL` → ✅ `amount IS NULL`.
- ❌ An aggregate in `WHERE` → ✅ put it in `HAVING`.
- ❌ `LIMIT` without `ORDER BY` → ✅ an unambiguous sort.
- ❌ `a OR b AND c` without parentheses → ✅ add parentheses.
- ❌ Double quotes around a string → ✅ strings use single quotes.
- ❌ Pulling a whole table to sum it in application code → ✅ filter and aggregate in the query.

## Summary

- The execution order: `FROM`, `WHERE`, `GROUP BY`, aggregates, `HAVING`, `SELECT`, `ORDER BY`, `LIMIT`.
- `WHERE` selects rows before grouping, `HAVING` selects groups after; aggregates in `WHERE` are not allowed.
- `NULL` means "unknown": the check is `IS NULL`; column aggregates skip it and `count(*)` counts all rows.
- Without `ORDER BY` the order is not guaranteed; `LIMIT` without sorting gives a random set; `AND` binds tighter than `OR`.
- It is better to filter and count in the query and not in application code.

**Next:** orders so far keep the customer name as text which produces duplicates and typos. How to lay data out in related tables with constraints — in [module 03](../03-data-modeling-ddl/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Joins and subqueries](../04-joins-and-subqueries/overview.en.md)

## Sources

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
