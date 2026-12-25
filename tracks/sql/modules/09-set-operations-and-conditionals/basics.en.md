---
title: "Set operations and conditional expressions: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Set operations and conditional expressions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md), [NULL](../01-relational-model/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 08](../08-window-functions/basics.en.md) rows were matched inside one query. Now the results of several queries are combined and compared and values are chosen by a condition. By the end of the module the reader can:

- combine and subtract results with `UNION`, `INTERSECT`, `EXCEPT`;
- write conditional expressions with `CASE`;
- handle `NULL` with `COALESCE` and `NULLIF` and use `LATERAL`.

## The model: sets and forks

A query result is a set of rows and set operations work on it: **`UNION`** is a union, **`INTERSECT`** an intersection and **`EXCEPT`** a difference (the first without the second). Without the word `ALL` they remove duplicates (and treat two `NULL`s as equal) and with `ALL` they keep them. The columns of the queries must match in number and type compatibility. **`CASE`** is an expression and not a statement: it returns a value choosing a branch by a condition like a fork in the road. **`COALESCE(a, b, ...)`** takes the first non-empty one and **`NULLIF(a, b)`** returns `NULL` if the values are equal. **`LATERAL`** allows a subquery in `FROM` to look at the columns of the rows to its left like a correlated subquery.

```mermaid
flowchart LR
  Q1["query 1 rows"] --> U{"UNION / INTERSECT / EXCEPT"}
  Q2["query 2 rows"] --> U
  U --> R["one result set"]
  R --> C["CASE / COALESCE / NULLIF per row"]
```

## Preparation

The examples of the module use the tables `a(v)` = 1, 2, 2, 3, `NULL` and `b(v)` = 2, 3, 3, 4, `NULL` and also `orders(id, status, total, discount, note)`: five orders, some with `status`, `discount` and `note` equal to `NULL`. The script creates the tables and the data; the queries from the sections run in `psql` after it.

```sql
CREATE TABLE a (v int);
CREATE TABLE b (v int);
INSERT INTO a VALUES (1), (2), (2), (3), (NULL);
INSERT INTO b VALUES (2), (3), (3), (4), (NULL);
CREATE TABLE orders (id int PRIMARY KEY, status text, total numeric(8,2) NOT NULL, discount numeric(8,2), note text);
INSERT INTO orders VALUES (1, 'new', 100, NULL, ''), (2, 'paid', 250, 25, NULL), (3, 'paid', 40, 0, 'gift'),
                          (4, 'cancelled', 80, NULL, 'dup'), (5, NULL, 10, 5, '');
```

## UNION, UNION ALL

`UNION` combines results and removes duplicates, `UNION ALL` keeps everything:

```sql
SELECT v FROM a UNION SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 3
 4

(5 rows)
```

The `UNION` result is 5 rows: 1, 2, 3, 4 and one `NULL` (duplicate `2`s, `3`s and both `NULL`s collapsed).

```sql
SELECT v FROM a UNION ALL SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 2
 2
 3
 3
 3
 4

(10 rows)
```

`UNION ALL` returned all 10 rows and is faster because it does not look for duplicates. Use it when duplicates are impossible or wanted.

## INTERSECT and EXCEPT

```sql
SELECT v FROM a INTERSECT SELECT v FROM b ORDER BY v;
```

```text
 v
---
 2
 3

(3 rows)
```

`INTERSECT` — rows present in both; `NULL`s are treated as equal when comparing sets, so `NULL` is in the result (3 rows: 2, 3, `NULL`).

```sql
SELECT v FROM a EXCEPT SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
(1 row)
```

`EXCEPT` — rows of the first set absent from the second: only `1` remains. The operation is asymmetric:

```sql
SELECT v FROM b EXCEPT SELECT v FROM a ORDER BY v;
```

```text
 v
---
 4
(1 row)
```

## Rules

Sets must match in column count and type compatibility; column names come from the first query:

```sql
SELECT 1 AS x, 2 AS y UNION SELECT 3;
```

```text
ERROR:  each UNION query must have the same number of columns
LINE 1: SELECT 1 AS x, 2 AS y UNION SELECT 3;
                                           ^
```

```sql
SELECT 1 AS x UNION SELECT 'a';
```

```text
ERROR:  invalid input syntax for type integer: "a"
LINE 1: SELECT 1 AS x UNION SELECT 'a';
                                   ^
```

Types are coerced to a common one (`int` and `numeric` gave `numeric`):

```sql
SELECT 1 AS x UNION SELECT 2.5 ORDER BY x;
```

```text
  x
-----
   1
 2.5
(2 rows)
```

## CASE

`CASE WHEN ... THEN ... ELSE ... END` is a conditional expression (not a control-flow statement):

```sql
SELECT id, total, CASE WHEN total >= 200 THEN 'big' WHEN total >= 50 THEN 'mid' ELSE 'small' END AS size FROM orders ORDER BY id;
```

```text
 id | total  | size
----+--------+-------
  1 | 100.00 | mid
  2 | 250.00 | big
  3 |  40.00 | small
  4 |  80.00 | mid
  5 |  10.00 | small
(5 rows)
```

The simple form `CASE expression WHEN value ...`; without `ELSE` the result is `NULL`:

```sql
SELECT id, status, CASE status WHEN 'paid' THEN 1 WHEN 'new' THEN 0 END AS code FROM orders ORDER BY id;
```

```text
 id |  status   | code
----+-----------+------
  1 | new       |    0
  2 | paid      |    1
  3 | paid      |    1
  4 | cancelled |
  5 |           |
(5 rows)
```

Conditional aggregate: `CASE` inside `sum` or `FILTER`:

```sql
SELECT count(*) FILTER (WHERE status = 'paid') AS paid, sum(CASE WHEN status = 'paid' THEN total ELSE 0 END) AS paid_total, sum(CASE WHEN status = 'new' THEN total END) AS new_total FROM orders;
```

```text
 paid | paid_total | new_total
------+------------+-----------
    2 |     290.00 |    100.00
(1 row)
```

## COALESCE and NULLIF

`COALESCE(a, b, ...)` returns the first non-`NULL`:

```sql
SELECT id, discount, coalesce(discount, 0) AS d0, total - coalesce(discount, 0) AS net FROM orders ORDER BY id;
```

```text
 id | discount |  d0   |  net
----+----------+-------+--------
  1 |          |     0 | 100.00
  2 |    25.00 | 25.00 | 225.00
  3 |     0.00 |  0.00 |  40.00
  4 |          |     0 |  80.00
  5 |     5.00 |  5.00 |   5.00
(5 rows)
```

`NULLIF(a, b)` returns `NULL` if `a = b`: handy for turning "empty" values into `NULL` and guarding against division by zero:

```sql
SELECT id, coalesce(NULLIF(note, ''), '(none)') AS note FROM orders ORDER BY id;
```

```text
 id |  note
----+--------
  1 | (none)
  2 | (none)
  3 | gift
  4 | dup
  5 | (none)
(5 rows)
```

```sql
SELECT NULLIF(5, 5) AS same, NULLIF(5, 6) AS diff, 10 / NULLIF(0, 0) AS safe;
```

```text
 same | diff | safe
------+------+------
      |    5 |
(1 row)
```

Without protection division by zero is an error:

```sql
SELECT 10 / 0;
```

```text
ERROR:  division by zero
```

## A scenario: orders, refunds and a status report

Five tasks around the `orders` table: merge orders and refunds into one list, find paid orders without a refund, build a report with conditional logic, compute a share safely and choose the best order for each status with `LATERAL`.

```sql
-- 1. UNION ALL stacks result sets: orders and refunds in one list
CREATE TEMP TABLE refunds (order_id int, amount numeric(8,2));
INSERT INTO refunds VALUES (3, 40);
SELECT 'order' AS kind, id, total AS amount FROM orders WHERE status = 'paid'
UNION ALL
SELECT 'refund', order_id, -amount FROM refunds
ORDER BY id, kind;

-- 2. EXCEPT: paid orders that have no refund
SELECT id FROM orders WHERE status = 'paid'
EXCEPT
SELECT order_id FROM refunds;

-- 3. CASE and COALESCE: a status report where NULL means "unknown"
SELECT coalesce(status, 'unknown') AS status,
       count(*) AS n,
       sum(CASE WHEN total >= 50 THEN 1 ELSE 0 END) AS big_orders,
       round(avg(total - coalesce(discount, 0)), 2) AS avg_net
FROM orders GROUP BY coalesce(status, 'unknown') ORDER BY status;

-- 4. NULLIF protects a division: the share of the discount in the total
SELECT id, round(100 * discount / NULLIF(total, 0), 1) AS discount_pct FROM orders WHERE discount IS NOT NULL ORDER BY id;

-- 5. LATERAL: the biggest order of every status in the list
SELECT s.status, t.id, t.total
FROM (VALUES ('new'), ('paid')) AS s(status)
CROSS JOIN LATERAL (SELECT id, total FROM orders o WHERE o.status = s.status ORDER BY total DESC LIMIT 1) t
ORDER BY s.status;
```

```text
-- 1. UNION ALL stacks result sets: orders and refunds in one list
CREATE TEMP TABLE refunds (order_id int, amount numeric(8,2));
CREATE TABLE
INSERT INTO refunds VALUES (3, 40);
INSERT 0 1
SELECT 'order' AS kind, id, total AS amount FROM orders WHERE status = 'paid'
UNION ALL
SELECT 'refund', order_id, -amount FROM refunds
ORDER BY id, kind;
  kind  | id | amount 
--------+----+--------
 order  |  2 | 250.00
 order  |  3 |  40.00
 refund |  3 | -40.00
(3 rows)

-- 2. EXCEPT: paid orders that have no refund
SELECT id FROM orders WHERE status = 'paid'
EXCEPT
SELECT order_id FROM refunds;
 id 
----
  2
(1 row)

-- 3. CASE and COALESCE: a status report where NULL means "unknown"
SELECT coalesce(status, 'unknown') AS status,
       count(*) AS n,
       sum(CASE WHEN total >= 50 THEN 1 ELSE 0 END) AS big_orders,
       round(avg(total - coalesce(discount, 0)), 2) AS avg_net
FROM orders GROUP BY coalesce(status, 'unknown') ORDER BY status;
  status   | n | big_orders | avg_net 
-----------+---+------------+---------
 cancelled | 1 |          1 |   80.00
 new       | 1 |          1 |  100.00
 paid      | 2 |          1 |  132.50
 unknown   | 1 |          0 |    5.00
(4 rows)

-- 4. NULLIF protects a division: the share of the discount in the total
SELECT id, round(100 * discount / NULLIF(total, 0), 1) AS discount_pct FROM orders WHERE discount IS NOT NULL ORDER BY id;
 id | discount_pct 
----+--------------
  2 |         10.0
  3 |          0.0
  5 |         50.0
(3 rows)

-- 5. LATERAL: the biggest order of every status in the list
SELECT s.status, t.id, t.total
FROM (VALUES ('new'), ('paid')) AS s(status)
CROSS JOIN LATERAL (SELECT id, total FROM orders o WHERE o.status = s.status ORDER BY total DESC LIMIT 1) t
ORDER BY s.status;
 status | id | total  
--------+----+--------
 new    |  1 | 100.00
 paid   |  2 | 250.00
(2 rows)
```

### Walkthrough

- Query 1: `UNION ALL` stacks results one under another without looking for duplicates; the columns match in number and types and the names come from the first query. Refunds are printed with a minus sign.
- Query 2: `EXCEPT` subtracted from the paid orders those that have a refund (order 3) and left order 2. The operation is asymmetric: the order of the queries matters.
- Query 3: `coalesce(status, 'unknown')` replaces a missing status in the select list and in `GROUP BY`; `CASE` inside `sum` counts conditionally.
- Query 4: `NULLIF(total, 0)` turns a zero denominator into `NULL` and the division gives `NULL` instead of an error.
- Query 5: `LATERAL` lets a subquery refer to the columns of the previous source (`s.status`): the subquery runs for each status and returns the best order.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| glue the results of several queries with the same structure | `UNION ALL` | `UNION` if duplicates are impossible: it is more expensive |
| remove duplicates when combining | `UNION` | `UNION ALL` + `DISTINCT` |
| what is in one but not in the other | `EXCEPT` / `NOT EXISTS` | `NOT IN` with a possible `NULL` |
| a value by a condition | `CASE WHEN` | a chain of `OR` in the application |
| replace an empty value | `COALESCE` | `CASE WHEN x IS NULL` |
| protection from division by zero | `NULLIF(denominator, 0)` | a check in the application |
| for each row get top-1 of the related ones | `LATERAL` with `LIMIT` | a window function if all columns of the group are needed |

Comparison with analogues: `UNION` and `EXCEPT` resemble set operations in [Python](../../../python/overview.en.md) (`|`, `-`) but rows are compared by all columns and `NULL`s are treated as equal. `CASE` is an expression and not an `if`: it cannot call an action, only return a value. `EXCEPT` is called `MINUS` in Oracle ([dialects](../15-dialects/basics.en.md)). `LATERAL` is the standard way to do “for each X find the N best Y”; the other way is window functions ([module 08](../08-window-functions/basics.en.md)).

## Try it yourself

1. How many rows do `UNION` and `UNION ALL` give for `a` (1, 2, 2, 3, `NULL`) and `b` (2, 3, 3, 4, `NULL`)?
2. What does `CASE status WHEN 'paid' THEN 1 END` return for the status `cancelled`?
3. What does `10 / NULLIF(0, 0)` give?

<details>
<summary>Answers</summary>

1. `UNION` gives 5 rows (1, 2, 3, 4, `NULL`) and `UNION ALL` gives 10 (section “UNION, UNION ALL”).
2. `NULL`: without `ELSE` no branch matched (section “CASE”).
3. `NULL`: `NULLIF(0, 0)` returns `NULL` and division by `NULL` gives `NULL` instead of the error “division by zero”.

</details>

## Summary

- `UNION`, `INTERSECT`, `EXCEPT` combine, intersect and subtract sets of rows; `ALL` keeps duplicates.
- The columns of the queries match in number and type compatibility and names come from the first query.
- `CASE` is an expression with branches; without `ELSE` unmatched values give `NULL`.
- `COALESCE` takes the first non-empty one and `NULLIF` turns a value into `NULL`; together they clean data and protect division.
- `LATERAL` lets a subquery in `FROM` use the columns of previous sources.

**Next:** the queries are written and now it matters how fast they run. Indexes and their limits are in [module 10](../10-indexes/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
