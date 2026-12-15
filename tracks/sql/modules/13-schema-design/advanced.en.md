---
title: "Schema design: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Schema design: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Surrogate and natural keys

A **natural key** is a real attribute (email, ISBN); a **surrogate** is technical (`id`). Natural keys change (an email is replaced) and may be composite; surrogates are stable but do not protect from duplicates of real objects: next to a surrogate key a `UNIQUE` on the natural attribute is needed (like `email` in `customers`).

Key sizes:

```sql
SELECT pg_column_size(1::int) AS int_bytes, pg_column_size(1::bigint) AS bigint_bytes, pg_column_size(gen_random_uuid()) AS uuid_bytes;
```

```text
 int_bytes | bigint_bytes | uuid_bytes
-----------+--------------+------------
         4 |            8 |         16
(1 row)
```

`int` is 4 bytes, `bigint` 8, `uuid` 16. A key is duplicated in every index and in foreign keys, so size matters. `uuid` is handy for generation outside the database and when merging data; `gen_random_uuid()` gives random values, so inserts into an index on such a key are scattered over the whole tree.

## Soft deletion

Instead of `DELETE` a row is marked with `deleted_at`. The problem: email uniqueness should apply only among **non-deleted** rows. A partial unique index:

```sql
CREATE TABLE accounts (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, email text NOT NULL, deleted_at timestamptz);
CREATE UNIQUE INDEX accounts_email_active ON accounts (email) WHERE deleted_at IS NULL;
INSERT INTO accounts (email) VALUES ('ann@x.com');
```

```sql
INSERT INTO accounts (email) VALUES ('ann@x.com');
```

```text
ERROR:  duplicate key value violates unique constraint "accounts_email_active"
DETAIL:  Key (email)=(ann@x.com) already exists.
```

After marking the row deleted, a new record with the same email can be created:

```sql
UPDATE accounts SET deleted_at = now() WHERE email = 'ann@x.com';
INSERT INTO accounts (email) VALUES ('ann@x.com');
SELECT id, email, deleted_at IS NOT NULL AS deleted FROM accounts ORDER BY id;
```

```text
 id |   email   | deleted
----+-----------+---------
  1 | ann@x.com | t
  3 | ann@x.com | f
(2 rows)
```

You pay everywhere: every query must account for `deleted_at IS NULL` (conveniently via a view), and foreign keys know nothing about "soft" deletion.

## Versions over time

A product price changes; you need the price on a date. A `daterange` plus an exclusion constraint forbids overlapping periods:

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;
CREATE TABLE price_history (product_id int NOT NULL, price numeric(8,2) NOT NULL, valid daterange NOT NULL, EXCLUDE USING gist (product_id WITH =, valid WITH &&));
INSERT INTO price_history VALUES (1, 1.50, '[2026-01-01,2026-03-01)'), (1, 2.00, '[2026-03-01,)');
```

```sql
INSERT INTO price_history VALUES (1, 1.80, '[2026-02-15,2026-04-01)');
```

```text
ERROR:  conflicting key value violates exclusion constraint "price_history_product_id_valid_excl"
DETAIL:  Key (product_id, valid)=(1, [2026-02-15,2026-04-01)) conflicts with existing key (product_id, valid)=(1, [2026-01-01,2026-03-01)).
```

A "price on a date" query uses the containment operator `@>`:

```sql
SELECT price FROM price_history WHERE product_id = 1 AND valid @> DATE '2026-02-10' ;
```

```text
 price
-------
  1.50
(1 row)
```

## JSON in a relational schema

`jsonb` suits **sparse, loosely structured** attributes (characteristics of different product kinds). Regular, frequently filtered data is better in ordinary columns.

```sql
CREATE TABLE items (id int PRIMARY KEY, kind text NOT NULL, attrs jsonb NOT NULL DEFAULT '{}' CHECK (jsonb_typeof(attrs) = 'object'));
INSERT INTO items VALUES (1,'shirt','{"color":"red","size":"M"}'),(2,'shirt','{"color":"blue","size":"L"}'),(3,'book','{"pages":300,"author":"Lem"}');
CREATE INDEX items_attrs_gin ON items USING gin (attrs);
```

```sql
SELECT id, attrs->>'color' AS color, (attrs->>'pages')::int AS pages FROM items ORDER BY id;
```

```text
 id | color | pages
----+-------+-------
  1 | red   |
  2 | blue  |
  3 |       |   300
(3 rows)
```

Search by content uses a GIN index:

```sql
SELECT id FROM items WHERE attrs @> '{"color":"red"}';
```

```text
 id
----
  1
(1 row)
```

The database does not control the schema inside `jsonb`, but a `CHECK` can restrict the top-level type:

```sql
INSERT INTO items VALUES (4,'x','[1,2]');
```

```text
ERROR:  new row for relation "items" violates check constraint "items_attrs_check"
DETAIL:  Failing row contains (4, x, [1, 2]).
```

A missing key gives `NULL`, not an error:

```sql
SELECT (attrs->>'pages')::int + 1 AS p FROM items WHERE id = 1;
```

```text
 p
---

(1 row)
```

## Hierarchies

An **adjacency list** (`parent_id`) is the simplest; traversal is done by a recursive CTE ([module 07](../07-subqueries-and-cte/advanced.en.md)):

```sql
CREATE TABLE categories (id int PRIMARY KEY, parent_id int REFERENCES categories(id), name text NOT NULL);
INSERT INTO categories VALUES (1,NULL,'Electronics'),(2,1,'Phones'),(3,1,'Laptops'),(4,2,'Smartphones'),(5,NULL,'Books');
```

```sql
WITH RECURSIVE t AS (SELECT id, name, name::text AS path FROM categories WHERE parent_id IS NULL UNION ALL SELECT c.id, c.name, t.path || '/' || c.name FROM categories c JOIN t ON c.parent_id = t.id) SELECT id, path FROM t ORDER BY path;
```

```text
 id |              path
----+--------------------------------
  5 | Books
  1 | Electronics
  3 | Electronics/Laptops
  2 | Electronics/Phones
  4 | Electronics/Phones/Smartphones
(5 rows)
```

The `ltree` extension stores a path and supports subtree operators:

```sql
CREATE EXTENSION IF NOT EXISTS ltree;
SELECT 'Electronics.Phones.Smartphones'::ltree <@ 'Electronics'::ltree AS is_under, nlevel('Electronics.Phones.Smartphones') AS depth, subpath('Electronics.Phones.Smartphones', 1) AS tail;
```

```text
 is_under | depth |        tail
----------+-------+--------------------
 t        |     3 | Phones.Smartphones
(1 row)
```

Other approaches: materialized path (a path string), nested sets, a closure table (all ancestor-descendant pairs). The choice depends on whether subtree reads or node moves are more frequent.

## Lookup tables instead of enums

A lookup table with a foreign key protects values and lets you add new ones without a schema change:

```sql
CREATE TABLE order_statuses (code text PRIMARY KEY, label text NOT NULL);
INSERT INTO order_statuses VALUES ('new','New'),('paid','Paid');
CREATE TABLE tickets (id int PRIMARY KEY, status text NOT NULL REFERENCES order_statuses(code));
INSERT INTO tickets VALUES (1,'new');
```

```sql
INSERT INTO tickets VALUES (2,'shipped');
```

```text
ERROR:  insert or update on table "tickets" violates foreign key constraint "tickets_status_fkey"
DETAIL:  Key (status)=(shipped) is not present in table "order_statuses".
```

```sql
INSERT INTO order_statuses VALUES ('shipped','Shipped'); INSERT INTO tickets VALUES (2,'shipped'); SELECT * FROM tickets ORDER BY id;
```

```text
 id | status
----+---------
  1 | new
  2 | shipped
(2 rows)
```

Alternatives: `CHECK (status IN (...))` (a change needs `ALTER TABLE`) and the `ENUM` type (values can be added but not removed or renamed as easily).

## Tenant isolation

In multi-tenant systems rows of different tenants must not reference each other. A composite foreign key includes `tenant_id`:

```sql
CREATE TABLE tenants (id int PRIMARY KEY);
CREATE TABLE projects (tenant_id int NOT NULL REFERENCES tenants(id), id int NOT NULL, name text NOT NULL, PRIMARY KEY (id), UNIQUE (tenant_id, id));
CREATE TABLE tasks (id int PRIMARY KEY, tenant_id int NOT NULL, project_id int NOT NULL, title text NOT NULL, FOREIGN KEY (tenant_id, project_id) REFERENCES projects (tenant_id, id));
INSERT INTO tenants VALUES (1),(2);
INSERT INTO projects VALUES (1,100,'Alpha'),(2,200,'Beta');
INSERT INTO tasks VALUES (1,1,100,'ok');
```

```sql
INSERT INTO tasks VALUES (2, 1, 200, 'cross-tenant');
```

```text
ERROR:  insert or update on table "tasks" violates foreign key constraint "tasks_tenant_id_project_id_fkey"
DETAIL:  Key (tenant_id, project_id)=(1, 200) is not present in table "projects".
```

## Mutually exclusive columns

If a coupon is either a percentage or an amount, a constraint expresses it:

```sql
CREATE TABLE coupons (id int PRIMARY KEY, code text NOT NULL, percent int, amount numeric(8,2), CONSTRAINT one_kind CHECK (num_nonnulls(percent, amount) = 1));
INSERT INTO coupons VALUES (1,'A',10,NULL),(2,'B',NULL,5.00);
```

```sql
INSERT INTO coupons VALUES (3,'C',10,5.00);
```

```text
ERROR:  new row for relation "coupons" violates check constraint "one_kind"
DETAIL:  Failing row contains (3, C, 10, 5.00).
```

## Antipatterns

| Antipattern | Problem | Better |
|---|---|---|
| A list of values in one column (`'a,b,c'`) | cannot be indexed, no referential integrity | a junction table or deliberate array/`jsonb` |
| EAV (`entity, attribute, value`) | types are lost, queries are clumsy | ordinary columns + `jsonb` for the rare |
| Polymorphic references (`owner_type`, `owner_id`) | no foreign key | separate foreign keys or junction tables |
| `NULL` everywhere for "not applicable" | unclear semantics | separate tables or constraints |
| No foreign keys "for speed" | orphans in data | foreign keys + indexes |
| `float` for money | rounding errors | `numeric` |

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Range Types](https://www.postgresql.org/docs/17/rangetypes.html)
- [PostgreSQL: JSON Types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL: ltree](https://www.postgresql.org/docs/17/ltree.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
