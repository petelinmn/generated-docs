---
title: "Views and functions: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 07-views-functions
part: 2
tags: [view, materialized-view, plpgsql, stored-procedure, trigger]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Views and functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** `SELECT`, joins · **Time:** ~2 h

## What this module is about

After [module 04](../04-joins-and-subqueries/basics.en.md) the shop's queries became long and conditions like "only active products" or "price with tax" repeat in dozens of places. By the end of the module the reader can:

- give a query a name with a view and explain what it stores;
- write an SQL function with default parameters;
- return a set of rows from a function and use it in `FROM`;
- understand how a view differs from a copy of data and from a materialized result.

## The model: a named query and a named expression

A **view** is a saved query with a name: when it is addressed the server substitutes the query and works with current data. It does not speed up execution and keeps no copy. A view hides extra columns and rows and fixes one definition instead of a dozen copies. A **function** is a named expression or a set of commands with parameters. An SQL function has a **volatility category**: `IMMUTABLE` (the result depends only on arguments), `STABLE` (does not change data, stable inside a query), `VOLATILE` (the default, may change data and give different results). **Dollar quoting** `$$ … $$` lets one write the body of a function without escaping quotes.

An analogy: a view is a shortcut on the desktop that opens the current file and not a copy of it; a function is a formula in a spreadsheet cell that can be called with different arguments.

```mermaid
flowchart LR
  P[(products table)] --> V[view active_products: query with a name]
  V --> Q[your query]
  P --> F[function cheaper_than: parameters in, rows out]
  F --> Q
```

## Data for the examples

All results were produced on PostgreSQL 17.11.

```sql
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);
```

## Views

```sql
CREATE VIEW active_products AS
    SELECT id, name, price, active FROM products WHERE active;

SELECT id, name FROM active_products ORDER BY id;   -- 1 Pen | 2 Book
```

A view is not a copy: each query against it runs the underlying query on current data. It gives a name to a query and a place to restrict columns and rows.

## SQL functions

```sql
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);

SELECT price_with_tax(10), price_with_tax(10, rate => 0.1);   -- 12.00 | 11.00
```

Parameters may have defaults and can be passed by name with `=>`. `IMMUTABLE` says the result depends only on the arguments.

## Functions returning rows

```sql
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT id, price FROM products WHERE price < limit_price
$$;

SELECT * FROM cheaper_than(20) ORDER BY id;
```

A table function is used in `FROM` and joins like a table.

## Dollar quoting

The body is a string. `$$ ... $$` lets you write quotes inside it without escaping. The newer `RETURN expr` and `BEGIN ATOMIC ... END` forms are parsed when the function is created.

## A scenario: the shop catalog

The script creates the table `products` in the schema `m07`, a view and two functions and shows that a view reflects data changes and "freezes" the column list with `SELECT *`. The results were obtained on PostgreSQL 17.12:

`views.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m07 CASCADE;
CREATE SCHEMA m07;
SET search_path = m07;
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);

-- a view names a query; it is not a copy of the data
CREATE VIEW active_products AS
    SELECT id, name, price FROM products WHERE active;
SELECT id, name FROM active_products ORDER BY id;
UPDATE products SET active = true WHERE id = 3;
SELECT id, name FROM active_products ORDER BY id;

-- a view built with SELECT * keeps the columns of its creation time
CREATE VIEW all_products AS SELECT * FROM products;
ALTER TABLE products ADD COLUMN stock int NOT NULL DEFAULT 0;
SELECT * FROM all_products WHERE id = 1;
SELECT * FROM products WHERE id = 1;

-- a scalar function with a default parameter
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);
SELECT price_with_tax(10) AS default_rate, price_with_tax(10, rate => 0.1) AS rate_10;

-- a table function is used like a table
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT p.id, p.price FROM products p WHERE p.price < limit_price
$$;
SELECT * FROM cheaper_than(20) ORDER BY id;
SELECT p.name, c.price FROM cheaper_than(20) c JOIN products p ON p.id = c.id ORDER BY p.id;

-- the definition of a view is stored in the database
\sv active_products
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m07 CASCADE;
DROP SCHEMA
CREATE SCHEMA m07;
CREATE SCHEMA
SET search_path = m07;
SET
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
CREATE TABLE
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);
INSERT 0 3
-- a view names a query; it is not a copy of the data
CREATE VIEW active_products AS
    SELECT id, name, price FROM products WHERE active;
CREATE VIEW
SELECT id, name FROM active_products ORDER BY id;
 id | name 
----+------
  1 | Pen
  2 | Book
(2 rows)

UPDATE products SET active = true WHERE id = 3;
UPDATE 1
SELECT id, name FROM active_products ORDER BY id;
 id | name 
----+------
  1 | Pen
  2 | Book
  3 | Lamp
(3 rows)

-- a view built with SELECT * keeps the columns of its creation time
CREATE VIEW all_products AS SELECT * FROM products;
CREATE VIEW
ALTER TABLE products ADD COLUMN stock int NOT NULL DEFAULT 0;
ALTER TABLE
SELECT * FROM all_products WHERE id = 1;
 id | name | price | active 
----+------+-------+--------
  1 | Pen  |  2.00 | t
(1 row)

SELECT * FROM products WHERE id = 1;
 id | name | price | active | stock 
----+------+-------+--------+-------
  1 | Pen  |  2.00 | t      |     0
(1 row)

-- a scalar function with a default parameter
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);
CREATE FUNCTION
SELECT price_with_tax(10) AS default_rate, price_with_tax(10, rate => 0.1) AS rate_10;
 default_rate | rate_10 
--------------+---------
        12.00 |   11.00
(1 row)

-- a table function is used like a table
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT p.id, p.price FROM products p WHERE p.price < limit_price
$$;
CREATE FUNCTION
SELECT * FROM cheaper_than(20) ORDER BY id;
 id | price 
----+-------
  1 |  2.00
  2 | 15.00
(2 rows)

SELECT p.name, c.price FROM cheaper_than(20) c JOIN products p ON p.id = c.id ORDER BY p.id;
 name | price 
------+-------
 Pen  |  2.00
 Book | 15.00
(2 rows)

-- the definition of a view is stored in the database
\sv active_products
CREATE OR REPLACE VIEW m07.active_products AS
 SELECT id,
    name,
    price
   FROM products
  WHERE active
```

### Walkthrough

- The view `active_products` returned 2 products before the change and 3 after an `UPDATE` of the source table: it keeps no copy and the query runs on current data.
- `all_products` was created as `SELECT *`: after `ALTER TABLE … ADD COLUMN stock` it has no new column while the table has. The column list is fixed at creation so columns are listed explicitly in views.
- `price_with_tax(10)` used the default value (12.00) and `rate => 0.1` passed a parameter by name (11.00).
- `cheaper_than(20)` returned a table and was used in `FROM` and then in a join. Aliases (`p.id`) remove confusion between table columns and the columns of the function result.
- `\sv` prints the definition: the server stores the text of the query and not the result.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a repeating condition or join | a view | copy-pasting a query everywhere |
| restricting access to columns and rows | a view + privileges ([module 13](../13-security/basics.en.md)) | privileges on the whole table |
| speeding up a heavy report | a materialized view or an index ([module 05](../05-indexes/basics.en.md)) | an ordinary view: it does not speed up |
| a calculation with parameters | an SQL function | repeating the formula in queries |
| complex logic with branching and loops | PL/pgSQL or application code | a chain of nested SQL functions |

Comparison with analogues: in Oracle the similar feature of functions and procedures is extended by the language [PL/SQL](../../../plsql/overview.en.md); logic can also be kept in the application which is easier to test and version. The principles of choice are in the [software design track](../../../software-design/overview.en.md).

## Try it yourself

1. Run `UPDATE active_products SET price = 3 WHERE id = 1`. Does the table change?
2. Run `ALTER TABLE products DROP COLUMN price`. What does the server answer?
3. How does `IMMUTABLE` differ from `VOLATILE` for the function `price_with_tax`?

<details>
<summary>Answers</summary>

1. Yes: a simple view (one table without aggregates) allows changes and the price in the table becomes 3.00 (checked by running).
2. An error: the column is used by a view (`view all_products depends on column price of table products`); it can be dropped only together with dependent objects through `CASCADE` (checked by running).
3. `IMMUTABLE` promises that the result depends only on arguments; optimizations rest on it (for example use in an expression index). `VOLATILE` gives no such promise and for a pure calculation it should not be specified.

</details>

## Beginner mistakes

- ❌ Expecting a view to make a query faster → ✅ it runs the same query.
- ❌ `SELECT *` in a view → ✅ list the columns.
- ❌ Naming a parameter like a column → ✅ use a prefix such as `p_`.
- ❌ Logic in functions that nobody keeps in version control → ✅ treat them as code, with migrations.

## Summary

- A view is a named query: it stores a definition and not data and does not speed up execution.
- `SELECT *` in a view fixes the columns at the moment of creation: columns are listed explicitly.
- An SQL function takes parameters including ones with defaults and by name (`=>`).
- A function with `RETURNS TABLE` is used in `FROM` like a table.
- The volatility category (`IMMUTABLE`, `STABLE`, `VOLATILE`) describes the behavior of a function for the planner.

**Next:** JSON and arrays allow keeping a structured document in one column, for example order parameters. How to work with them — in [module 08](../08-json-and-operators/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: CREATE VIEW](https://www.postgresql.org/docs/17/sql-createview.html)
- [PostgreSQL 17: CREATE FUNCTION](https://www.postgresql.org/docs/17/sql-createfunction.html)
- [PostgreSQL 17: trigger behavior](https://www.postgresql.org/docs/17/trigger-definition.html)
