---
title: "The relational model: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# The relational model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** none · **Time:** ~1.5 h

## What this module is about

This is the first module of the track: data in a relational database lives in tables and before writing queries one must understand how they are built. By the end of the module the reader can:

- describe a table with primary and foreign keys and constraints;
- explain what `NULL` is and why comparing with it does not work;
- find customers without orders and compute aggregates without losing rows because of `NULL`.

Knowledge of other programming languages is not needed; running the examples needs a [PostgreSQL container](../../../docker/overview.en.md).

## The model: a card index with links

A **relational database** is a set of tables connected by keys. A table is like a card index: each card (a **row**) describes one object and each field (a **column**) one property. A **primary key** is the field by which a card is found unambiguously (the customer `id`). A **foreign key** is a field holding the key of a card from another index: `orders.customer_id` points to `customers.id`. So information is stored once: a customer's address lies in `customers` and an order only refers to it. **Constraints** are rules the database checks itself: a key is unique, a field is not empty, a reference exists. A special value is `NULL`: “unknown”. It is not zero and not an empty string and the logic with it is three-valued: true, false, unknown.

```mermaid
erDiagram
  customers ||--o{ orders : "customer_id references id"
  customers { int id PK  text name  text email  text city }
  orders { int id PK  int customer_id FK  numeric total  text status  text coupon }
```

## Preparation

The examples of the module work on three customers and three orders. The script creates the tables and the data (run it in `psql`, the PostgreSQL container is linked above). The following queries run in this database.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL, email text UNIQUE, city text);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NOT NULL REFERENCES customers(id),
                     total numeric(10,2) NOT NULL, status text NOT NULL, coupon text);
INSERT INTO customers VALUES (1,'Anna','a@example.com','Riga'), (2,'Boris',NULL,'Tallinn'), (3,'Clara','c@example.com',NULL);
INSERT INTO orders VALUES (10,1,120.00,'paid','SPRING'), (11,1,35.50,'new',NULL), (12,3,80.00,'paid',NULL);
```

## Tables, rows, keys

A table describes one kind of entity. A **primary key** is a column (or set) that unambiguously identifies a row. A **foreign key** (`REFERENCES`) points to another table's key. Joining tables by key:

```sql
SELECT c.name, o.id AS order_id, o.total FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | order_id | total
-------+----------+--------
 Anna  |       10 | 120.00
 Anna  |       11 |  35.50
 Clara |       12 |  80.00
(3 rows)
```

## Constraints protect data

The database itself rejects violations:

```sql
INSERT INTO customers VALUES (1,'Fake','f@example.com','Riga');
```

```text
ERROR:  duplicate key value violates unique constraint "customers_pkey"
DETAIL:  Key (id)=(1) already exists.
```

```sql
INSERT INTO customers (id, name) VALUES (6, NULL);
```

```text
ERROR:  null value in column "name" of relation "customers" violates not-null constraint
DETAIL:  Failing row contains (6, null, null, null).
```

```sql
INSERT INTO orders VALUES (13, 99, 10.00, 'new');
```

```text
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
```

A duplicate key, `NULL` in a `NOT NULL` column and an "orphan" reference are rejected. Deleting a customer that orders refer to is also forbidden by default:

```sql
DELETE FROM customers WHERE id = 1;
```

```text
ERROR:  update or delete on table "customers" violates foreign key constraint "orders_customer_id_fkey" on table "orders"
DETAIL:  Key (id)=(1) is still referenced from table "orders".
```

## NULL and three-valued logic

`NULL` means "unknown". Any comparison with it yields `NULL`, not true or false:

```sql
SELECT NULL = NULL AS eq, NULL IS NULL AS is_null, NULL AND false AS and_false, NULL OR true AS or_true, NOT NULL::boolean AS not_null;
```

```text
 eq | is_null | and_false | or_true | not_null
----+---------+-----------+---------+----------
    | t       | f         | t       |
(1 row)
```

The empty value in `eq` is `NULL`. You must test with `IS NULL`. `AND`/`OR` follow three-valued logic tables: `NULL AND false` is `false`, `NULL OR true` is `true`.

## WHERE and unknown

`WHERE` keeps rows where the condition is **true**; `NULL` is dropped. Clara lives in the city `NULL`, and here is the result:

```sql
SELECT name, city FROM customers WHERE city <> 'Riga';
```

```text
 name  |  city
-------+---------
 Boris | Tallinn
(1 row)
```

Clara vanished: `NULL <> 'Riga'` is unknown. To account for `NULL`, use `IS DISTINCT FROM`:

```sql
SELECT name, city FROM customers WHERE city IS DISTINCT FROM 'Riga';
```

```text
 name  |  city
-------+---------
 Boris | Tallinn
 Clara |
(2 rows)
```

## Uniqueness and NULL

`UNIQUE` allows several `NULL`s: two unknown values are not considered equal.

```sql
INSERT INTO customers VALUES (4,'Dmitri',NULL,'Riga'), (5,'Elena',NULL,'Riga');
SELECT id, name FROM customers WHERE email IS NULL ORDER BY id;
```

```text
 id |  name
----+--------
  2 | Boris
  4 | Dmitri
  5 | Elena
(3 rows)
```

## Normalization in brief

Store each fact once: do not repeat a customer's address in every order row, refer to `customers`. This removes contradictions on update (more in [schema design](../13-schema-design/overview.en.md)).

## A scenario: a shop and the `NULL` traps

The shop stores customers and orders. A customer may have no city or email and an order may have no coupon: the value is unknown and the table holds `NULL`. Three groups of queries show how `NULL` affects comparison, the search for customers without orders and aggregates.

```sql
-- 1. A comparison with NULL is never true
SELECT name FROM customers WHERE city = NULL;
SELECT name FROM customers WHERE city IS NULL;

-- 2. NOT IN and NULL: the trap
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders) ORDER BY name;
SELECT name FROM customers WHERE id NOT IN (SELECT 3 UNION ALL SELECT NULL) ORDER BY name;
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY name;

-- 3. Aggregates skip NULL
SELECT count(*) AS all_orders, count(coupon) AS with_coupon, round(avg(total), 2) AS avg_total FROM orders;
SELECT id, coalesce(coupon, 'none') AS coupon FROM orders ORDER BY id;
```

```text
-- 1. A comparison with NULL is never true
SELECT name FROM customers WHERE city = NULL;
 name 
------
(0 rows)

SELECT name FROM customers WHERE city IS NULL;
 name  
-------
 Clara
(1 row)

-- 2. NOT IN and NULL: the trap
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders) ORDER BY name;
  name  
--------
 Boris
 Dmitri
 Elena
(3 rows)

SELECT name FROM customers WHERE id NOT IN (SELECT 3 UNION ALL SELECT NULL) ORDER BY name;
 name 
------
(0 rows)

SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY name;
  name  
--------
 Boris
 Dmitri
 Elena
(3 rows)

-- 3. Aggregates skip NULL
SELECT count(*) AS all_orders, count(coupon) AS with_coupon, round(avg(total), 2) AS avg_total FROM orders;
 all_orders | with_coupon | avg_total 
------------+-------------+-----------
          3 |           1 |     78.50
(1 row)

SELECT id, coalesce(coupon, 'none') AS coupon FROM orders ORDER BY id;
 id | coupon 
----+--------
 10 | SPRING
 11 | none
 12 | none
(3 rows)
```

### Walkthrough

- `city = NULL` returned zero rows and `city IS NULL` found Clara: a comparison with `NULL` gives “unknown” and `WHERE` keeps only “true”.
- `NOT IN (SELECT customer_id FROM orders)` found the customers without orders (Boris, Dmitri and Elena; the last two were added in the section “Uniqueness and NULL”): there is no `NULL` in the list. If the subquery contains `NULL` (the second query) the result is empty: `id NOT IN (3, NULL)` becomes “unknown” for any `id` except 3. Such a query silently loses rows. `NOT EXISTS` does not depend on `NULL` and returned the same three.
- `count(*)` counts rows (3) and `count(coupon)` only non-empty values (1): aggregates skip `NULL`. The average `78.50` is computed on the `total` column that has no empty values.
- `coalesce(coupon, 'none')` substitutes a value for `NULL`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| data with links and strict rules (orders, payments, accounting) | a relational database | a file or a table without keys |
| queries like “find everything that…”, reports, joins | SQL | looping in application code |
| data of varying shape with a structure that often changes | a document database ([MongoDB](../../../mongodb/overview.en.md)) | a rigid schema |
| a cache, a queue, counters with low latency | [Redis](../../../redis/overview.en.md) | a relational table |
| an empty value is information too | `NULL` with a deliberate `IS NULL` | `0` or `''` instead of “unknown” |

Comparison with analogues: The relational model guarantees the integrity of links and constraints but needs a schema described in advance; document databases ([MongoDB](../../../mongodb/overview.en.md)) are more flexible but the application takes over link checking. In application code (`null` in [JavaScript](../../../javascript/overview.en.md), `None` in [Python](../../../python/overview.en.md)) `null == null` is true while in SQL `NULL = NULL` is unknown; this is a source of errors when moving between languages.

## Try it yourself

1. What does `SELECT name FROM customers WHERE city <> 'Riga'` return for the customers Anna (Riga), Boris (Tallinn), Clara (`NULL`)?
2. Why did `NOT IN` with a subquery containing `NULL` give an empty result in the scenario?
3. How does `count(coupon)` differ from `count(*)`?

<details>
<summary>Answers</summary>

1. One row, Boris: for Clara `NULL <> 'Riga'` is unknown and the row is dropped (section “WHERE and unknown”). It can be included with `city IS DISTINCT FROM 'Riga'`.
2. `id NOT IN (3, NULL)` expands into `id <> 3 AND id <> NULL`; the second condition is always unknown so the result is never true. `NOT EXISTS` is free of this trap.
3. `count(*)` counts rows and `count(coupon)` rows where `coupon` is not `NULL`. In the scenario 3 and 1.

</details>

## Summary

- A table describes one kind of object; a row is an object and a column a property.
- A primary key identifies a row and a foreign key refers to a row of another table.
- Constraints (`PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `REFERENCES`) are checked by the database itself.
- `NULL` means “unknown”: compare with `IS NULL` and `IS DISTINCT FROM` and not with `=`.
- `NOT IN` with `NULL` in the list loses rows; `NOT EXISTS` is safer. Aggregates skip `NULL`.

**Next:** tables and keys are described, what remains is to learn to select the needed data. How to write a query, filter and sort rows is in [module 02](../02-select/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
