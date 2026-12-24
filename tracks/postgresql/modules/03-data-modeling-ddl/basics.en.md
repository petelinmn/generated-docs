---
title: "Schema design and DDL: fundamentals"
lang: en
track: postgresql
kind: module
doc: basics
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, data-types, primary-key, foreign-key, constraints]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Schema design and DDL: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL queries](../02-sql-queries/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 02](../02-sql-queries/basics.en.md) orders kept the customer name as plain text: the same name can be written in different ways and an order can be created for a nonexistent customer. Rules that always hold, regardless of the application, are set in the database itself. By the end of the module the reader can:

- choose column types, including for money and moments of time;
- describe the constraints `PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK` and foreign keys;
- lay out the data of the shop in related tables;
- read messages about violations of constraints and understand what `ON DELETE CASCADE` and the ban on deleting do.

## The model: a data schema as a set of rules

A **constraint** is a rule that the server checks at every write; a command that violated it is rejected entirely. A **foreign key (`REFERENCES`)** is a column whose value must exist in another table: that is how an order row refers to a customer. **Normalization** is laying data out so that each fact is stored once: a customer in `customers`, the price of a product in `products` and an order refers to them. A many-to-many relationship (an order contains many products and a product belongs to many orders) is expressed by a third table `order_items`.

An analogy: constraints are turnstiles at the entrance: it does not matter who goes (an application, a manual query, a script), an invalid row will not pass.

```mermaid
erDiagram
    customers ||--o{ orders : places
    orders ||--o{ order_items : contains
    products ||--o{ order_items : appears_in
```

## Why it matters

A schema is a set of rules the database always enforces, whatever code writes to it. A declared constraint cannot be bypassed by an application bug or a manual query.

Results were produced on PostgreSQL 17.11.

## Choosing a type

| Data | Type | Note |
|---|---|---|
| integers | `integer`, `bigint` | `bigint` for growing keys |
| money | `numeric(12,2)` | exact decimal arithmetic |
| measurements | `double precision` | approximate |
| strings | `text` | `varchar(n)` when a limit is required |
| boolean | `boolean` | |
| date | `date` | |
| instant | `timestamptz` | |
| identifier | `uuid`, identity | |

```sql
SELECT 0.1::float8 + 0.2::float8 AS f, 0.1 + 0.2 AS n;
-- 0.30000000000000004 | 0.3
```

## Tables and constraints

```sql
CREATE TABLE customers (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE products (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku   text NOT NULL UNIQUE,
    price numeric(12,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    created_at  timestamptz NOT NULL DEFAULT now());
CREATE TABLE order_items (
    order_id   bigint NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id bigint NOT NULL REFERENCES products(id),
    quantity   int NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_id, product_id));

INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT INTO products (sku, price) VALUES ('A', 10);
INSERT INTO orders (customer_id) VALUES (1);
INSERT INTO order_items VALUES (1, 1, 2);
```

```mermaid
erDiagram
    customers ||--o{ orders : places
    orders ||--o{ order_items : contains
    products ||--o{ order_items : appears_in
```

| Constraint | Guarantees |
|---|---|
| `PRIMARY KEY` | uniqueness and not `NULL`; one per table |
| `UNIQUE` | no duplicates |
| `NOT NULL` | a value is present |
| `CHECK` | the condition is not false |
| `REFERENCES` | the parent row exists |
| `DEFAULT` | value when omitted (not a constraint) |

A violation rejects the whole statement:

```sql
INSERT INTO products (sku, price) VALUES ('B', -1);
-- ERROR:  new row for relation "products" violates check constraint "products_price_check"
INSERT INTO orders (customer_id) VALUES (99);
-- ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
```

## Changing and dropping

```sql
ALTER TABLE products ADD COLUMN active boolean NOT NULL DEFAULT true;
ALTER TABLE products DROP COLUMN active;
CREATE TABLE scratch (id int);
DROP TABLE scratch;
```

`DROP` removes the data too. First make sure there is a backup and that you are connected to the right database.

## A scenario: the shop schema and rule violations

The script creates four tables in a separate schema `m03`, inserts valid data and then tries to violate each rule in turn. The results were obtained on PostgreSQL 17.12 (`psql -a`, errors are shown where they happened):

`ddl.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m03 CASCADE;
CREATE SCHEMA m03;
SET search_path = m03;

CREATE TABLE customers (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE products (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku   text NOT NULL UNIQUE,
    price numeric(12,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    created_at  timestamptz NOT NULL DEFAULT now());
CREATE TABLE order_items (
    order_id   bigint NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id bigint NOT NULL REFERENCES products(id),
    quantity   int NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_id, product_id));

INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT INTO products (sku, price) VALUES ('A', 10), ('B', 25.50);
INSERT INTO orders (customer_id) VALUES (1);
INSERT INTO order_items VALUES (1, 1, 2), (1, 2, 1);

-- every rule rejects a bad row
INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT INTO products (sku, price) VALUES ('C', -1);
INSERT INTO orders (customer_id) VALUES (99);
INSERT INTO order_items VALUES (1, 1, 5);
INSERT INTO order_items VALUES (1, 2, 0);
INSERT INTO products (sku) VALUES ('D');

-- a parent with children cannot be deleted; a cascade removes the children
DELETE FROM products WHERE id = 1;
SELECT count(*) AS items_before FROM order_items;
DELETE FROM orders WHERE id = 1;
SELECT count(*) AS items_after FROM order_items;

-- money and floats
SELECT 0.1::float8 + 0.2::float8 AS float_sum, 0.1 + 0.2 AS numeric_sum;
\d m03.order_items
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m03 CASCADE;
DROP SCHEMA
CREATE SCHEMA m03;
CREATE SCHEMA
SET search_path = m03;
SET
CREATE TABLE customers (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE
CREATE TABLE products (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku   text NOT NULL UNIQUE,
    price numeric(12,2) NOT NULL CHECK (price >= 0));
CREATE TABLE
CREATE TABLE orders (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    created_at  timestamptz NOT NULL DEFAULT now());
CREATE TABLE
CREATE TABLE order_items (
    order_id   bigint NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id bigint NOT NULL REFERENCES products(id),
    quantity   int NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_id, product_id));
CREATE TABLE
INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT 0 1
INSERT INTO products (sku, price) VALUES ('A', 10), ('B', 25.50);
INSERT 0 2
INSERT INTO orders (customer_id) VALUES (1);
INSERT 0 1
INSERT INTO order_items VALUES (1, 1, 2), (1, 2, 1);
INSERT 0 2
-- every rule rejects a bad row
INSERT INTO customers (email) VALUES ('ada@example.com');
ERROR:  duplicate key value violates unique constraint "customers_email_key"
DETAIL:  Key (email)=(ada@example.com) already exists.
INSERT INTO products (sku, price) VALUES ('C', -1);
ERROR:  new row for relation "products" violates check constraint "products_price_check"
DETAIL:  Failing row contains (3, C, -1.00).
INSERT INTO orders (customer_id) VALUES (99);
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
INSERT INTO order_items VALUES (1, 1, 5);
ERROR:  duplicate key value violates unique constraint "order_items_pkey"
DETAIL:  Key (order_id, product_id)=(1, 1) already exists.
INSERT INTO order_items VALUES (1, 2, 0);
ERROR:  new row for relation "order_items" violates check constraint "order_items_quantity_check"
DETAIL:  Failing row contains (1, 2, 0).
INSERT INTO products (sku) VALUES ('D');
ERROR:  null value in column "price" of relation "products" violates not-null constraint
DETAIL:  Failing row contains (4, D, null).
-- a parent with children cannot be deleted; a cascade removes the children
DELETE FROM products WHERE id = 1;
ERROR:  update or delete on table "products" violates foreign key constraint "order_items_product_id_fkey" on table "order_items"
DETAIL:  Key (id)=(1) is still referenced from table "order_items".
SELECT count(*) AS items_before FROM order_items;
 items_before 
--------------
            2
(1 row)

DELETE FROM orders WHERE id = 1;
DELETE 1
SELECT count(*) AS items_after FROM order_items;
 items_after 
-------------
           0
(1 row)

-- money and floats
SELECT 0.1::float8 + 0.2::float8 AS float_sum, 0.1 + 0.2 AS numeric_sum;
      float_sum      | numeric_sum 
---------------------+-------------
 0.30000000000000004 |         0.3
(1 row)

\d m03.order_items
                Table "m03.order_items"
   Column   |  Type   | Collation | Nullable | Default 
------------+---------+-----------+----------+---------
 order_id   | bigint  |           | not null | 
 product_id | bigint  |           | not null | 
 quantity   | integer |           | not null | 
Indexes:
    "order_items_pkey" PRIMARY KEY, btree (order_id, product_id)
Check constraints:
    "order_items_quantity_check" CHECK (quantity > 0)
Foreign-key constraints:
    "order_items_order_id_fkey" FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE CASCADE
    "order_items_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id)
```

### Walkthrough

- A repeated address `ada@example.com` was rejected by the `UNIQUE` constraint (`customers_email_key`); an order for customer 99 by the foreign key: there is no such customer.
- The price `-1` violates `CHECK (price >= 0)`, the quantity `0` violates `CHECK (quantity > 0)` and a product without a price violates `NOT NULL`. The message names the constraint and the row so the cause is clear at once.
- A second record of the pair `(1, 1)` in `order_items` violates the composite primary key: a product is stated once in an order and the number of pieces is kept in `quantity`.
- `DELETE FROM products WHERE id = 1` was rejected: a row of an order refers to the product. Deleting an order (`ON DELETE CASCADE`) removed its rows too: `items_after` is 0.
- Money is kept by `numeric`: `0.1 + 0.2` gives `0.3` while the same numbers in `float8` give `0.30000000000000004`.
- `\d` shows the resulting description: types, `not null`, the index of the primary key, `CHECK` and foreign keys with the cascade rule.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| money | `numeric(12,2)` | `float`: rounding errors |
| a moment of time | `timestamptz` | `timestamp` without a time zone if an absolute moment matters |
| uniqueness | `UNIQUE` in the database | a check only in the application: a race of requests |
| a relationship between tables | a foreign key | a text field "by agreement" |
| a list of values of an entity | a separate table | comma-separated values in one column |
| checking an allowed range | `CHECK` | only validation in a form |

Comparison with analogues: in document stores and key-value stores ([OpenSearch](../../../opensearch/overview.en.md), [Redis](../../../redis/overview.en.md)) such rules are checked by the application while a relational database takes them on; the price is a less flexible schema changed with `ALTER TABLE` commands. Deeper design questions are in the [SQL track](../../../sql/overview.en.md).

## Try it yourself

1. Run `DROP TABLE customers` while `orders` refers to it. What does the server answer?
2. Add a column `stock int NOT NULL` without a default to the non-empty table `products`. Will it work?
3. Insert a customer `Ada@example.com` when `ada@example.com` exists. Does `UNIQUE` fire?

<details>
<summary>Answers</summary>

1. `cannot drop table customers because other objects depend on it` and a hint about `DROP … CASCADE` that would drop the dependent constraints too (checked by running).
2. No: `column "stock" of relation "products" contains null values` — existing rows have no value; a `DEFAULT 0` or filling in several steps is needed.
3. No, the insert passes: `UNIQUE` is case-sensitive and the table will have 2 rows. For case-insensitive uniqueness an index on `lower(email)` or the type `citext` is needed.

</details>

## Common beginner mistakes

- ❌ Money in `float` → ✅ `numeric`.
- ❌ A mandatory relation without `NOT NULL` on the foreign key → ✅ add `NOT NULL`.
- ❌ Checking uniqueness only in the application → ✅ `UNIQUE` in the database: two concurrent requests both pass a check in code.
- ❌ A comma-separated list in one column → ✅ a separate table.

## Summary

- Types are chosen by meaning: money — `numeric`, a moment of time — `timestamptz`, growing keys — `bigint`.
- Constraints (`PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK`, `REFERENCES`) always apply and a command that violated one is rejected entirely.
- A foreign key protects from references to nonexistent rows and from deleting what is referenced; `ON DELETE CASCADE` deletes dependent rows.
- Each fact is stored once; a many-to-many relationship is expressed by an intermediate table.
- `DROP` and `ALTER` change data irreversibly: a backup is needed before them.

**Next:** the data is now laid out in tables and answers to the shop's questions lie in several of them at once. How to gather them with a query — in [module 04](../04-joins-and-subqueries/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: data types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: modifying tables](https://www.postgresql.org/docs/17/ddl-alter.html)
