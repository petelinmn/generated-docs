---
title: "PostgreSQL basics: advanced theory"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 01-postgresql-basics
part: 1
tags: [search-path, identifiers, ddl-transactions, information-schema, pg-catalog]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# PostgreSQL basics: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [fundamentals](basics.en.md).

## Identifiers and case

An unquoted name is folded to lower case; a double-quoted name is kept literally.

```sql
CREATE TABLE public."Mixed" ("Id" int);
SELECT * FROM public.Mixed;
-- ERROR:  relation "public.mixed" does not exist
SELECT * FROM public."Mixed";   -- works
```

Names longer than 63 bytes (`max_identifier_length`) are truncated with a `NOTICE`, not an error. Practical rule: unquoted `snake_case`. Strings use single quotes, identifiers use double quotes.

## search_path

`search_path` says where unqualified names are looked up and where new objects are created (the first existing schema in the list). `"$user"` means the schema named after the current role, if there is one.

```sql
SET search_path TO app, public;                      -- until the session ends
BEGIN; SET LOCAL search_path TO app; COMMIT;         -- until the transaction ends
ALTER ROLE postgres IN DATABASE learn SET search_path TO app, public;  -- for new sessions
ALTER ROLE postgres IN DATABASE learn RESET search_path;               -- undo
```

Since PostgreSQL 15 ordinary roles have no `CREATE` privilege on schema `public` by default, but `PUBLIC` can still connect to a new database.

## Identity and sequences

An identity column is backed by a sequence. An explicit value for `GENERATED ALWAYS` is rejected:

```sql
INSERT INTO app.users (id, name) VALUES (100, 'X');
-- ERROR:  cannot insert a non-DEFAULT value into column "id"
-- HINT:  Use OVERRIDING SYSTEM VALUE to override.
INSERT INTO app.users (id, name) OVERRIDING SYSTEM VALUE VALUES (100, 'X');
```

Issued numbers are not given back on rollback, so gaps are normal:

```sql
BEGIN; INSERT INTO app.users(name) VALUES ('gone') RETURNING id;   -- 3
ROLLBACK;
INSERT INTO app.users(name) VALUES ('after') RETURNING id;         -- 4
```

## Transactions

Without `BEGIN` every statement is its own transaction (autocommit). Most DDL in PostgreSQL is transactional:

```sql
BEGIN;
CREATE TABLE app.audit_log (id int);
ROLLBACK;
SELECT to_regclass('app.audit_log') IS NULL AS gone;   -- t
```

There are exceptions: for instance `CREATE DATABASE` inside a transaction block fails with `ERROR:  CREATE DATABASE cannot run inside a transaction block`.

After an error the transaction is aborted: every following command is rejected until the block ends, and `COMMIT` performs a rollback. A savepoint lets you continue:

```sql
BEGIN;
SAVEPOINT s;
SELECT 1/0;            -- ERROR:  division by zero
ROLLBACK TO s;
SELECT 1 AS ok;        -- 1
COMMIT;
```

## Object dependencies

```sql
DROP SCHEMA app;
-- ERROR:  cannot drop schema app because other objects depend on it
-- DETAIL:  table users depends on schema app
```

`DROP ... CASCADE` removes everything that depends on the object. Run the command without `CASCADE` first and read the list, or do it inside a transaction you can roll back.

## Metadata

```sql
SELECT table_schema, table_name FROM information_schema.tables WHERE table_schema = 'app';
-- app | users
SELECT relname, relkind FROM pg_class WHERE relnamespace = 'app'::regnamespace ORDER BY 1;
-- users r | users_id_seq S | users_pkey i
```

`information_schema` holds portable views from the SQL standard; `pg_catalog` holds the complete PostgreSQL-specific information (`r` is a table, `S` a sequence, `i` an index). One `CREATE TABLE` created three objects.

## psql in scripts

By default `psql` keeps executing a file after an error and exits with code `0`. A two-line script:

```sql
SELECT 1/0;
SELECT 2 AS still_running;
```

```text
$ psql -X -f bad.sql
psql:/tmp/bad.sql:1: ERROR:  division by zero
 still_running
---------------
             2
(1 row)
$ echo $?
0
$ psql -X -v ON_ERROR_STOP=1 -f bad.sql
psql:/tmp/bad.sql:1: ERROR:  division by zero
$ echo $?
3
```

Code `3` means an error in a script with `ON_ERROR_STOP` on, so CI or a migration stops there. The `-1` flag (`--single-transaction`) wraps the whole file in one transaction: if the second command fails, the table created by the first one does not remain either. `-X` skips the personal `~/.psqlrc`, so the script behaves the same for everyone.

| Task | How |
|---|---|
| output for another program | `-At` — unaligned, no headers; `-F,` sets the separator |
| pass a value | `-v name=...` and `:'name'` in the text: `psql` escapes the quotes itself |
| run generated commands | `\gexec` — every cell of the result is executed as SQL |
| a file on the client side | `\copy` reads and writes on the client machine, `COPY` on the server |
| is the server ready | `pg_isready`: code `0` — accepting connections, `2` — no response |

`:'name'` substitutes the value as a string literal and works in text from a file or stdin, but not in `-c`:

```text
$ echo "SELECT :'name' AS name;" | psql -X -v name="O'Brien"
  name
---------
 O'Brien
(1 row)
```

`\gexec` helps when one command has to be repeated for every object:

```sql
SELECT format('ANALYZE %I.%I', schemaname, tablename) FROM pg_tables WHERE schemaname='s' ORDER BY 1 \gexec
-- ANALYZE
-- ANALYZE
```

`%I` in `format` escapes an identifier, so a table with a quoted name does not break the command.

## Best practices

- A separate database or schema and a separate role for the application; do not work as `postgres`.
- Schema-qualify names in migrations.
- Group related DDL changes into a transaction.
- Avoid quoted names without a reason.

## Frequent mistakes

- ❌ Expecting gap-free numbers → ✅ identity gives uniqueness, not continuity.
- ❌ Letting a script run on after the first error → ✅ run `psql -v ON_ERROR_STOP=1 -f file.sql`.
- ❌ Changing `search_path` and forgetting about it in a connection pool → ✅ `SET LOCAL` or a role setting.

## Related materials

- [Expert theory](expert.en.md)
- [06 · Transactions](../06-transactions/overview.en.md)

## Sources

- [PostgreSQL 17: schemas](https://www.postgresql.org/docs/17/ddl-schemas.html)
- [PostgreSQL 17: lexical structure](https://www.postgresql.org/docs/17/sql-syntax-lexical.html)
- [PostgreSQL 17: identity columns](https://www.postgresql.org/docs/17/ddl-identity-columns.html)
- [PostgreSQL 17: transactions](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL 17: psql](https://www.postgresql.org/docs/17/app-psql.html)
- [PostgreSQL 17: pg_isready](https://www.postgresql.org/docs/17/app-pg-isready.html)
