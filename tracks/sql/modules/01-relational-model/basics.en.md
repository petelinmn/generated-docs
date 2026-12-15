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
updated: 2026-12-15
---

# The relational model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** none · **Time:** ~1.5 h

All queries were run on PostgreSQL 17.5; the output was copied from the run. The teaching schema: customers and orders.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL, email text UNIQUE, city text);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NOT NULL REFERENCES customers(id),
                     total numeric(10,2) NOT NULL, status text NOT NULL);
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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
