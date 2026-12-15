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
updated: 2026-12-15
---

# SELECT: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the relational model](../01-relational-model/basics.en.md) · **Time:** ~2 h

Queries were run on PostgreSQL 17.5, the output was copied from the run. The `products` table: 10 products with a category, price, stock (`stock`, two `NULL`s) and an added date.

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL: Pattern Matching](https://www.postgresql.org/docs/17/functions-matching.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
