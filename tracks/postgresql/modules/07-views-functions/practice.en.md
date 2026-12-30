---
title: "Practicum: Views and functions"
lang: en
track: postgresql
kind: module
doc: practice
slug: 07-views-functions
part: 2
tags: [view, materialized-view, plpgsql, stored-procedure, trigger]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Views and functions

🌐 [Русский](practice.ru.md) · **English**

Views and SQL functions. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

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

## Part 1. Data for the examples

```bash
q -d learn <<'SQL'
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);
SQL
```

```text
CREATE TABLE
INSERT 0 3
```

**Check:** A products table.

## Part 2. Views

```bash
q -d learn <<'SQL'
CREATE VIEW active_products AS
    SELECT id, name, price, active FROM products WHERE active;

SELECT id, name FROM active_products ORDER BY id;   -- 1 Pen | 2 Book
SQL
```

```text
CREATE VIEW
 id | name
----+------
  1 | Pen
  2 | Book
(2 rows)
```

**Check:** The view shows active products only.

## Part 3. SQL functions

```bash
q -d learn <<'SQL'
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);

SELECT price_with_tax(10), price_with_tax(10, rate => 0.1);   -- 12.00 | 11.00
SQL
```

```text
CREATE FUNCTION
 price_with_tax | price_with_tax
----------------+----------------
          12.00 |          11.00
(1 row)
```

**Check:** A parameter with a default.

## Part 4. Functions returning rows

```bash
q -d learn <<'SQL'
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT id, price FROM products WHERE price < limit_price
$$;

SELECT * FROM cheaper_than(20) ORDER BY id;
SQL
```

```text
CREATE FUNCTION
 id | price
----+-------
  1 |  2.00
  2 | 15.00
(2 rows)
```

**Check:** The function returns a table.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Views and functions](overview.en.md)
