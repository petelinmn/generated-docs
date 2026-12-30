---
title: "Practicum: Schema design and DDL"
lang: en
track: postgresql
kind: module
doc: practice
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, data-types, primary-key, foreign-key, constraints, normalization]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Schema design and DDL

🌐 [Русский](practice.ru.md) · **English**

Types, constraints and altering tables. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `pg-practice` container with no published ports, and `psql` inside it runs the commands. The `q` function passes SQL from the terminal to `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Part 1. Choosing a type

```bash
q -d learn <<'SQL'
SELECT 0.1::float8 + 0.2::float8 AS f, 0.1 + 0.2 AS n;
-- 0.30000000000000004 | 0.3
SQL
```

```text
          f          |  n
---------------------+-----
 0.30000000000000004 | 0.3
(1 row)
```

**Check:** `float8` is inexact, `numeric` is exact.

## Part 2. Tables and constraints

```bash
q -d learn <<'SQL'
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
SQL
```

```text
CREATE TABLE
CREATE TABLE
CREATE TABLE
CREATE TABLE
INSERT 0 1
INSERT 0 1
INSERT 0 1
INSERT 0 1
```

**Check:** The constrained tables are created.

```bash
q -d learn <<'SQL'
INSERT INTO products (sku, price) VALUES ('B', -1);
-- ERROR:  new row for relation "products" violates check constraint "products_price_check"
INSERT INTO orders (customer_id) VALUES (99);
-- ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
SQL
```

```text
ERROR:  new row for relation "products" violates check constraint "products_price_check"
DETAIL:  Failing row contains (2, B, -1.00).
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
```

**Check:** The constraints rejected bad rows.

## Part 3. Changing and dropping

```bash
q -d learn <<'SQL'
ALTER TABLE products ADD COLUMN active boolean NOT NULL DEFAULT true;
ALTER TABLE products DROP COLUMN active;
CREATE TABLE scratch (id int);
DROP TABLE scratch;
SQL
```

```text
ALTER TABLE
ALTER TABLE
CREATE TABLE
DROP TABLE
```

**Check:** The schema changes are applied.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Schema design and DDL](overview.en.md)
