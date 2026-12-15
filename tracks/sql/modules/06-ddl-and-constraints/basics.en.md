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
updated: 2026-12-15
---

# DDL and constraints: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Relational model](../01-relational-model/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. **DDL** (Data Definition Language) describes structure: tables, types, constraints. Constraints are rules the database checks itself, independently of the application.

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
DETAIL:  Failing row contains (2, 1, null, Bad, 0, 0.00, draft, 2026-12-15 18:36:18.892323+04).
```

```sql
INSERT INTO books (author_id, title, status) VALUES (1,'Bad2','archived');
```

```text
ERROR:  new row for relation "books" violates check constraint "books_status_check"
DETAIL:  Failing row contains (3, 1, null, Bad2, null, 0.00, archived, 2026-12-15 18:36:18.930952+04).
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
DETAIL:  Failing row contains (6, 2, null, A very long title, null, 0.00, draft, 2026-12-15 18:36:19.967512+04, en).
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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: Data Types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
