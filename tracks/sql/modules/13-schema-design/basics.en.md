---
title: "Schema design: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Schema design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL and constraints](../06-ddl-and-constraints/basics.en.md), [relational model](../01-relational-model/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Schema design is choosing tables, keys and constraints so that a fact is stored **in one place** and invalid states are impossible.

## The flat table problem

All order data in one table:

```sql
CREATE TABLE orders_flat (order_id int, customer_name text, customer_email text, product text, price numeric(8,2), qty int);
INSERT INTO orders_flat VALUES (1,'Ann','ann@x.com','Pen',1.50,10),(1,'Ann','ann@x.com','Book',12.00,1),(2,'Ann','ann@x.com','Pen',1.50,3),(3,'Bob','bob@x.com','Lamp',30.00,1);
```

Ann's email is repeated in three rows. Update it in one row:

```sql
UPDATE orders_flat SET customer_email = 'ann@new.com' WHERE order_id = 1 AND product = 'Pen';
SELECT DISTINCT customer_name, customer_email FROM orders_flat ORDER BY 1, 2;
```

```text
 customer_name | customer_email
---------------+----------------
 Ann           | ann@new.com
 Ann           | ann@x.com
 Bob           | bob@x.com
(3 rows)
```

Now Ann has two different emails: an **update anomaly**. Duplication also causes insert anomalies (you cannot add a customer without an order) and delete anomalies (deleting the last order loses the customer).

## Normalization

The fix is to split entities into tables linked by foreign keys (normal forms in detail — in [module 01](../01-relational-model/advanced.en.md)):

```sql
CREATE TABLE customers (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, email text NOT NULL UNIQUE);
CREATE TABLE products (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL UNIQUE, price numeric(8,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NOT NULL REFERENCES customers(id), placed date NOT NULL DEFAULT current_date);
CREATE TABLE order_items (order_id int NOT NULL REFERENCES orders(id) ON DELETE CASCADE, product_id int NOT NULL REFERENCES products(id), qty int NOT NULL CHECK (qty > 0), unit_price numeric(8,2) NOT NULL, PRIMARY KEY (order_id, product_id));
CREATE INDEX ON order_items (product_id);
INSERT INTO customers (name, email) VALUES ('Ann','ann@x.com'),('Bob','bob@x.com');
INSERT INTO products (name, price) VALUES ('Pen',1.50),('Book',12.00),('Lamp',30.00);
INSERT INTO orders VALUES (1,1,'2026-01-10'),(2,1,'2026-01-11'),(3,2,'2026-01-12');
INSERT INTO order_items VALUES (1,1,10,1.50),(1,2,1,12.00),(2,1,3,1.50),(3,3,1,30.00);
```

Now the email is stored once:

```sql
UPDATE customers SET email = 'ann@new.com' WHERE name = 'Ann';
SELECT c.name, c.email, o.id AS order_id, p.name AS product, i.qty, i.unit_price FROM customers c JOIN orders o ON o.customer_id = c.id JOIN order_items i ON i.order_id = o.id JOIN products p ON p.id = i.product_id ORDER BY o.id, p.id;
```

```text
 name |    email    | order_id | product | qty | unit_price
------+-------------+----------+---------+-----+------------
 Ann  | ann@new.com |        1 | Pen     |  10 |       1.50
 Ann  | ann@new.com |        1 | Book    |   1 |      12.00
 Ann  | ann@new.com |        2 | Pen     |   3 |       1.50
 Bob  | bob@x.com   |        3 | Lamp    |   1 |      30.00
(4 rows)
```

Note the `unit_price` column in `order_items`: it is a **price snapshot** at order time. If the price were taken from `products`, totals of old orders would drift after a price change:

```sql
UPDATE products SET price = 2.00 WHERE name = 'Pen';
SELECT o.id, sum(i.qty * i.unit_price) AS total_snapshot, sum(i.qty * p.price) AS total_if_current FROM orders o JOIN order_items i ON i.order_id = o.id JOIN products p ON p.id = i.product_id GROUP BY o.id ORDER BY o.id;
```

```text
 id | total_snapshot | total_if_current
----+----------------+------------------
  1 |          27.00 |            32.00
  2 |           4.50 |             6.00
  3 |          30.00 |            30.00
(3 rows)
```

`total_snapshot` is the right total (27.00 at order time), `total_if_current` is distorted. That is an example of sensible duplication: a historical fact must not change along with a reference table.

Keys and references protect integrity:

```sql
INSERT INTO order_items VALUES (1, 1, 5, 1.50);
```

```text
ERROR:  duplicate key value violates unique constraint "order_items_pkey"
DETAIL:  Key (order_id, product_id)=(1, 1) already exists.
```

```sql
INSERT INTO orders VALUES (9, 99, '2026-02-01');
```

```text
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
```

## Many-to-many

A student takes many courses, a course has many students. A junction table is needed; its composite primary key forbids duplicates, and relationship columns (`grade`) describe the participation itself:

```sql
CREATE TABLE students (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE courses (id int PRIMARY KEY, title text NOT NULL);
CREATE TABLE enrollments (student_id int REFERENCES students(id) ON DELETE CASCADE, course_id int REFERENCES courses(id) ON DELETE CASCADE, grade int CHECK (grade BETWEEN 1 AND 5), PRIMARY KEY (student_id, course_id));
INSERT INTO students VALUES (1,'Ann'),(2,'Bob'); INSERT INTO courses VALUES (10,'SQL'),(20,'Go');
INSERT INTO enrollments VALUES (1,10,5),(1,20,4),(2,10,3);
```

```sql
SELECT s.name, count(*) AS courses, round(avg(e.grade), 2) AS avg_grade FROM students s JOIN enrollments e ON e.student_id = s.id GROUP BY s.name ORDER BY s.name;
```

```text
 name | courses | avg_grade
------+---------+-----------
 Ann  |       2 |      4.50
 Bob  |       1 |      3.00
(2 rows)
```

```sql
INSERT INTO enrollments VALUES (1,10,2);
```

```text
ERROR:  duplicate key value violates unique constraint "enrollments_pkey"
DETAIL:  Key (student_id, course_id)=(1, 10) already exists.
```

## Naming conventions

| What | Convention |
|---|---|
| Tables and columns | `snake_case`, no spaces or quoted mixed case |
| Table | a noun, usually plural (`orders`) |
| Primary key | `id` or `<table>_id` — uniform across the schema |
| Foreign key | `<entity>_id` (`customer_id`) |
| Time | `created_at`, `updated_at`, `deleted_at` (`timestamptz`) |
| Booleans | `is_active`, `has_...` or just `active` |
| Constraints and indexes | explicit names: `orders_customer_id_fkey`, `accounts_email_active` |

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Range Types](https://www.postgresql.org/docs/17/rangetypes.html)
- [PostgreSQL: JSON Types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL: ltree](https://www.postgresql.org/docs/17/ltree.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
