---
title: "DDL and constraints: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# DDL and constraints: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Relational model](../01-relational-model/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 05](../05-data-modification/basics.en.md) data changed in ready tables. Now it is covered how tables are created and how constraints protect data while an application is not working with them. By the end of the module the reader can:

- describe a table with `CREATE TABLE`, types and defaults;
- choose a type: `numeric` for money, `timestamptz` for moments of time, `text` for strings;
- set `PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK`, `FOREIGN KEY` and delete actions;
- change the structure of a live table with `ALTER TABLE`.

## The model: house rules

**DDL** (Data Definition Language) is the commands that describe structure: tables, types, constraints. A table is a card template: for each field a type (what can be written), a default and rules are given. Constraints are house rules: the database checks them itself on any write from any application, script or manual command so they are more reliable than checks in code. A foreign key additionally decides the fate of related rows on delete: `RESTRICT` forbids, `CASCADE` deletes the children and `SET NULL` nulls the reference.

```mermaid
flowchart TD
  C["shop_customers: PK, UNIQUE email"] -->|"FK, ON DELETE RESTRICT"| O["shop_orders: CHECK status, CHECK total > 0"]
  O -->|"FK, ON DELETE CASCADE"| L["shop_order_lines: PK (order_id, line_no), CHECK qty > 0"]
```

## CREATE TABLE

```sql
CREATE TABLE authors (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, email text);
CREATE TABLE books (
  id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  author_id int NOT NULL REFERENCES authors(id) ON DELETE CASCADE,
  isbn char(13) UNIQUE,
  title text NOT NULL,
  pages int CHECK (pages > 0),
  price numeric(8,2) NOT NULL DEFAULT 0 CHECK (price >= 0),
  status text NOT NULL DEFAULT 'draft' CHECK (status IN ('draft','published')),
  created_at timestamptz NOT NULL DEFAULT now()
);
```

What is here: a primary key (`PRIMARY KEY`), an identity column, a foreign key (`REFERENCES`), uniqueness (`UNIQUE`), `NOT NULL`, defaults (`DEFAULT`) and checks (`CHECK`). The resulting structure:

```sql
\d books
```

```text
                                      Table "m06.books"
   Column   |           Type           | Collation | Nullable |           Default
------------+--------------------------+-----------+----------+------------------------------
 id         | integer                  |           | not null | generated always as identity
 author_id  | integer                  |           | not null |
 isbn       | character(13)            |           |          |
 title      | text                     |           | not null |
 pages      | integer                  |           |          |
 price      | numeric(8,2)             |           | not null | 0
 status     | text                     |           | not null | 'draft'::text
 created_at | timestamp with time zone |           | not null | now()
Indexes:
    "books_pkey" PRIMARY KEY, btree (id)
    "books_isbn_key" UNIQUE CONSTRAINT, btree (isbn)
Check constraints:
    "books_pages_check" CHECK (pages > 0)
    "books_price_check" CHECK (price >= 0::numeric)
    "books_status_check" CHECK (status = ANY (ARRAY['draft'::text, 'published'::text]))
Foreign-key constraints:
    "books_author_id_fkey" FOREIGN KEY (author_id) REFERENCES authors(id) ON DELETE CASCADE
```

PostgreSQL named the constraints itself (`books_pkey`, `books_pages_check`, ...). Explicit names are handier: `CONSTRAINT books_pages_positive CHECK (pages > 0)`.

## Data types

| Need | Type | Note |
|---|---|---|
| integer | `smallint`, `integer`, `bigint` | 2, 4, 8 bytes |
| money, exact fractions | `numeric(p,s)` | exact, no rounding errors |
| approximate fractions | `real`, `double precision` | fast but inexact |
| string | `text`, `varchar(n)`, `char(n)` | in PostgreSQL `text` is no slower than `varchar` |
| date and time | `date`, `timestamp`, `timestamptz` | for points in time use `timestamptz` |
| boolean | `boolean` | `true`, `false`, `NULL` |
| unique identifier | `uuid` | |
| structure | `jsonb`, `array`, `enum` | |

Floating point is inexact, `numeric` is exact:

```sql
SELECT 0.1::float8+0.2::float8 AS f8, 0.1::numeric+0.2::numeric AS n, (0.1::float8+0.2::float8)=0.3 AS eq_f, (0.1::numeric+0.2::numeric)=0.3 AS eq_n;
```

```text
         f8          |  n  | eq_f | eq_n
---------------------+-----+------+------
 0.30000000000000004 | 0.3 | f    | t
(1 row)
```

Integer overflow is an error, not silent truncation; `bigint` holds more:

```sql
SELECT 2147483647::int + 1;
```

```text
ERROR:  integer out of range
```

```sql
SELECT 2147483647::bigint + 1 AS ok;
```

```text
     ok
------------
 2147483648
(1 row)
```

`numeric(5,2)` holds at most three digits before the decimal point:

```sql
SELECT 12345.678::numeric(5,2);
```

```text
ERROR:  numeric field overflow
DETAIL:  A field with precision 5, scale 2 must round to an absolute value less than 10^3.
```

An explicit cast to `varchar(n)` truncates the string. Length is counted in characters, not bytes:

```sql
SELECT 'abc'::varchar(2);
```

```text
 varchar
---------
 ab
(1 row)
```

```sql
SELECT length('héllo') AS chars, octet_length('héllo') AS bytes, 'abc'::char(5) || '|' AS padded, 'abc'::varchar(5) || '|' AS varying;
```

```text
 chars | bytes | padded | varying
-------+-------+--------+---------
     5 |     6 | abc|   | abc|
(1 row)
```

`timestamptz` normalizes the moment to UTC on storage and shows it in the session time zone (here `+04`), while `timestamp` stores "as is" with no zone:

```sql
SELECT '2026-03-01 10:00+02'::timestamptz AS tz, '2026-03-01 10:00'::timestamp AS plain;
```

```text
           tz           |        plain
------------------------+---------------------
 2026-03-01 12:00:00+04 | 2026-03-01 10:00:00
(1 row)
```

## Constraints

**NOT NULL** forbids an empty value. **PRIMARY KEY** = `UNIQUE` + `NOT NULL`:

```sql
CREATE TABLE pk (id int PRIMARY KEY); INSERT INTO pk VALUES (NULL);
```

```text
ERROR:  null value in column "id" of relation "pk" violates not-null constraint
DETAIL:  Failing row contains (null).
```

**UNIQUE** allows several `NULL`s (they are not equal to each other) unless `NULLS NOT DISTINCT` is given:

```sql
CREATE TABLE u (a int, b int, UNIQUE (a,b)); INSERT INTO u VALUES (1,NULL),(1,NULL); SELECT count(*) FROM u;
```

```text
 count
-------
     2
(1 row)
```

```sql
CREATE TABLE u2 (a int, b int, UNIQUE NULLS NOT DISTINCT (a,b)); INSERT INTO u2 VALUES (1,NULL),(1,NULL);
```

```text
ERROR:  duplicate key value violates unique constraint "u2_a_b_key"
DETAIL:  Key (a, b)=(1, null) already exists.
```

**CHECK** rejects a row if the condition is false. If the condition yields `NULL`, the row passes:

```sql
CREATE TABLE ch (a int, b int, CHECK (a < b)); INSERT INTO ch VALUES (NULL, 1), (1, NULL); SELECT count(*) FROM ch;
```

```text
 count
-------
     2
(1 row)
```

Violations on the `books` table:

```sql
INSERT INTO authors (name) VALUES ('Lem'), ('Strugatsky') RETURNING id;
```

```text
 id
----
  1
  2
(2 rows)
```

```sql
INSERT INTO books (author_id, title, pages) VALUES (1,'Solaris',204);
```

```sql
INSERT INTO books (author_id, title, pages) VALUES (1,'Bad',0);
```

```text
ERROR:  new row for relation "books" violates check constraint "books_pages_check"
DETAIL:  Failing row contains (2, 1, null, Bad, 0, 0.00, draft, 2026-12-15 18:47:47.256309+04).
```

```sql
INSERT INTO books (author_id, title, status) VALUES (1,'Bad2','archived');
```

```text
ERROR:  new row for relation "books" violates check constraint "books_status_check"
DETAIL:  Failing row contains (3, 1, null, Bad2, null, 0.00, archived, 2026-12-15 18:47:47.294246+04).
```

```sql
INSERT INTO books (author_id, title, isbn) VALUES (2,'A','1234567890123'),(2,'B','1234567890123');
```

```text
ERROR:  duplicate key value violates unique constraint "books_isbn_key"
DETAIL:  Key (isbn)=(1234567890123) already exists.
```

The valid row stayed, the others were rejected:

```sql
SELECT id, title, status, price, pages FROM books;
```

```text
 id |  title  | status | price | pages
----+---------+--------+-------+-------
  1 | Solaris | draft  |  0.00 |   204
(1 row)
```

## Foreign keys

A foreign key forbids a reference to a nonexistent row:

```sql
CREATE TABLE p2 (id int PRIMARY KEY); CREATE TABLE c2 (id int, p int REFERENCES p2); INSERT INTO c2 VALUES (1,5);
```

```text
ERROR:  insert or update on table "c2" violates foreign key constraint "c2_p_fkey"
DETAIL:  Key (p)=(5) is not present in table "p2".
```

And deleting a row that is referenced:

```sql
INSERT INTO p2 VALUES (1); INSERT INTO c2 VALUES (1,1); DELETE FROM p2;
```

```text
ERROR:  update or delete on table "p2" violates foreign key constraint "c2_p_fkey" on table "c2"
DETAIL:  Key (id)=(1) is still referenced from table "c2".
```

That is the default behavior (`NO ACTION`). Other options: `ON DELETE CASCADE` deletes dependent rows, `ON DELETE SET NULL` nulls the reference. `books` uses `CASCADE`:

```sql
DELETE FROM authors WHERE id = 1;
```

```sql
SELECT count(*) FROM books;
```

```text
 count
-------
     0
(1 row)
```

The cascade deleted author 1's books together with the author. The `SET NULL` variant:

```sql
CREATE TABLE p (id int PRIMARY KEY); CREATE TABLE c (id int, p int REFERENCES p ON DELETE SET NULL); INSERT INTO p VALUES (1); INSERT INTO c VALUES (1,1); DELETE FROM p; SELECT * FROM c;
```

```text
 id | p
----+---
  1 |
(1 row)
```

## DEFAULT

`DEFAULT` is substituted only if the column is not specified. An explicit `NULL` does not trigger it:

```sql
CREATE TABLE d (id int, t timestamptz DEFAULT now(), n int DEFAULT 5); INSERT INTO d (id) VALUES (1); INSERT INTO d (id, n) VALUES (2, NULL); SELECT id, n, t IS NOT NULL AS has_t FROM d;
```

```text
 id | n | has_t
----+---+-------
  1 | 5 | t
  2 |   | t
(2 rows)
```

## ALTER TABLE and DROP

```sql
ALTER TABLE books ADD COLUMN lang text NOT NULL DEFAULT 'en';
```

Adding a `CHECK` verifies both new and existing rows:

```sql
ALTER TABLE books ADD CONSTRAINT books_title_len CHECK (length(title) <= 10);
```

```sql
INSERT INTO books (author_id, title) VALUES (2,'A very long title');
```

```text
ERROR:  new row for relation "books" violates check constraint "books_title_len"
DETAIL:  Failing row contains (6, 2, null, A very long title, null, 0.00, draft, 2026-12-15 18:47:48.66631+04, en).
```

A `NOT NULL` column without a default cannot be added to a non-empty table:

```sql
CREATE TABLE t1 (a int); INSERT INTO t1 VALUES (1); ALTER TABLE t1 ADD COLUMN b int NOT NULL;
```

```text
ERROR:  column "b" of relation "t1" contains null values
```

Renaming and dropping columns:

```sql
ALTER TABLE books DROP COLUMN lang;
ALTER TABLE books RENAME COLUMN title TO name;
```

`DROP TABLE` refuses to drop a table that is referenced:

```sql
DROP TABLE authors;
```

```text
ERROR:  cannot drop table authors because other objects depend on it
DETAIL:  constraint books_author_id_fkey on table books depends on table authors
HINT:  Use DROP ... CASCADE to drop the dependent objects too.
```

`IF EXISTS` makes the command safe to re-run:

```sql
DROP TABLE IF EXISTS nothere;
```

```text
NOTICE:  table "nothere" does not exist, skipping
```

## A scenario: an orders schema with named constraints

Three tables describe customers, orders and order lines. Every rule has a name so an error message shows at once what was violated. At the end the structure of a live table is changed with `ALTER TABLE`.

```sql
-- The orders schema with named constraints
CREATE TABLE shop_customers (
  id    int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email text NOT NULL,
  CONSTRAINT shop_customers_email_key UNIQUE (email)
);
CREATE TABLE shop_orders (
  id          int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  customer_id int NOT NULL REFERENCES shop_customers(id) ON DELETE RESTRICT,
  status      text NOT NULL DEFAULT 'new',
  total       numeric(10,2) NOT NULL,
  created_at  timestamptz NOT NULL DEFAULT now(),
  CONSTRAINT shop_orders_status_valid CHECK (status IN ('new', 'paid', 'shipped')),
  CONSTRAINT shop_orders_total_positive CHECK (total > 0)
);
CREATE TABLE shop_order_lines (
  order_id int NOT NULL REFERENCES shop_orders(id) ON DELETE CASCADE,
  line_no  int NOT NULL,
  qty      int NOT NULL CHECK (qty > 0),
  PRIMARY KEY (order_id, line_no)
);

INSERT INTO shop_customers (email) VALUES ('anna@example.com');
INSERT INTO shop_orders (customer_id, total) VALUES (1, 120.00);
INSERT INTO shop_order_lines VALUES (1, 1, 2), (1, 2, 1);

-- 1. Each rule rejects its own violation
INSERT INTO shop_customers (email) VALUES ('anna@example.com');
INSERT INTO shop_orders (customer_id, total, status) VALUES (1, 10, 'lost');
INSERT INTO shop_orders (customer_id, total) VALUES (1, 0);
INSERT INTO shop_orders (customer_id, total) VALUES (99, 10);

-- 2. Foreign-key actions: RESTRICT on the customer, CASCADE on the lines
DELETE FROM shop_customers WHERE id = 1;
DELETE FROM shop_orders WHERE id = 1;
SELECT count(*) AS lines_left FROM shop_order_lines;

-- 3. A change of the structure of a live table
ALTER TABLE shop_customers ADD COLUMN vip boolean NOT NULL DEFAULT false;
SELECT id, email, vip FROM shop_customers;
```

```text
-- The orders schema with named constraints
CREATE TABLE shop_customers (
  id    int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email text NOT NULL,
  CONSTRAINT shop_customers_email_key UNIQUE (email)
);
CREATE TABLE
CREATE TABLE shop_orders (
  id          int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  customer_id int NOT NULL REFERENCES shop_customers(id) ON DELETE RESTRICT,
  status      text NOT NULL DEFAULT 'new',
  total       numeric(10,2) NOT NULL,
  created_at  timestamptz NOT NULL DEFAULT now(),
  CONSTRAINT shop_orders_status_valid CHECK (status IN ('new', 'paid', 'shipped')),
  CONSTRAINT shop_orders_total_positive CHECK (total > 0)
);
CREATE TABLE
CREATE TABLE shop_order_lines (
  order_id int NOT NULL REFERENCES shop_orders(id) ON DELETE CASCADE,
  line_no  int NOT NULL,
  qty      int NOT NULL CHECK (qty > 0),
  PRIMARY KEY (order_id, line_no)
);
CREATE TABLE
INSERT INTO shop_customers (email) VALUES ('anna@example.com');
INSERT 0 1
INSERT INTO shop_orders (customer_id, total) VALUES (1, 120.00);
INSERT 0 1
INSERT INTO shop_order_lines VALUES (1, 1, 2), (1, 2, 1);
INSERT 0 2
-- 1. Each rule rejects its own violation
INSERT INTO shop_customers (email) VALUES ('anna@example.com');
ERROR:  duplicate key value violates unique constraint "shop_customers_email_key"
DETAIL:  Key (email)=(anna@example.com) already exists.
INSERT INTO shop_orders (customer_id, total, status) VALUES (1, 10, 'lost');
ERROR:  new row for relation "shop_orders" violates check constraint "shop_orders_status_valid"
DETAIL:  Failing row contains (2, 1, lost, 10.00, 2026-12-25 11:19:30.314802+00).
INSERT INTO shop_orders (customer_id, total) VALUES (1, 0);
ERROR:  new row for relation "shop_orders" violates check constraint "shop_orders_total_positive"
DETAIL:  Failing row contains (3, 1, new, 0.00, 2026-12-25 11:19:30.31523+00).
INSERT INTO shop_orders (customer_id, total) VALUES (99, 10);
ERROR:  insert or update on table "shop_orders" violates foreign key constraint "shop_orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "shop_customers".
-- 2. Foreign-key actions: RESTRICT on the customer, CASCADE on the lines
DELETE FROM shop_customers WHERE id = 1;
ERROR:  update or delete on table "shop_customers" violates foreign key constraint "shop_orders_customer_id_fkey" on table "shop_orders"
DETAIL:  Key (id)=(1) is still referenced from table "shop_orders".
DELETE FROM shop_orders WHERE id = 1;
DELETE 1
SELECT count(*) AS lines_left FROM shop_order_lines;
 lines_left 
------------
          0
(1 row)

-- 3. A change of the structure of a live table
ALTER TABLE shop_customers ADD COLUMN vip boolean NOT NULL DEFAULT false;
ALTER TABLE
SELECT id, email, vip FROM shop_customers;
 id |      email       | vip 
----+------------------+-----
  1 | anna@example.com | f
(1 row)
```

### Walkthrough

- Query 1: each violation gives an error with its own name: `shop_customers_email_key` (a repeated email), `shop_orders_status_valid` (an invalid status), `shop_orders_total_positive` (a sum of 0) and `shop_orders_customer_id_fkey` (there is no customer 99). Named constraints are read in a log without guessing.
- Query 2: `ON DELETE RESTRICT` did not allow deleting a customer who has orders. The order was deleted and with it by `ON DELETE CASCADE` both lines disappeared (`lines_left` = 0).
- Query 3: `ADD COLUMN ... NOT NULL DEFAULT false` added a column to a table with data: the existing row got the default value so the `NOT NULL` constraint is not violated.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| money and exact fractions | `numeric(p, s)` | `float`: rounding errors |
| a moment of time | `timestamptz` | `timestamp` without a zone, a string |
| allowed values from a short list | `CHECK (status IN (...))` or `enum` | arbitrary text |
| a link between tables | `FOREIGN KEY` | a check only in the application |
| deleting a parent together with children | `ON DELETE CASCADE` | manual deletion in several queries |
| forbidding deleting a parent with children | `ON DELETE RESTRICT` (default `NO ACTION`) | `CASCADE` for important data |
| a schema that changes often and unpredictably | a document database or `jsonb` | dozens of optional columns |

Comparison with analogues: Constraints in the database are checked always while checks in an application ([EF Core](../../../entity-framework-core/overview.en.md), [Python](../../../python/overview.en.md)) can be bypassed by another client or a bug; so rules are duplicated in both places and the main ones are left in the database. Types differ between DBMSs: `timestamptz` and `text` are specific to PostgreSQL ([dialects](../15-dialects/basics.en.md)). A good schema is the subject of the [design module](../13-schema-design/basics.en.md).

## Try it yourself

1. What happens if the customer with id 1 is deleted after their order is deleted in the scenario?
2. Why is `numeric` chosen for money and not `float8`?
3. How does `PRIMARY KEY` differ from `UNIQUE`?

<details>
<summary>Answers</summary>

1. The deletion succeeds: there are no referring orders and `RESTRICT` blocks nothing.
2. `float8` is binary approximate: `0.1 + 0.2 = 0.30000000000000004` and comparison with `0.3` is false; `numeric` stores decimal fractions exactly (section “Data types”).
3. `PRIMARY KEY` = `UNIQUE` + `NOT NULL` and there is one per table; `UNIQUE` allows `NULL` (several) and may be multiple.

</details>

## Summary

- `CREATE TABLE` sets columns, types, defaults and constraints.
- Money is stored in `numeric` and moments of time in `timestamptz`; integer overflow is an error.
- `PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK`, `FOREIGN KEY` protect data independently of the application; constraints are given names.
- The foreign key action on delete is chosen explicitly: `RESTRICT`, `CASCADE`, `SET NULL`.
- `ALTER TABLE` changes a live table: a new `NOT NULL` column needs a default.

**Next:** the schema is ready but queries often need to be built from the results of other queries. Subqueries and common table expressions are in [module 07](../07-subqueries-and-cte/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: Data Types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
