---
title: "Joins: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Joins: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## ON versus WHERE in outer joins

A filter on the right table in `WHERE` discards rows with `NULL` and turns a `LEFT JOIN` into an inner join:

```sql
SELECT c.name, o.id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id WHERE o.total > 50 ORDER BY 1, 2;
```

```text
 name  | id
-------+----
 Anna  | 10
 Clara | 12
(2 rows)
```

Moving the condition to `ON` keeps all customers:

```sql
SELECT c.name, o.id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id AND o.total > 50 ORDER BY c.id, o.id;
```

```text
  name  | id
--------+----
 Anna   | 10
 Boris  |
 Clara  | 12
 Dmitri |
(4 rows)
```

## Semi-join: EXISTS

To merely check for related rows without multiplying the result, use `EXISTS`:

```sql
SELECT name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY 1;
```

```text
 name
-------
 Anna
 Clara
(2 rows)
```

```sql
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY 1;
```

```text
  name
--------
 Boris
 Dmitri
(2 rows)
```

`NOT EXISTS` is safer than `NOT IN` when `NULL` is possible ([relational model](../01-relational-model/advanced.en.md)).

## Row multiplication and aggregates

A "one to many" join duplicates the parent. Two joins with "many" multiply: Anna has two orders, and joining `orders` to itself by customer gives 2 × 2 = 4 rows:

```sql
SELECT c.name FROM customers c JOIN orders o ON o.customer_id = c.id JOIN orders o2 ON o2.customer_id = c.id ORDER BY 1;
```

```text
 name
-------
 Anna
 Anna
 Anna
 Anna
 Clara
(5 rows)
```

`count(*)` after a `LEFT JOIN` also counts customers without orders — `count(o.id)` is needed:

```sql
SELECT c.name, count(*) AS n, count(o.id) AS real_orders FROM customers c LEFT JOIN orders o ON o.customer_id = c.id GROUP BY c.name ORDER BY 1;
```

```text
  name  | n | real_orders
--------+---+-------------
 Anna   | 2 |           2
 Boris  | 1 |           0
 Clara  | 1 |           1
 Dmitri | 1 |           0
(4 rows)
```

## Self join for pairs

```sql
SELECT a.name, b.name FROM customers a JOIN customers b ON a.city = b.city AND a.id < b.id;
```

```text
 name | name
------+-------
 Anna | Clara
(1 row)
```

The condition `a.id < b.id` excludes the pair with itself and mirrored duplicates.

## How a join is executed

```sql
EXPLAIN (COSTS OFF) SELECT c.name, o.id FROM customers c JOIN orders o ON o.customer_id = c.id;
```

```text
             QUERY PLAN
-------------------------------------
 Hash Join
   Hash Cond: (o.customer_id = c.id)
   ->  Seq Scan on orders o
   ->  Hash
         ->  Seq Scan on customers c
(5 rows)
```

A Hash Join was chosen: a hash table is built on the smaller table, the larger one is scanned. There are also Nested Loop (good with an index and a small outer set) and Merge Join (over sorted inputs) — more in [query plans](../11-query-plans/overview.en.md).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
