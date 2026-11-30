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
status: verified
updated: 2026-11-30
---

# Schema design and DDL: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL queries](../02-sql-queries/overview.en.md) · **Time:** ~2 h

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

## Common beginner mistakes

- ❌ Money in `float` → ✅ `numeric`.
- ❌ A mandatory relation without `NOT NULL` on the foreign key → ✅ add `NOT NULL`.
- ❌ Checking uniqueness only in the application → ✅ `UNIQUE` in the database: two concurrent requests both pass a check in code.
- ❌ A comma-separated list in one column → ✅ a separate table.

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: data types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: modifying tables](https://www.postgresql.org/docs/17/ddl-alter.html)
