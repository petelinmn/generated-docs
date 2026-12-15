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
updated: 2026-12-15
---

# Joins: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md) · **Time:** ~2 h

Queries were run on PostgreSQL 17.5, the output was copied from the run. The data: four customers (Boris and Dmitri without orders), four orders (order 13 has no customer), an employee hierarchy.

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
