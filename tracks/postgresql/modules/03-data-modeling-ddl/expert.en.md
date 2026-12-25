---
title: "Schema design and DDL: expert theory"
lang: en
track: postgresql
kind: module
doc: expert
slug: 03-data-modeling-ddl
part: 1
tags: [foreign-key, constraints, dependencies, catalog, migrations]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Schema design and DDL: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [advanced theory](advanced.en.md).

## Under the hood

Tables, columns and constraints are rows of system catalogs (`pg_class`, `pg_attribute`, `pg_constraint`). `UNIQUE`, `PRIMARY KEY` and `EXCLUDE` are implemented with indexes; foreign keys with internal triggers.

```sql
SELECT conname, contype, confdeltype FROM pg_constraint
WHERE conrelid = 'order_items'::regclass ORDER BY 1;
```

```text
 order_items_order_id_fkey   | f | c
 order_items_pkey            | p |
 order_items_product_id_fkey | f | a
 order_items_quantity_check  | c |
```

`f` is a foreign key, `p` a primary key, `c` a check; action `c` is cascade, `a` no action.

Adding a column with a non-volatile default does not rewrite the table: the value is kept in the catalog.

```sql
ALTER TABLE products ADD COLUMN active boolean NOT NULL DEFAULT true;
SELECT atthasmissing FROM pg_attribute
WHERE attrelid = 'products'::regclass AND attname = 'active';   -- t
```

A volatile default such as `clock_timestamp()` requires a rewrite.

## Locks and rewrites in ALTER TABLE

The lock level taken by a command is visible in `pg_locks` while the transaction is open:

```sql
BEGIN;
ALTER TABLE t ADD COLUMN note text;
SELECT mode FROM pg_locks WHERE relation = 't'::regclass AND pid = pg_backend_pid();
ROLLBACK;
```

| Command | Mode | Reads | Writes |
|---|---|---|---|
| `ADD COLUMN` | `AccessExclusiveLock` | wait | wait |
| `ADD CONSTRAINT ... CHECK ... NOT VALID` | `AccessExclusiveLock` | wait | wait |
| `VALIDATE CONSTRAINT` | `ShareUpdateExclusiveLock` | proceed | proceed |
| `CREATE INDEX` | `ShareLock` | proceed | wait |

The first two commands take the strictest mode but hold it briefly: they do not read the rows. The danger is not the duration of the work but waiting for the lock and the queue behind it.

The second part of the cost is a table rewrite. It shows as a change of the file:

```sql
SELECT pg_relation_filenode('t');                 -- 16433
ALTER TABLE t ALTER COLUMN code TYPE varchar(20);  -- was varchar(10)
SELECT pg_relation_filenode('t');                 -- 16433
ALTER TABLE t ALTER COLUMN id TYPE bigint;        -- was int
SELECT pg_relation_filenode('t');                 -- 16447
```

Increasing the length of a `varchar` changes only the catalog, while `int` → `bigint` rewrites the table and all its indexes under `AccessExclusiveLock`. That is why the type of a growing key is chosen in advance.

## Reference

| Feature | Syntax |
|---|---|
| Composite key | `PRIMARY KEY (a, b)`, `FOREIGN KEY (a, b) REFERENCES t` |
| Treat `NULL`s as equal for uniqueness | `UNIQUE NULLS NOT DISTINCT` |
| Forbid overlaps | `EXCLUDE USING gist (col WITH &&)` |
| Deferred check | `DEFERRABLE INITIALLY DEFERRED` |
| Check later | `NOT VALID`, then `VALIDATE CONSTRAINT` (for `CHECK` and foreign keys) |
| Copy a structure | `CREATE TABLE t (LIKE s INCLUDING ALL)` |
| Idempotence | `IF NOT EXISTS`, `IF EXISTS` |
| Comment | `COMMENT ON TABLE t IS '...'` |

`UNIQUE`, `PRIMARY KEY`, `EXCLUDE` and foreign keys can be deferred; `CHECK` and `NOT NULL` are checked immediately.

### Deferred foreign key

A child row may be inserted before its parent within one transaction:

```sql
CREATE TABLE tree (id int PRIMARY KEY, parent int REFERENCES tree DEFERRABLE INITIALLY DEFERRED);
BEGIN;
INSERT INTO tree VALUES (2, 1);
INSERT INTO tree VALUES (1, NULL);
COMMIT;                                    -- OK
BEGIN;
INSERT INTO tree VALUES (3, 42);           -- succeeds
COMMIT;
-- ERROR:  insert or update on table "tree" violates foreign key constraint "tree_parent_fkey"
```

### Other kinds of tables and columns

| Syntax | Meaning |
|---|---|
| `CREATE TEMP TABLE` | visible to its session only and dropped with it |
| `CREATE UNLOGGED TABLE` | no WAL: faster, but emptied after a crash |
| `serial`, `bigserial` | the older auto-numbering; prefer identity |
| `ALTER COLUMN c TYPE t` | change the type |
| `ALTER COLUMN c SET DEFAULT v`, `DROP DEFAULT` | default value |
| `ALTER COLUMN c SET NOT NULL`, `DROP NOT NULL` | mandatory flag |
| `RENAME COLUMN a TO b`, `RENAME TO t` | renaming |

`serial` does not stop a manual number, and a later automatic insert may collide with it:

```sql
CREATE TABLE old_s (id serial PRIMARY KEY);
INSERT INTO old_s VALUES (1);
INSERT INTO old_s DEFAULT VALUES;
-- ERROR:  duplicate key value violates unique constraint "old_s_pkey"
```

`CHECK` sees only the row being checked: rules that depend on other rows or external services do not belong there.

### Exclusion constraint

```sql
CREATE TABLE room_booking (during tsrange, EXCLUDE USING gist (during WITH &&));
INSERT INTO room_booking VALUES ('[2026-01-01 10:00,2026-01-01 11:00)');
INSERT INTO room_booking VALUES ('[2026-01-01 10:30,2026-01-01 12:00)');
-- ERROR:  conflicting key value violates exclusion constraint "room_booking_during_excl"
```

Adding equality on an ordinary column (`room WITH =`) requires the `btree_gist` extension; without it:
`ERROR:  data type integer has no default operator class for access method "gist"`.

## Gotchas

### CHECK lets NULL through

```sql
CREATE TABLE chk (x int CHECK (x > 0));
INSERT INTO chk VALUES (NULL);        -- INSERT 0 1
```

### UNIQUE allows several NULLs

```sql
CREATE TABLE u (x int UNIQUE);
INSERT INTO u VALUES (NULL), (NULL);  -- INSERT 0 2
```

### A composite foreign key with one NULL is not checked

```sql
CREATE TABLE pk (a int, b int, PRIMARY KEY (a, b));
CREATE TABLE fk (a int, b int, FOREIGN KEY (a, b) REFERENCES pk);
INSERT INTO fk VALUES (1, NULL);      -- INSERT 0 1, although pk has no a = 1
```

This is the default `MATCH SIMPLE`. Use `NOT NULL` or `MATCH FULL`.

### A cast truncates, an insert refuses

```sql
SELECT 'abcdef'::varchar(3);          -- abc
CREATE TABLE s (v varchar(3));
INSERT INTO s VALUES ('abcd');        -- ERROR:  value too long for type character varying(3)
```

### numeric rounds and overflows

```sql
SELECT 10.005::numeric(12,2);         -- 10.01
SELECT 1234.5::numeric(5,2);          -- ERROR:  numeric field overflow
```

### timestamp drops the offset

```sql
SET timezone = 'UTC';
SELECT '2026-01-01 12:00+03'::timestamptz, '2026-01-01 12:00+03'::timestamp;
-- 2026-01-01 09:00:00+00 | 2026-01-01 12:00:00
```

`timestamptz` stores an instant (not the zone itself) and shows it in the session zone; `timestamp` silently ignores the offset.

### NOT VALID applies to any update of an old row

```sql
-- products holds a row with price = 10
ALTER TABLE products ADD CONSTRAINT price_low CHECK (price < 5) NOT VALID;
UPDATE products SET sku = 'A2' WHERE id = 1;
-- ERROR:  new row for relation "products" violates check constraint "price_low"
```

The price did not change, but the new row version is checked as a whole.

### A view holds on to a column

```sql
CREATE VIEW vo AS SELECT id, email FROM customers;
ALTER TABLE customers ALTER COLUMN email TYPE varchar(200);
-- ERROR:  cannot alter type of a column used by a view or rule
```

## Trade-offs and alternatives

| Choice | Pro | Con |
|---|---|---|
| surrogate key | stable, compact | needs a separate `UNIQUE` on the business key |
| natural key | meaningful | a change spreads through references |
| `bigint` identity | small and ordered | server-issued, guessable |
| `uuid` | generated anywhere | larger; random values hurt index locality |
| `jsonb` for attributes | flexible | constraints and references are harder to express |

## Interview questions

**1. `UNIQUE` versus `PRIMARY KEY`?**

<details><summary>Answer</summary>

One primary key per table and no `NULL`; there can be several `UNIQUE`, which allow many `NULL`s by default.

</details>

**2. Is an index created for a foreign key?**

<details><summary>Answer</summary>

No, only the referenced side has one (it is already a `PRIMARY KEY` or `UNIQUE`).

</details>

**3. What may a foreign key reference?**

<details><summary>Answer</summary>

Columns of a primary key or unique constraint (or a suitable unique index).

</details>

**4. Trick: does `NULL` pass `CHECK (x > 0)`?**

<details><summary>Answer</summary>

Yes: only false is a violation.

</details>

**5. `RESTRICT` versus `NO ACTION`?**

<details><summary>Answer</summary>

`NO ACTION` can be deferred to the end of the transaction, `RESTRICT` cannot.

</details>

**6. How do you add a constraint to a large table without a long lock?**

<details><summary>Answer</summary>

`ADD CONSTRAINT ... NOT VALID`, then `VALIDATE CONSTRAINT`.

</details>

**7. How do you remove an enum value?**

<details><summary>Answer</summary>

Not directly: create a new type and convert the columns.

</details>

**8. What does `timestamptz` store?**

<details><summary>Answer</summary>

An instant in UTC; the original zone is not kept.

</details>

**9. How do you forbid overlapping bookings?**

<details><summary>Answer</summary>

An exclusion constraint on a range with `&&`; with a room number, add `btree_gist`. A check in code does not survive concurrency.

</details>

**10. Trick: does adding a column with `DEFAULT` always rewrite the table?**

<details><summary>Answer</summary>

No, only for a volatile default.

</details>

**11. Why set `lock_timeout` in a migration?**

<details><summary>Answer</summary>

So that an `ALTER` waiting for its lock does not stall the queue behind it.

</details>

## Code review checklist

- Every domain rule is expressed by a constraint, not only by a check in the application.
- Foreign keys are indexed where they are used in joins or parent deletes.
- `ON DELETE CASCADE` is set only on rows that make no sense without the parent.
- A migration sets `lock_timeout`, and constraints on large tables are added with `NOT VALID`.
- There is no type change that rewrites a large table without a plan.
- Indexes on live tables are built `CONCURRENTLY`, and `indisvalid` is checked afterwards.

## Related materials

- [Quiz](quiz.en.md) and [exercises](exercises.en.md)
- [06 · Transactions](../06-transactions/overview.en.md)

## Sources

- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: CREATE TABLE](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL 17: date/time types](https://www.postgresql.org/docs/17/datatype-datetime.html)
- [PostgreSQL 17: btree_gist](https://www.postgresql.org/docs/17/btree-gist.html)
- [PostgreSQL 17: explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
