---
title: "Joins: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Joins: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 02](../02-select/basics.en.md) a query read one table. But under the rules of the relational model ([module 01](../01-relational-model/basics.en.md)) data is spread out: a customer lies in one table and their orders in another. To get them together the tables are joined. By the end of the module the reader can:

- choose a join kind (`INNER`, `LEFT`, `RIGHT`, `FULL`, `CROSS`);
- find rows without a pair (customers without orders);
- avoid traps: a condition in an outer join and the multiplying of rows.

## The model: two card indexes and a thread between them

A **join** takes two tables and glues rows whose values match in linked fields (the condition after `ON`). Imagine two card indexes and a thread tying a customer's card to their orders. An **inner** join (`INNER`) keeps only pairs with a thread. A **left** join (`LEFT`) keeps all cards of the left index and for those whose order was not found puts `NULL` in the order fields. A **full** join (`FULL`) keeps everything from both sides; a **cross** join (`CROSS`) gives all combinations without a condition. If a customer has three orders the result has three rows with this customer: a join multiplies rows.

```mermaid
flowchart LR
  C["customers: 4 rows"] -->|"ON o.customer_id = c.id"| J{"join kind"}
  O["orders: 4 rows"] --> J
  J -->|INNER| I["3 rows: pairs only"]
  J -->|LEFT| L["5 rows: + Boris, Dmitri with NULL"]
  J -->|FULL| F["6 rows: + order 13 without customer"]
```

## Preparation

The examples of the module work on four customers, four orders (order 13 has no customer), order items, two small tables for enumerating combinations and an employee hierarchy. The script creates all of it; the queries from the sections run in `psql` after it.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int REFERENCES customers(id), total numeric(10,2) NOT NULL, status text NOT NULL);
CREATE TABLE order_items (order_id int REFERENCES orders(id), product text NOT NULL, qty int NOT NULL);
CREATE TABLE sizes (size text);
CREATE TABLE colors (color text);
CREATE TABLE employees (id int PRIMARY KEY, name text NOT NULL, manager_id int REFERENCES employees(id));
INSERT INTO customers VALUES (1,'Anna'), (2,'Boris'), (3,'Clara'), (4,'Dmitri');
INSERT INTO orders VALUES (10,1,120.00,'paid'), (11,1,35.50,'new'), (12,3,80.00,'paid'), (13,NULL,15.00,'paid');
INSERT INTO order_items VALUES (10,'Mouse',1), (10,'Keyboard',2), (11,'Cable',1), (12,'Webcam',1), (13,'Cable',1);
INSERT INTO sizes VALUES ('S'), ('M');
INSERT INTO colors VALUES ('red'), ('blue');
INSERT INTO employees VALUES (1,'Ivan',NULL), (2,'Olga',1), (3,'Petr',1), (4,'Rita',2);
```

## INNER JOIN

```sql
SELECT c.name, o.id, o.total FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | id | total
-------+----+--------
 Anna  | 10 | 120.00
 Anna  | 11 |  35.50
 Clara | 12 |  80.00
(3 rows)
```

Only matching pairs: Boris, Dmitri and order 13 did not get in.

## LEFT JOIN

```sql
SELECT c.name, o.id AS order_id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
```

```text
  name  | order_id
--------+----------
 Anna   |       10
 Anna   |       11
 Boris  |
 Clara  |       12
 Dmitri |
(5 rows)
```

All customers are kept; for Boris and Dmitri `order_id` is empty (`NULL`).

## RIGHT and FULL JOIN

```sql
SELECT c.name, o.id AS order_id FROM customers c RIGHT JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | order_id
-------+----------
 Anna  |       10
 Anna  |       11
 Clara |       12
       |       13
(4 rows)
```

```sql
SELECT c.name, o.id AS order_id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
```

```text
  name  | order_id
--------+----------
 Anna   |       10
 Anna   |       11
 Boris  |
 Clara  |       12
 Dmitri |
        |       13
(6 rows)
```

`RIGHT` keeps orders without a customer (order 13), `FULL` — unmatched rows on both sides. In practice `RIGHT` is usually rewritten as `LEFT` by swapping the tables.

## Customers without orders (anti-join)

```sql
SELECT c.name FROM customers c LEFT JOIN orders o ON o.customer_id = c.id WHERE o.id IS NULL;
```

```text
  name
--------
 Boris
 Dmitri
(2 rows)
```

## CROSS JOIN

```sql
SELECT s.size, c.color FROM sizes s CROSS JOIN colors c ORDER BY 1, 2;
```

```text
 size | color
------+-------
 M    | blue
 M    | red
 S    | blue
 S    | red
(4 rows)
```

2 sizes × 2 colors = 4 combinations.

## Self join

```sql
SELECT e.name AS employee, m.name AS manager FROM employees e LEFT JOIN employees m ON m.id = e.manager_id ORDER BY e.id;
```

```text
 employee | manager
----------+---------
 Ivan     |
 Olga     | Ivan
 Petr     | Ivan
 Rita     | Olga
(4 rows)
```

The table is joined with itself: `e` is the employee, `m` their manager; Ivan has no manager.

## A scenario: a report on customers and orders

A revenue report is built by joining customers, orders and order items. Two places are tricky: a condition in `ON` versus `WHERE` in an outer join and the multiplying of rows when a table is joined with its child table.

```sql
-- 1. Paid revenue per customer; customers without paid orders must stay in the report
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id AND o.status = 'paid'   -- the filter in ON
GROUP BY c.name ORDER BY c.name;

-- the same filter in WHERE turns the outer join into an inner one
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'paid'
GROUP BY c.name ORDER BY c.name;

-- 2. A join that multiplies rows: order 10 has two items
SELECT sum(o.total) AS wrong_total
FROM orders o JOIN order_items i ON i.order_id = o.id;

SELECT sum(o.total) AS right_total
FROM orders o
WHERE EXISTS (SELECT 1 FROM order_items i WHERE i.order_id = o.id);

-- 3. Orders and the number of items per order, orders without items kept
SELECT o.id, count(i.product) AS items
FROM orders o LEFT JOIN order_items i ON i.order_id = o.id
GROUP BY o.id ORDER BY o.id;
```

```text
-- 1. Paid revenue per customer; customers without paid orders must stay in the report
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id AND o.status = 'paid'   -- the filter in ON
GROUP BY c.name ORDER BY c.name;
  name  | paid_total 
--------+------------
 Anna   |     120.00
 Boris  |          0
 Clara  |      80.00
 Dmitri |          0
(4 rows)

-- the same filter in WHERE turns the outer join into an inner one
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'paid'
GROUP BY c.name ORDER BY c.name;
 name  | paid_total 
-------+------------
 Anna  |     120.00
 Clara |      80.00
(2 rows)

-- 2. A join that multiplies rows: order 10 has two items
SELECT sum(o.total) AS wrong_total
FROM orders o JOIN order_items i ON i.order_id = o.id;
 wrong_total 
-------------
      370.50
(1 row)

SELECT sum(o.total) AS right_total
FROM orders o
WHERE EXISTS (SELECT 1 FROM order_items i WHERE i.order_id = o.id);
 right_total 
-------------
      250.50
(1 row)

-- 3. Orders and the number of items per order, orders without items kept
SELECT o.id, count(i.product) AS items
FROM orders o LEFT JOIN order_items i ON i.order_id = o.id
GROUP BY o.id ORDER BY o.id;
 id | items 
----+-------
 10 |     2
 11 |     1
 12 |     1
 13 |     1
(4 rows)
```

### Walkthrough

- The first query kept all four customers: Boris and Dmitri got `0`. The condition `o.status = 'paid'` is in `ON` so it picks orders while joining and a customer without matching orders still remains with `NULL` in place of the order.
- The same filter in `WHERE` removed Boris and Dmitri: for them `o.status` is `NULL`, the condition is unknown and the row is dropped. The outer join turned into an inner one.
- `wrong_total` = 370.50: order 10 is joined with two items and counted twice (`120.00 × 2`); the sum is `120×2 + 35.50 + 80 + 15`. `right_total` through `EXISTS` = 250.50: each order is counted once.
- The third query shows the same cause: order 10 has two rows in `order_items` and `count(i.product)` equals 2. To compute sums by orders the child table is aggregated separately or existence is checked.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| data from related tables, pairs only | `INNER JOIN` | `LEFT JOIN` if empty pairs are not needed |
| all records of the main table even without related ones | `LEFT JOIN` | `INNER JOIN`: it loses records |
| rows without a pair (customers without orders) | `LEFT JOIN ... WHERE o.id IS NULL` or `NOT EXISTS` | `NOT IN` with a possible `NULL` ([module 01](../01-relational-model/basics.en.md)) |
| all combinations (sizes × colors) | `CROSS JOIN` | a join without a condition by mistake |
| a hierarchy in one table (employee — manager) | joining a table with itself | two separate queries in the application |
| only a check of existence is needed | `EXISTS` | `JOIN` with `DISTINCT`: it multiplies rows |

Comparison with analogues: A database join replaces nested loops in the application: in [Python](../../../python/overview.en.md) the same is done with two lists and a lookup by key while the database chooses the algorithm itself (nested loops, hash, merge: [query plans](../11-query-plans/basics.en.md)). In [document databases](../../../mongodb/overview.en.md) related data is nested in a document and joins are needed less often but data is duplicated. Questions of key choice and normalisation are in [schema design](../13-schema-design/basics.en.md).

## Try it yourself

1. How many rows does a `FULL JOIN` of customers and orders return in the prepared data and how many an `INNER JOIN`?
2. Why did the filter `o.status = 'paid'` in `WHERE` remove Boris and in `ON` did not?
3. What does a `CROSS JOIN` of two tables of 3 and 4 rows give?

<details>
<summary>Answers</summary>

1. `FULL`: 6 rows (3 pairs, Boris and Dmitri without orders, order 13 without a customer). `INNER`: 3 rows, only pairs (see the sections “INNER JOIN” and “RIGHT and FULL JOIN”).
2. `WHERE` is checked after the join: for Boris `o.status` is `NULL`, the condition is not true and the row is dropped. A condition in `ON` takes part in the search for a pair and does not remove rows of the left table.
3. 12 rows: each of the 3 rows with each of the 4.

</details>

## Summary

- `INNER JOIN` keeps pairs, `LEFT` all rows of the left table, `FULL` everything from both sides and `CROSS` all combinations.
- The join condition is written after `ON`; without it a cross join results.
- Customers without orders are found with `LEFT JOIN ... IS NULL` or `NOT EXISTS`.
- A filter on the right table in an outer join goes in `ON` or the join becomes inner.
- A join with a child table multiplies rows: sums are computed after aggregation or through `EXISTS`.

**Next:** after joining rows totals are still needed: sums, counts, averages. How to group and aggregate is in [module 04](../04-aggregation/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
