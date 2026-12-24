---
title: "SELECT: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# SELECT: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the relational model](../01-relational-model/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-relational-model/basics.en.md) tables and `NULL` were described, now data must be obtained from a table. `SELECT` is the main SQL statement. By the end of the module the reader can:

- select columns and compute expressions and name them;
- filter rows with `WHERE` using `BETWEEN`, `IN`, `LIKE`;
- sort with `NULL` in mind and print the result in pages.

## The model: a question to the card index

A `SELECT` query is a question to the card index: “from which table (`FROM`), which cards (`WHERE`), which fields (the list after `SELECT`), in what order (`ORDER BY`), how many (`LIMIT`)”. The result is a new temporary table. The order of writing is not the order of execution: first the database takes the table, then picks rows, then computes expressions and only then sorts and cuts. So in `WHERE` a name given by `AS` in the select list cannot be used while in `ORDER BY` it can.

```mermaid
flowchart LR
  F["FROM: take the table"] --> W["WHERE: keep matching rows"]
  W --> S["SELECT: compute columns"]
  S --> D["DISTINCT: drop duplicates"]
  D --> O["ORDER BY: sort"]
  O --> L["LIMIT / OFFSET: cut a page"]
```

## Preparation

The examples of the module use the `products` table: ten products of four categories. The stock (`stock`) is unknown for two products and holds `NULL`. The script creates the table and the data; a query from any section can be run in `psql` after it.

```sql
CREATE TABLE products (id int PRIMARY KEY, name text NOT NULL, category text NOT NULL, price numeric(8,2) NOT NULL, stock int, added date NOT NULL);
INSERT INTO products VALUES
  (1,  'Mouse',        'input',     19.50,  40, '2026-01-10'),
  (2,  'Keyboard',     'input',     49.90,  15, '2026-01-12'),
  (3,  'Monitor 27',   'display',  229.00,   8, '2026-02-01'),
  (4,  'Monitor 24',   'display',  159.00,   0, '2026-02-03'),
  (5,  'USB hub',      'accessory', 24.00,NULL, '2026-02-10'),
  (6,  'Webcam',       'input',     59.00,   5, '2026-03-01'),
  (7,  'Speaker',      'audio',     45.00,  20, '2026-03-05'),
  (8,  'Laptop stand', 'accessory', 34.00,NULL, '2026-03-12'),
  (9,  'Cable HDMI',   'accessory',  9.90, 100, '2026-04-01'),
  (10, 'Headphones',   'audio',     89.00,  12, '2026-04-15');
```

## Selecting, expressions, sorting

```sql
SELECT name, price, price * 1.2 AS price_with_vat FROM products WHERE category = 'input' ORDER BY price DESC;
```

```text
   name   | price | price_with_vat
----------+-------+----------------
 Webcam   | 59.00 |         70.800
 Keyboard | 49.90 |         59.880
 Mouse    | 19.50 |         23.400
(3 rows)
```

`price * 1.2` is computed for each row; `AS` names the column; `ORDER BY ... DESC` sorts descending.

## Filtering

```sql
SELECT name, price FROM products WHERE price BETWEEN 20 AND 50 AND category IN ('input','audio','accessory') ORDER BY price;
```

```text
     name     | price
--------------+-------
 USB hub      | 24.00
 Laptop stand | 34.00
 Speaker      | 45.00
 Keyboard     | 49.90
(4 rows)
```

```sql
SELECT name FROM products WHERE name LIKE 'Monitor%' OR name ILIKE '%hdmi%' ORDER BY name;
```

```text
    name
------------
 Cable HDMI
 Monitor 24
 Monitor 27
(3 rows)
```

`LIKE` is case-sensitive, `ILIKE` (a PostgreSQL extension) is not; `%` is any sequence of characters.

## Unique values

```sql
SELECT DISTINCT category FROM products ORDER BY category;
```

```text
 category
-----------
 accessory
 audio
 display
 input
(4 rows)
```

## NULL in sorting and conditions

```sql
SELECT name, stock FROM products ORDER BY stock DESC NULLS LAST, name LIMIT 4;
```

```text
    name    | stock
------------+-------
 Cable HDMI |   100
 Mouse      |    40
 Speaker    |    20
 Keyboard   |    15
(4 rows)
```

In PostgreSQL by default `NULL` is considered greater than any value: with `DESC` it comes first, so `NULLS LAST` puts it at the end.

```sql
SELECT name, stock, COALESCE(stock, 0) AS stock_or_zero, stock > 0 AS in_stock FROM products WHERE id IN (4,5) ORDER BY id;
```

```text
    name    | stock | stock_or_zero | in_stock
------------+-------+---------------+----------
 Monitor 24 |     0 |             0 | f
 USB hub    |       |             0 |
(2 rows)
```

`stock > 0` for `NULL` gives `NULL` — a product without data is neither "in stock" nor "out of stock".

## Pagination

```sql
SELECT id, name FROM products ORDER BY id LIMIT 3 OFFSET 3;
```

```text
 id |    name
----+------------
  4 | Monitor 24
  5 | USB hub
  6 | Webcam
(3 rows)
```

`LIMIT 3 OFFSET 3` — rows 4–6 with a fixed order. Without `ORDER BY` the pages would be random.

## Integer division

```sql
SELECT 7 / 2 AS int_div, 7 / 2.0 AS numeric_div, 7 % 2 AS modulo, round(2.5) AS r25, round(3.5) AS r35, round(2.5::float8) AS rf25;
```

```text
 int_div |    numeric_div     | modulo | r25 | r35 | rf25
---------+--------------------+--------+-----+-----+------
       3 | 3.5000000000000000 |      1 |   3 |   4 |    2
(1 row)
```

`7 / 2` with integers is `3`; `round(2.5)` for `numeric` gives 3 (away from zero), for `float8` — 2 (to even): be careful with types.

## A scenario: the catalog price list

The shop catalog is the `products` table: name, category, price, stock and the date added. Three queries build a price list with VAT, find products without stock data and print pages of three.

```sql
-- 1. A price list: VAT, a search by name, a stable order
SELECT name, price, round(price * 1.2, 2) AS price_with_vat
FROM products
WHERE category IN ('input', 'audio') AND name ILIKE '%o%'
ORDER BY price DESC, name;

-- 2. Stock: NULL is "no data", not "zero"
SELECT name, stock,
       stock > 0 AS in_stock,
       coalesce(stock, 0) > 0 AS in_stock_or_zero
FROM products
WHERE stock IS NULL OR stock = 0
ORDER BY id;

-- 3. Pages of 3 products with a stable order (ties broken by id)
SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 0;
SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 3;
```

```text
-- 1. A price list: VAT, a search by name, a stable order
SELECT name, price, round(price * 1.2, 2) AS price_with_vat
FROM products
WHERE category IN ('input', 'audio') AND name ILIKE '%o%'
ORDER BY price DESC, name;
    name    | price | price_with_vat 
------------+-------+----------------
 Headphones | 89.00 |         106.80
 Keyboard   | 49.90 |          59.88
 Mouse      | 19.50 |          23.40
(3 rows)

-- 2. Stock: NULL is "no data", not "zero"
SELECT name, stock,
       stock > 0 AS in_stock,
       coalesce(stock, 0) > 0 AS in_stock_or_zero
FROM products
WHERE stock IS NULL OR stock = 0
ORDER BY id;
     name     | stock | in_stock | in_stock_or_zero 
--------------+-------+----------+------------------
 Monitor 24   |     0 | f        | f
 USB hub      |       |          | f
 Laptop stand |       |          | f
(3 rows)

-- 3. Pages of 3 products with a stable order (ties broken by id)
SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 0;
 id |    name    | price 
----+------------+-------
  9 | Cable HDMI |  9.90
  1 | Mouse      | 19.50
  5 | USB hub    | 24.00
(3 rows)

SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 3;
 id |     name     | price 
----+--------------+-------
  8 | Laptop stand | 34.00
  7 | Speaker      | 45.00
  2 | Keyboard     | 49.90
(3 rows)
```

### Walkthrough

- Query 1: `WHERE` selects categories and a substring without regard to case (`ILIKE`), `price * 1.2` is computed for each row, `round(..., 2)` keeps two digits and `ORDER BY price DESC, name` gives a full order: for equal prices the name decides.
- Query 2: for `USB hub` and `Laptop stand` the stock is unknown (`NULL`) so `stock > 0` gives an empty value and not `f`; for `Monitor 24` the stock is 0 and `stock > 0` is `f`. `coalesce(stock, 0) > 0` reduces both cases to “not in stock” when there is no need to tell them apart.
- Query 3: sorting by `price, id` is unambiguous so `OFFSET 3` starts exactly where the first page ended; without `id` products with an equal price could end up on both pages or on neither.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| choose the needed columns and rows | `SELECT` with a column list and `WHERE` | `SELECT *` in application code: the set of columns changes |
| search by a part of a name | `LIKE` / `ILIKE` | full-text search ([PostgreSQL](../../../postgresql/overview.en.md)) for large texts |
| list pages with a small offset | `LIMIT` + `OFFSET` with a full order | `OFFSET` of thousands of rows: it reads and throws away the skipped ones |
| unique values | `DISTINCT` | `GROUP BY` without aggregates for the same goal |
| values with an unknown stock | `IS NULL`, `COALESCE` | the comparison `= NULL` |

Comparison with analogues: `SELECT` describes what to get and not how: the optimiser chooses the order of actions ([query plans](../11-query-plans/basics.en.md)). In [Python](../../../python/overview.en.md) a similar selection is written with a loop or a generator while in SQL it comes down to one expression that the database can run by an index ([indexes](../10-indexes/basics.en.md)). The sorting of `NULL` depends on the DBMS: PostgreSQL treats `NULL` as the largest and SQL Server as the smallest ([dialects](../15-dialects/basics.en.md)).

## Try it yourself

1. What does the scenario return if `, id` is removed from `ORDER BY` in query 3?
2. Why does `WHERE in_stock` not work if `in_stock` is declared in the `SELECT` list of the same query?
3. What does `SELECT 7 / 2, 7 / 2.0` show?

<details>
<summary>Answers</summary>

1. The result stays correct while prices differ but the order of rows with an equal price is not defined: pages may overlap or skip rows. A stable order is given by a unique column.
2. `WHERE` runs before `SELECT`: the alias does not exist yet. The condition is repeated (`WHERE stock > 0`) or a subquery is used.
3. `3` and `3.5000000000000000`: the division of two integers is integer division and with `numeric` it is fractional (section “Integer division”).

</details>

## Summary

- `SELECT` returns a table: `FROM`, `WHERE`, the column list, `ORDER BY`, `LIMIT`.
- The order of execution: `FROM`, `WHERE`, `SELECT`, `DISTINCT`, `ORDER BY`, `LIMIT`; aliases are available only at the end.
- `BETWEEN`, `IN`, `LIKE`/`ILIKE` set conditions; `NULL` is checked with `IS NULL`.
- The order of rows is guaranteed only by `ORDER BY`; pages need a full order.
- Integer division and rounding depend on the types.

**Next:** data often lies in several tables: orders and customers, products and categories. How to join them in a query is in [module 03](../03-joins/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL: Pattern Matching](https://www.postgresql.org/docs/17/functions-matching.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
