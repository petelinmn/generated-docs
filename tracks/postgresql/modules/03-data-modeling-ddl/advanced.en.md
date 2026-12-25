---
title: "Schema design and DDL: advanced theory"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 03-data-modeling-ddl
part: 1
tags: [normalization, enum, generated-column, migrations, on-delete]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Schema design and DDL: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [fundamentals](basics.en.md) and its tables.

## Normalization

| Form | Requirement | Violation |
|---|---|---|
| 1NF | one value per cell | `phones = '1,2,3'` |
| 2NF | a non-key column depends on the whole composite key | product title in `order_items` |
| 3NF | no dependency through a non-key column | customer email in `orders` |

Denormalize deliberately. The price at order time in `order_items` is not a duplicate but a separate historical fact.

## Foreign key actions

| `ON DELETE` / `ON UPDATE` | Effect on child rows |
|---|---|
| `NO ACTION` (default) | error; the check can be deferred |
| `RESTRICT` | error immediately |
| `CASCADE` | deleted or updated |
| `SET NULL` | the reference becomes `NULL` |
| `SET DEFAULT` | the reference gets its default |

```sql
DELETE FROM customers WHERE id = 1;
-- ERROR:  update or delete on table "customers" violates foreign key constraint "orders_customer_id_fkey" on table "orders"
DELETE FROM orders WHERE id = 1;          -- items are removed by cascade
SELECT count(*) FROM order_items;         -- 0
```

## No indexes are created for foreign keys

`PRIMARY KEY` and `UNIQUE` create an index themselves, `REFERENCES` does not. After creating the four tables `orders` has only `orders_pkey`, nothing on `customer_id`. Without it, joins and parent deletes may scan the whole child table.

```sql
CREATE INDEX ON orders (customer_id);
```

## Generated columns

```sql
CREATE TABLE invoices (
    net   numeric(12,2) NOT NULL,
    tax   numeric(12,2) NOT NULL,
    total numeric(12,2) GENERATED ALWAYS AS (net + tax) STORED);
INSERT INTO invoices (net, tax) VALUES (10, 2) RETURNING *;   -- 10.00 | 2.00 | 12.00
INSERT INTO invoices VALUES (1, 1, 5);
-- ERROR:  cannot insert a non-DEFAULT value into column "total"
```

PostgreSQL 17 supports `STORED` only: `VIRTUAL` is a syntax error. The expression may reference only columns of the same row and immutable functions.

## Enum, domain or lookup table

```sql
CREATE TYPE status AS ENUM ('new','paid');
ALTER TYPE status ADD VALUE 'canceled' AFTER 'paid';
ALTER TYPE status RENAME VALUE 'new' TO 'created';
ALTER TYPE status DROP VALUE 'paid';
-- ERROR:  dropping an enum value is not implemented

CREATE DOMAIN email_address AS text CHECK (VALUE LIKE '%@%');
```

| Option | When |
|---|---|
| enum | the set hardly changes |
| `CHECK (col IN (...))` | a simple list in one table |
| lookup table | values are added and removed, have attributes |
| domain | one rule for many columns |

## Safe migrations

`ALTER TABLE` takes a lock, often the strictest one (`ACCESS EXCLUSIVE`), and while it waits, other queries queue behind it. So migrations set `SET lock_timeout = '2s'`.

Follow "expand, migrate, contract": add the new shape, make the application write both, backfill in batches, switch reads, drop the old shape in a later release.

Add a constraint to a large table in two steps:

```sql
ALTER TABLE products ADD CONSTRAINT price_max CHECK (price < 1000000) NOT VALID;
ALTER TABLE products VALIDATE CONSTRAINT price_max;
```

The first step does not check existing rows and is quick; the second checks them under a weaker lock.

## Uniqueness among live rows only

With soft delete a row is not removed but marked with a date in `deleted_at`. A plain `UNIQUE (email)` then blocks registering again. A **partial unique index** checks only the rows that match its `WHERE`, and an expression index also makes the comparison case-insensitive:

```sql
CREATE UNIQUE INDEX users_email_live ON users (lower(email)) WHERE deleted_at IS NULL;

INSERT INTO users (email) VALUES ('ada@example.com');
INSERT INTO users (email) VALUES ('ADA@example.com');
-- ERROR:  duplicate key value violates unique constraint "users_email_live"
-- DETAIL:  Key (lower(email))=(ada@example.com) already exists.
UPDATE users SET deleted_at = now();
INSERT INTO users (email) VALUES ('ADA@example.com');   -- INSERT 0 1
```

Such a rule cannot be written as a table constraint (`UNIQUE` in `CREATE TABLE`), only as an index. A foreign key cannot reference such an index.

## An index without stopping writes

A plain `CREATE INDEX` blocks writes to the table while it builds. `CREATE INDEX CONCURRENTLY` does not block writes, but takes longer, cannot run inside a transaction and leaves an invalid index behind when it fails:

```sql
CREATE UNIQUE INDEX CONCURRENTLY t_id ON t (id);   -- id has duplicates
-- ERROR:  could not create unique index "t_id"
-- DETAIL:  Key (id)=(1) is duplicated.
SELECT indexrelid::regclass, indisvalid FROM pg_index WHERE indrelid = 't'::regclass;
-- t_id | f
DROP INDEX t_id;
```

Such an index is not used by queries but is still updated on writes, so it is dropped and built again. A migration repeated with `IF NOT EXISTS` sees the existing name and skips the build.

## Frequent mistakes

- ❌ `CASCADE` everywhere → ✅ only where child rows are meaningless without the parent.
- ❌ No index on a foreign key → ✅ create one if you join on it or delete parents.
- ❌ `DROP ... CASCADE` to "make the error go away" → ✅ read the dependency list.

## Related materials

- [Expert theory](expert.en.md)
- [05 · Indexes](../05-indexes/overview.en.md)

## Sources

- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: generated columns](https://www.postgresql.org/docs/17/ddl-generated-columns.html)
- [PostgreSQL 17: enumerated types](https://www.postgresql.org/docs/17/datatype-enum.html)
- [PostgreSQL 17: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL 17: partial indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL 17: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
