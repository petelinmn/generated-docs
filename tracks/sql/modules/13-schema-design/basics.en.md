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
updated: 2026-12-24
---

# Schema design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL and constraints](../06-ddl-and-constraints/basics.en.md), [relational model](../01-relational-model/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 06](../06-ddl-and-constraints/basics.en.md) constraints were studied one by one and in [module 01](../01-relational-model/basics.en.md) the relational model. Now they are assembled into a schema. By the end of the module the reader can:

- find update, insert and delete anomalies in a flat table;
- split data into tables, link them with keys and model a many-to-many relationship;
- move domain rules into schema constraints.

## The model: every fact in one place

**Schema design** is choosing tables, keys and constraints so that every fact is stored in **one place** and invalid states are impossible. The analogy is a library card catalogue: the reader's address is written on one reader card and the loan cards hold only the reader number; on a move one card is corrected. Splitting a flat table into linked ones is called **normalization**. The exception is conscious duplication of a historical fact (the price at the time of the order).

```mermaid
erDiagram
  CUSTOMERS ||--o{ ORDERS : places
  ORDERS ||--|{ ORDER_ITEMS : contains
  PRODUCTS ||--o{ ORDER_ITEMS : "is in"
```

## Preparation

All examples run one after another in an empty PostgreSQL 17 database through `psql`: the tables are created in the examples themselves and no extra preparation is needed. The tables of the scenario (`accounts`, `plans`, `subscriptions`) are separate and do not overlap with the tables of the sections.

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

## A scenario: subscriptions and rules inside the schema

Three techniques that move domain rules from the application into the schema: uniqueness only among “live” rows with soft delete, a reference table with a foreign key and a ban on overlapping periods. The ban on overlaps needs the `btree_gist` extension.

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;

-- 1. Soft delete: an email must be unique only among live accounts
CREATE TABLE accounts (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email      text NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  deleted_at timestamptz
);
CREATE UNIQUE INDEX accounts_email_live ON accounts (lower(email)) WHERE deleted_at IS NULL;
INSERT INTO accounts (email) VALUES ('ann@x.com');
INSERT INTO accounts (email) VALUES ('ANN@x.com');
UPDATE accounts SET deleted_at = now() WHERE email = 'ann@x.com';
INSERT INTO accounts (email) VALUES ('ann@x.com');
SELECT id, email, deleted_at IS NOT NULL AS deleted FROM accounts ORDER BY id;

-- 2. A fixed set of values and a business rule in the schema
CREATE TABLE plans (code text PRIMARY KEY, monthly_price numeric(8,2) NOT NULL CHECK (monthly_price >= 0));
INSERT INTO plans VALUES ('free', 0), ('pro', 9.90);
CREATE TABLE subscriptions (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  account_id int NOT NULL REFERENCES accounts(id),
  plan       text NOT NULL REFERENCES plans(code),
  period     daterange NOT NULL,
  EXCLUDE USING gist (account_id WITH =, period WITH &&)
);
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'free', '[2026-01-01,2026-03-01)');
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-02-01,2026-04-01)');
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-03-01,2026-04-01)');
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'gold', '[2026-05-01,2026-06-01)');

-- 3. The schema answers the question without application code
SELECT a.email, s.plan, lower(s.period) AS starts, upper(s.period) AS ends
FROM subscriptions s JOIN accounts a ON a.id = s.account_id
WHERE s.period @> DATE '2026-03-15'
ORDER BY s.id;
```

```text
CREATE EXTENSION IF NOT EXISTS btree_gist;
CREATE EXTENSION
-- 1. Soft delete: an email must be unique only among live accounts
CREATE TABLE accounts (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email      text NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  deleted_at timestamptz
);
CREATE TABLE
CREATE UNIQUE INDEX accounts_email_live ON accounts (lower(email)) WHERE deleted_at IS NULL;
CREATE INDEX
INSERT INTO accounts (email) VALUES ('ann@x.com');
INSERT 0 1
INSERT INTO accounts (email) VALUES ('ANN@x.com');
ERROR:  duplicate key value violates unique constraint "accounts_email_live"
DETAIL:  Key (lower(email))=(ann@x.com) already exists.
UPDATE accounts SET deleted_at = now() WHERE email = 'ann@x.com';
UPDATE 1
INSERT INTO accounts (email) VALUES ('ann@x.com');
INSERT 0 1
SELECT id, email, deleted_at IS NOT NULL AS deleted FROM accounts ORDER BY id;
 id |   email   | deleted 
----+-----------+---------
  1 | ann@x.com | t
  3 | ann@x.com | f
(2 rows)

-- 2. A fixed set of values and a business rule in the schema
CREATE TABLE plans (code text PRIMARY KEY, monthly_price numeric(8,2) NOT NULL CHECK (monthly_price >= 0));
CREATE TABLE
INSERT INTO plans VALUES ('free', 0), ('pro', 9.90);
INSERT 0 2
CREATE TABLE subscriptions (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  account_id int NOT NULL REFERENCES accounts(id),
  plan       text NOT NULL REFERENCES plans(code),
  period     daterange NOT NULL,
  EXCLUDE USING gist (account_id WITH =, period WITH &&)
);
CREATE TABLE
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'free', '[2026-01-01,2026-03-01)');
INSERT 0 1
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-02-01,2026-04-01)');
ERROR:  conflicting key value violates exclusion constraint "subscriptions_account_id_period_excl"
DETAIL:  Key (account_id, period)=(3, [2026-02-01,2026-04-01)) conflicts with existing key (account_id, period)=(3, [2026-01-01,2026-03-01)).
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-03-01,2026-04-01)');
INSERT 0 1
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'gold', '[2026-05-01,2026-06-01)');
ERROR:  insert or update on table "subscriptions" violates foreign key constraint "subscriptions_plan_fkey"
DETAIL:  Key (plan)=(gold) is not present in table "plans".
-- 3. The schema answers the question without application code
SELECT a.email, s.plan, lower(s.period) AS starts, upper(s.period) AS ends
FROM subscriptions s JOIN accounts a ON a.id = s.account_id
WHERE s.period @> DATE '2026-03-15'
ORDER BY s.id;
   email   | plan |   starts   |    ends    
-----------+------+------------+------------
 ann@x.com | pro  | 2026-03-01 | 2026-04-01
(1 row)
```

### Walkthrough

- Section 1: the partial unique index `WHERE deleted_at IS NULL` on `lower(email)` rejected `ANN@x.com` as a duplicate of a live row and after the soft delete the same address registered again. The identifier 2 is skipped: the failed insert used up a sequence value and gaps in identifiers are normal.
- Section 2: the first subscription is added. The second overlaps it by dates and the exclusion constraint (`EXCLUDE USING gist`) rejected it with `conflicting key value violates exclusion constraint`. A subscription starting on March 1 does not overlap: the upper bound `)` is excluded and the lower bound `[` is included. The plan `gold` is rejected by the foreign key to the reference table `plans`.
- Section 3: the operator `@>` (“contains”) answers the question “which subscription is active on March 15” without an application: only `pro` matches.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| data changes and consistency is needed | a normalized schema (3NF) | one flat table |
| a historical fact (price in an order, delivery address) | a copy of the value in the order row | a reference to a changeable table |
| a many-to-many relationship | a junction table with a composite key | an array of identifiers in a column |
| a fixed set of values | a reference table with a foreign key or `CHECK` | arbitrary text without a check |
| “soft” deletion | a partial unique index over live rows | a plain `UNIQUE`: it forbids re-registration |
| the rule “periods do not overlap” | `EXCLUDE USING gist` | a check in the application: races |
| analytics, reads matter more than writes | a denormalized mart (see [advanced queries](../14-advanced-queries/basics.en.md)) | normalization to the limit |

Comparison with analogues: A normalized schema is the default choice for transactional systems. In document databases ([MongoDB](../../../mongodb/overview.en.md)) data is more often nested into one document and duplicated: reads are faster but updating duplicates falls on the application. For analytics a schema is deliberately denormalized (star, wide tables; see [ClickHouse](../../../clickhouse/overview.en.md)). Normal forms are covered in detail in [module 01](../01-relational-model/advanced.en.md) and types and constraints in [module 06](../06-ddl-and-constraints/basics.en.md). An ORM ([module 16](../16-sql-in-applications/basics.en.md)) generates a schema from classes but the decision about keys and constraints stays with the developer.

## Try it yourself

1. Why does a plain `UNIQUE (email)` get in the way of soft-deleting accounts?
2. Why does `order_items` store `unit_price` if the price is in `products`?
3. What object is needed for a many-to-many relationship and where is a student's grade for a course stored?

<details>
<summary>Answers</summary>

1. A deleted row stays in the table and holds the address forever; a partial unique index `WHERE deleted_at IS NULL` checks only live rows (section 1 of the scenario).
2. It is a snapshot of the price at the time of the order: the total of old orders must not change along with the reference table (section “Normalization”).
3. A junction table with a composite primary key; the grade is its column because it describes the pair “student — course” (section “Many-to-many”).

</details>

## Summary

- A flat table produces update, insert and delete anomalies; normalization stores every fact once.
- Tables are linked by primary and foreign keys; constraints do not let wrong data be saved.
- A many-to-many relationship is modelled by a junction table with a composite key.
- A historical value (the price in an order) is copied on purpose.
- Domain rules (uniqueness of live rows, non-overlapping periods) are expressed by constraints and indexes.

**Next:** the schema is ready but queries can be more complex than joins and grouping. Advanced techniques are in [module 14](../14-advanced-queries/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Range Types](https://www.postgresql.org/docs/17/rangetypes.html)
- [PostgreSQL: JSON Types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL: ltree](https://www.postgresql.org/docs/17/ltree.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
