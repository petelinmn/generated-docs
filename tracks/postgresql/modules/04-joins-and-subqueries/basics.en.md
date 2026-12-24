---
title: "Joins and subqueries: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 04-joins-and-subqueries
part: 1
tags: [join, subquery, cte, lateral, set-operations]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Joins and subqueries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** `SELECT` and `WHERE` · **Time:** ~2 h

## What this module is about

After [module 03](../03-data-modeling-ddl/basics.en.md) the shop data is laid out in related tables: customers separately and orders separately. An answer to the question "how many orders does each customer have, including those who have none" requires gathering rows of two tables into one result. By the end of the module the reader can:

- choose a join type (`JOIN`, `LEFT JOIN`, `FULL JOIN`, `CROSS JOIN`) by which rows must remain;
- tell the join condition `ON` from the filter `WHERE` and know when they give different results;
- check for a related row through `EXISTS` and `NOT EXISTS`;
- name an intermediate step of a query with `WITH`.

## The model: gluing rows by a condition

A **join** builds pairs of rows of two tables for which the condition `ON` holds. The join type decides the fate of rows without a pair: `INNER JOIN` drops them, `LEFT JOIN` keeps the rows of the left table and fills missing columns with `NULL`, `FULL JOIN` keeps both sides. A **subquery** is a query inside another query; `EXISTS (subquery)` answers "is there at least one row". **`WITH`** (a common table expression) names an intermediate result so that a query reads from top to bottom.

An analogy: a join is a check of two lists: guests and invitations. The inner one keeps only matches, the left one all guests (an empty cell where there is no invitation) and the full one both guests without an invitation and invitations without a guest.

```mermaid
flowchart LR
  subgraph L[customers]
    A1[Ann]
    B1[Bob]
    E1[Eve]
  end
  subgraph R[orders]
    O1[10, 11: Ann]
    O2[12: Bob]
    O3[13: nobody]
  end
  A1 --- O1
  B1 --- O2
  E1 -. LEFT JOIN: NULL .- X[no pair]
  O3 -. FULL JOIN: NULL .- Y[no pair]
```

## Data for the examples

All results in this module were produced on PostgreSQL 17.11 with this data. Order 13 deliberately has no customer, and Eve has no orders.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);
```

## Join types

| Join | What stays in the result |
|---|---|
| `JOIN` (`INNER JOIN`) | only pairs that satisfy the condition |
| `LEFT JOIN` | the pairs plus every left row without a pair, filled with `NULL` |
| `RIGHT JOIN` | the same from the right side |
| `FULL JOIN` | the pairs plus unmatched rows of both sides |
| `CROSS JOIN` | every left row with every right row, no condition |

```sql
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00

SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00 | Eve NULL
```

A `FULL JOIN` shows both kinds of loners at once:

```sql
SELECT c.name, o.id AS order_id
FROM customers c FULL JOIN orders o ON o.customer_id = c.id
ORDER BY c.id, o.id;
-- Ann 10 | Ann 11 | Bob 12 | Eve NULL | NULL 13
```

`CROSS JOIN` of 3 customers and 4 orders gives 12 rows.

## ON, USING and table aliases

`ON` takes any boolean condition. `USING (col)` is a shorthand for equality of same-named columns and outputs that column once. Short aliases (`customers c`) keep the condition readable and are required when a table is joined with itself:

```sql
CREATE TABLE employees (id int PRIMARY KEY, name text, manager_id int);
INSERT INTO employees VALUES (1,'Root',NULL),(2,'Mid',1),(3,'Leaf',2);

SELECT e.name, m.name AS manager
FROM employees e LEFT JOIN employees m ON m.id = e.manager_id
ORDER BY e.id;
-- Root NULL | Mid Root | Leaf Mid
```

## Does a related row exist

```sql
-- customers that have orders: Ann, Bob (each once)
SELECT name FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);

-- customers without orders: Eve
SELECT name FROM customers c
WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
```

A join would return Ann twice, once per order; `EXISTS` returns her once.

## WITH: naming a step

```sql
WITH totals AS (
    SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id
)
SELECT c.name, t.total
FROM customers c JOIN totals t ON t.customer_id = c.id
WHERE t.total > 30;
-- Ann 120.00
```

## A scenario: a report "all customers with orders"

The script uses the data from the section "Data for the examples" in temporary tables. It compares inner and left joins, builds a report over all customers, shows the difference between a filter in `WHERE` and in `ON`, a full join, `EXISTS` against a join and the trap of `NOT IN` with `NULL` (results on PostgreSQL 17.12):

`joins.sql`:

```sql
CREATE TEMP TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TEMP TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);

-- INNER JOIN loses Eve; LEFT JOIN keeps her
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;

-- the report: every customer with the number of orders and the total
SELECT c.name, count(o.id) AS orders, coalesce(sum(o.amount), 0) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name ORDER BY c.id;

-- a filter on the right table in WHERE turns LEFT JOIN into INNER JOIN
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.amount > 30 ORDER BY c.id, o.id;
-- the same filter in ON keeps all customers
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id AND o.amount > 30
ORDER BY c.id, o.id;

-- both kinds of loners: Eve without orders and order 13 without a customer
SELECT c.name, o.id AS order_id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;

-- a join repeats Ann, EXISTS does not
SELECT c.name FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY c.id;
SELECT name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY id;
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);

-- NOT IN and NULL
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders);

-- forgotten condition
SELECT count(*) AS cross_rows FROM customers CROSS JOIN orders;

-- WITH names a step
WITH totals AS (SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id)
SELECT c.name, t.total FROM customers c JOIN totals t ON t.customer_id = c.id WHERE t.total > 30;
```

```text
CREATE TEMP TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE
CREATE TEMP TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
CREATE TABLE
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT 0 3
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);
INSERT 0 4
-- INNER JOIN loses Eve; LEFT JOIN keeps her
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
(3 rows)

SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
 Eve  |       
(4 rows)

-- the report: every customer with the number of orders and the total
SELECT c.name, count(o.id) AS orders, coalesce(sum(o.amount), 0) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name ORDER BY c.id;
 name | orders | total  
------+--------+--------
 Ann  |      2 | 120.00
 Bob  |      1 |  20.00
 Eve  |      0 |      0
(3 rows)

-- a filter on the right table in WHERE turns LEFT JOIN into INNER JOIN
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.amount > 30 ORDER BY c.id, o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
(2 rows)

-- the same filter in ON keeps all customers
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id AND o.amount > 30
ORDER BY c.id, o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |       
 Eve  |       
(4 rows)

-- both kinds of loners: Eve without orders and order 13 without a customer
SELECT c.name, o.id AS order_id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
 name | order_id 
------+----------
 Ann  |       10
 Ann  |       11
 Bob  |       12
 Eve  |         
      |       13
(5 rows)

-- a join repeats Ann, EXISTS does not
SELECT c.name FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY c.id;
 name 
------
 Ann
 Ann
 Bob
(3 rows)

SELECT name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY id;
 name 
------
 Ann
 Bob
(2 rows)

SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
 name 
------
 Eve
(1 row)

-- NOT IN and NULL
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders);
 name 
------
(0 rows)

-- forgotten condition
SELECT count(*) AS cross_rows FROM customers CROSS JOIN orders;
 cross_rows 
------------
         12
(1 row)

-- WITH names a step
WITH totals AS (SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id)
SELECT c.name, t.total FROM customers c JOIN totals t ON t.customer_id = c.id WHERE t.total > 30;
 name | total  
------+--------
 Ann  | 120.00
(1 row)
```

### Walkthrough

- The inner join returned 3 rows without Eve and the left one 4 with `NULL` for Eve: the left join is needed for a report "all customers".
- In the report `count(o.id)` counts only existing orders (Eve has 0) and `coalesce(sum(...), 0)` replaces a `NULL` sum with zero. `count(*)` would give 1 for Eve: a row with `NULL` is also a row.
- The condition `o.amount > 30` in `WHERE` removed Bob and Eve: `NULL > 30` is not true and the left join degenerated into an inner one. The same condition in `ON` kept all customers and Bob and Eve have a `NULL` amount.
- The full join showed both loners: Eve without orders and order 13 without a customer.
- An ordinary join repeated Ann twice (per order) while `EXISTS` once; `NOT EXISTS` found Eve.
- `NOT IN` returned 0 rows: the subquery has a `NULL`, the comparison `id <> NULL` is unknown and no row passes. To find "without orders" `NOT EXISTS` is used.
- A join without a condition (`CROSS JOIN`) gave 3 × 4 = 12 rows: a forgotten `ON` multiplies the sizes of tables.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| only matching pairs | `JOIN` | `LEFT JOIN`: extra rows with `NULL` |
| all rows of the left table even without a pair | `LEFT JOIN` | `JOIN`: loses rows |
| a filter on the right table without losing the left | a condition in `ON` | a condition in `WHERE`: turns it into `JOIN` |
| is there a related row | `EXISTS` | `JOIN`: gives duplicates |
| no related rows | `NOT EXISTS` | `NOT IN`: breaks because of `NULL` |
| an intermediate result that reads separately | `WITH` | subqueries nested five levels deep |

Comparison with analogues: in document stores related data is often nested and there are no joins; in SQL data is not duplicated but assembled by a query. How joins are executed and what they cost — in [module 09](../09-performance-explain/basics.en.md) and in the [databases internals track](../../../databases-internals/overview.en.md).

## Try it yourself

1. Fix `NOT IN` by adding `WHERE customer_id IS NOT NULL` to the subquery. What is returned?
2. Replace `customers c LEFT JOIN orders o` with `orders o RIGHT JOIN customers c`. Does the result change?
3. How to get orders together with the customer name without losing order 13?

<details>
<summary>Answers</summary>

1. One row — Eve (checked by running): without `NULL` in the subquery the comparison works.
2. No: `RIGHT JOIN` is the same with swapped sides; the result matches the left join.
3. `FROM orders o LEFT JOIN customers c ON o.customer_id = c.id`: orders become the left side and the name for order 13 will be `NULL` (checked by running).

</details>

## Beginner mistakes

- ❌ Forgetting the join condition → ✅ write `ON`; an accidental cross join multiplies the sizes.
- ❌ `INNER JOIN` in a "all customers" report → ✅ `LEFT JOIN`, otherwise customers without orders vanish.
- ❌ `= NULL` to find unmatched rows → ✅ `IS NULL` or `NOT EXISTS`.
- ❌ Relying on the row order of a join → ✅ add `ORDER BY`.

## Summary

- `JOIN` keeps only pairs, `LEFT JOIN` all rows of the left table and `FULL JOIN` both sides; the missing is filled with `NULL`.
- A condition on the right table in `WHERE` turns `LEFT JOIN` into an inner join and in `ON` does not.
- `EXISTS` and `NOT EXISTS` check for related rows without duplicates; `NOT IN` with `NULL` in the subquery returns nothing.
- A forgotten condition gives a `CROSS JOIN`: the number of rows equals the product of sizes.
- `WITH` names a step of a query and makes it readable.

**Next:** joins over big tables work slowly unless the database is helped. How to speed up selection and joining — in [module 05 on indexes](../05-indexes/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: table expressions and joins](https://www.postgresql.org/docs/17/queries-table-expressions.html)
- [PostgreSQL 17: WITH queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL 17: subquery expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
