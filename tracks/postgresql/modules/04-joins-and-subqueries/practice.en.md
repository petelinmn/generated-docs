---
title: "Practicum: Joins and subqueries"
lang: en
track: postgresql
kind: module
doc: practice
slug: 04-joins-and-subqueries
part: 1
tags: [join, subquery, cte, lateral, set-operations]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Joins and subqueries

🌐 [Русский](practice.ru.md) · **English**

Table joins, subqueries and CTEs. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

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
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);
SQL
```

```text
CREATE TABLE
CREATE TABLE
INSERT 0 3
INSERT 0 4
```

**Check:** Customers and orders are created.

## Part 2. Join types

```bash
q -d learn <<'SQL'
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00

SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00 | Eve NULL
SQL
```

```text
 name | amount
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
(3 rows)

 name | amount
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
 Eve  |
(4 rows)
```

**Check:** `LEFT JOIN` kept the customer without orders.

```bash
q -d learn <<'SQL'
SELECT c.name, o.id AS order_id
FROM customers c FULL JOIN orders o ON o.customer_id = c.id
ORDER BY c.id, o.id;
-- Ann 10 | Ann 11 | Bob 12 | Eve NULL | NULL 13
SQL
```

```text
 name | order_id
------+----------
 Ann  |       10
 Ann  |       11
 Bob  |       12
 Eve  |
      |       13
(5 rows)
```

**Check:** `FULL JOIN` shows both a customer without orders and an order without a customer.

## Part 3. ON, USING and table aliases

```bash
q -d learn <<'SQL'
CREATE TABLE employees (id int PRIMARY KEY, name text, manager_id int);
INSERT INTO employees VALUES (1,'Root',NULL),(2,'Mid',1),(3,'Leaf',2);

SELECT e.name, m.name AS manager
FROM employees e LEFT JOIN employees m ON m.id = e.manager_id
ORDER BY e.id;
-- Root NULL | Mid Root | Leaf Mid
SQL
```

```text
CREATE TABLE
INSERT 0 3
 name | manager
------+---------
 Root |
 Mid  | Root
 Leaf | Mid
(3 rows)
```

**Check:** A table joined to itself.

## Part 4. Does a related row exist

```bash
q -d learn <<'SQL'
-- customers that have orders: Ann, Bob (each once)
SELECT name FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);

-- customers without orders: Eve
SELECT name FROM customers c
WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
SQL
```

```text
 name
------
 Ann
 Bob
(2 rows)

 name
------
 Eve
(1 row)
```

**Check:** `EXISTS` and `NOT EXISTS`.

## Part 5. WITH: naming a step

```bash
q -d learn <<'SQL'
WITH totals AS (
    SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id
)
SELECT c.name, t.total
FROM customers c JOIN totals t ON t.customer_id = c.id
WHERE t.total > 30;
-- Ann 120.00
SQL
```

```text
 name | total
------+--------
 Ann  | 120.00
(1 row)
```

**Check:** The CTE sums, the query filters.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Joins and subqueries](overview.en.md)
