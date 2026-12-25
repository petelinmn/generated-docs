---
title: "Data modification: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Data modification: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 04](../04-aggregation/basics.en.md) data was read and now it changes: it is added, corrected and deleted. By the end of the module the reader can:

- add rows with `INSERT`, including in a batch and from a query;
- change and delete rows with `UPDATE` and `DELETE` with a condition;
- get the result with `RETURNING`, do an upsert and undo changes with a transaction.

## The model: editing the card index

`INSERT` puts in new cards, `UPDATE` corrects fields of chosen cards and `DELETE` throws cards out. Cards are chosen by `WHERE` as in `SELECT`: **without `WHERE` all rows change**. The database checks constraints ([module 01](../01-relational-model/basics.en.md)) on every change and a command that breaks them is rejected as a whole. A **transaction** is a group of commands executed as one: `BEGIN` opens it, `COMMIT` saves and `ROLLBACK` cancels everything done inside. `RETURNING` returns the affected rows without a separate `SELECT`.

```mermaid
flowchart LR
  B["BEGIN"] --> C1["INSERT / UPDATE / DELETE"]
  C1 --> CH{"constraints OK?"}
  CH -->|yes| K["COMMIT: saved"]
  CH -->|no| E["error: statement rejected"]
  C1 -.-> R["ROLLBACK: all undone"]
```

## Preparation

The examples of the module use the `items` table with an automatic `id` (`GENERATED ALWAYS AS IDENTITY`), a unique `sku` and mandatory fields; it is empty. The sections below add rows to it. The scenario at the end of the module uses a separate `stock` table.

```sql
CREATE TABLE items (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, sku text NOT NULL UNIQUE, title text NOT NULL,
                    qty int NOT NULL DEFAULT 0, price numeric(8,2) NOT NULL, updated_at timestamptz);
```

## INSERT

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen',10,1.50), ('B2','Book',5,12.00), ('C3','Lamp',2,30.00) RETURNING id, sku;
```

```text
 id | sku
----+-----
  1 | A1
  2 | B2
  3 | C3
(3 rows)
```

One statement added three rows, `RETURNING` returned the generated `id`s. Omitted columns get `DEFAULT`:

```sql
INSERT INTO items (sku, title, price) VALUES ('D4','Cable',3.00) RETURNING *;
```

```text
 id | sku | title | qty | price | updated_at
----+-----+-------+-----+-------+------------
  4 | D4  | Cable |   0 |  3.00 |
(1 row)
```

`qty` became 0, `updated_at` is `NULL`. A `GENERATED ALWAYS AS IDENTITY` column cannot be set by hand without `OVERRIDING SYSTEM VALUE`:

```sql
INSERT INTO items (id, sku, title, price) VALUES (100,'X','x',1);
```

```text
ERROR:  cannot insert a non-DEFAULT value into column "id"
DETAIL:  Column "id" is an identity column defined as GENERATED ALWAYS.
HINT:  Use OVERRIDING SYSTEM VALUE to override.
```

A uniqueness violation is rejected:

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen again',1,1.50);
```

```text
ERROR:  duplicate key value violates unique constraint "items_sku_key"
DETAIL:  Key (sku)=(A1) already exists.
```

## UPDATE

```sql
UPDATE items SET qty = qty - 1 WHERE sku = 'B2' RETURNING sku, qty;
```

```text
 sku | qty
-----+-----
 B2  |   4
(1 row)
```

Without `WHERE` all rows change:

```sql
UPDATE items SET price = price * 1.1 RETURNING sku, price;
```

```text
 sku | price
-----+-------
 C3  | 33.00
 D4  |  3.30
 A1  |  1.76
 B2  | 13.20
(4 rows)
```

## DELETE

```sql
DELETE FROM items WHERE qty = 0 RETURNING sku;
```

```text
 sku
-----
 D4
(1 row)
```

## A transaction and rollback

```sql
BEGIN;
DELETE FROM items;
SELECT count(*) FROM items;
ROLLBACK;
SELECT count(*) FROM items;
```

```text
 count
-------
     0
(1 row)

 count
-------
     4
(1 row)
```

Inside the transaction `DELETE` emptied the table (0 rows), `ROLLBACK` restored the data (4 rows).

## A scenario: a delivery to the warehouse

The warehouse keeps stock in the `stock` table. A delivery arrives in the temporary table `delivery`: some goods are already in stock and some are new. The script accepts the delivery with one statement (upsert), writes off what was sold with `UPDATE ... FROM` and shows how a constraint and a transaction protect the data.

```sql
-- A separate table for the scenario: warehouse stock
CREATE TABLE stock (sku text PRIMARY KEY, qty int NOT NULL CHECK (qty >= 0), price numeric(8,2) NOT NULL);
INSERT INTO stock VALUES ('A1', 10, 1.50), ('B2', 5, 12.00), ('C3', 2, 30.00);

-- A delivery arrives in a staging table
CREATE TEMP TABLE delivery (sku text, qty int, price numeric(8,2));
INSERT INTO delivery VALUES ('A1', 20, 1.60), ('D4', 7, 3.00);

-- 1. Upsert: insert a new row or update the existing one
INSERT INTO stock SELECT * FROM delivery
ON CONFLICT (sku) DO UPDATE SET qty = stock.qty + EXCLUDED.qty, price = EXCLUDED.price
RETURNING sku, qty, price;

-- 2. UPDATE ... FROM: a bulk change by data from another table
CREATE TEMP TABLE sold (sku text, n int);
INSERT INTO sold VALUES ('B2', 2), ('C3', 2);
UPDATE stock s SET qty = s.qty - sold.n FROM sold WHERE sold.sku = s.sku RETURNING s.sku, s.qty;

-- 3. A constraint protects the data: selling more than is in stock is rejected
UPDATE stock SET qty = qty - 5 WHERE sku = 'C3';

-- 4. DELETE with RETURNING in a transaction that can be undone
BEGIN;
DELETE FROM stock WHERE qty = 0 RETURNING sku;
ROLLBACK;
SELECT sku, qty FROM stock ORDER BY sku;
```

```text
-- A separate table for the scenario: warehouse stock
CREATE TABLE stock (sku text PRIMARY KEY, qty int NOT NULL CHECK (qty >= 0), price numeric(8,2) NOT NULL);
CREATE TABLE
INSERT INTO stock VALUES ('A1', 10, 1.50), ('B2', 5, 12.00), ('C3', 2, 30.00);
INSERT 0 3
-- A delivery arrives in a staging table
CREATE TEMP TABLE delivery (sku text, qty int, price numeric(8,2));
CREATE TABLE
INSERT INTO delivery VALUES ('A1', 20, 1.60), ('D4', 7, 3.00);
INSERT 0 2
-- 1. Upsert: insert a new row or update the existing one
INSERT INTO stock SELECT * FROM delivery
ON CONFLICT (sku) DO UPDATE SET qty = stock.qty + EXCLUDED.qty, price = EXCLUDED.price
RETURNING sku, qty, price;
 sku | qty | price 
-----+-----+-------
 A1  |  30 |  1.60
 D4  |   7 |  3.00
(2 rows)

INSERT 0 2
-- 2. UPDATE ... FROM: a bulk change by data from another table
CREATE TEMP TABLE sold (sku text, n int);
CREATE TABLE
INSERT INTO sold VALUES ('B2', 2), ('C3', 2);
INSERT 0 2
UPDATE stock s SET qty = s.qty - sold.n FROM sold WHERE sold.sku = s.sku RETURNING s.sku, s.qty;
 sku | qty 
-----+-----
 B2  |   3
 C3  |   0
(2 rows)

UPDATE 2
-- 3. A constraint protects the data: selling more than is in stock is rejected
UPDATE stock SET qty = qty - 5 WHERE sku = 'C3';
ERROR:  new row for relation "stock" violates check constraint "stock_qty_check"
DETAIL:  Failing row contains (C3, -5, 30.00).
-- 4. DELETE with RETURNING in a transaction that can be undone
BEGIN;
BEGIN
DELETE FROM stock WHERE qty = 0 RETURNING sku;
 sku 
-----
 C3
(1 row)

DELETE 1
ROLLBACK;
ROLLBACK
SELECT sku, qty FROM stock ORDER BY sku;
 sku | qty 
-----+-----
 A1  |  30
 B2  |   3
 C3  |   0
 D4  |   7
(4 rows)
```

### Walkthrough

- Query 1: `ON CONFLICT (sku) DO UPDATE` for `A1` added the delivery to the stock (10 + 20 = 30) and wrote the new price; `D4` was inserted as a new row. `EXCLUDED` is the row that was attempted to insert and `RETURNING` shows the result at once.
- Query 2: `UPDATE ... FROM sold` changed two rows with one statement: `B2` became 3 and `C3` became 0.
- Query 3: `C3` has stock 0 and writing off five more would give -5 so the constraint `CHECK (qty >= 0)` rejected the statement with an error; the row did not change.
- Query 4: `DELETE ... RETURNING` showed that `C3` would be deleted and `ROLLBACK` brought the row back: the final `SELECT` contains all four products.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| add several rows | one `INSERT` with several sets of values | a loop of single-row `INSERT`s |
| insert or update if the key exists | `INSERT ... ON CONFLICT DO UPDATE` | `SELECT` then `INSERT` or `UPDATE`: a race between queries |
| change by data of another table | `UPDATE ... FROM` | a loop in the application |
| get generated values (`id`) | `RETURNING` | a repeated `SELECT` |
| check a dangerous change | `BEGIN` ... `ROLLBACK` | run at once on live data |
| clear a whole table | `TRUNCATE` | `DELETE` without `WHERE` on large tables |

Comparison with analogues: `INSERT ... ON CONFLICT` is a feature of PostgreSQL and SQLite; the SQL standard, SQL Server and Oracle use `MERGE` for this (PostgreSQL has it since version 15) and MySQL uses `ON DUPLICATE KEY UPDATE` ([dialects](../15-dialects/basics.en.md)). In an application an ORM often does the work instead of hand-written queries ([EF Core](../../../entity-framework-core/overview.en.md)) and generates the same commands; the traps are described in [SQL in applications](../16-sql-in-applications/basics.en.md). More about transactions is in [module 12](../12-transactions-and-isolation/basics.en.md).

## Try it yourself

1. What happens if `UPDATE stock SET qty = 0` is run without `WHERE`?
2. How does `EXCLUDED` in `ON CONFLICT` differ from `stock`?
3. What does `SELECT count(*)` return inside a transaction after `DELETE` and what after `ROLLBACK`?

<details>
<summary>Answers</summary>

1. The stock becomes zero in all rows: `WHERE` picks rows and without it changes touch the whole table. Before a mass change the condition is checked with `SELECT` or the command is run in a transaction.
2. `EXCLUDED` is the row that was attempted to insert (the new values of the delivery) and `stock` is the existing row in conflict. So `stock.qty + EXCLUDED.qty` adds the old stock and the delivery.
3. Inside the transaction after `DELETE` no rows remain (`0`) and after `ROLLBACK` all come back (section “A transaction and rollback”).

</details>

## Summary

- `INSERT` adds rows (several at a time too), skipped columns get `DEFAULT`.
- `UPDATE` and `DELETE` without `WHERE` touch all rows.
- `RETURNING` gives the affected rows without a repeated query.
- `ON CONFLICT DO UPDATE` is insert-or-update in one statement and `UPDATE ... FROM` changes by data of another table.
- Constraints reject invalid changes and `ROLLBACK` cancels everything inside a transaction.

**Next:** constraints protect data but they must be described. How to create tables, choose types and set keys and `CHECK` is in [module 06](../06-ddl-and-constraints/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Manipulation](https://www.postgresql.org/docs/17/dml.html)
- [PostgreSQL: INSERT](https://www.postgresql.org/docs/17/sql-insert.html)
- [PostgreSQL: MERGE](https://www.postgresql.org/docs/17/sql-merge.html)
- [PostgreSQL: Returning Data From Modified Rows](https://www.postgresql.org/docs/17/dml-returning.html)
