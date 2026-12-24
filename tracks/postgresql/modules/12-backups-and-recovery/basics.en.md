---
title: "Backups: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Backups: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PostgreSQL basics](../01-postgresql-basics/basics.en.md) · **Time:** ~2 h

## What this module is about

A [replica](../11-replication/basics.en.md) carries a mistaken `DELETE` over to a second server so only separate copies of data protect against human mistakes. The module is about logical backups: how to take a copy of one database, check its content and restore it as a whole or by one table. By the end the reader can:

- create a dump in the text and custom formats (`pg_dump`);
- restore a dump (`psql`, `pg_restore`) and read the table of contents of a dump;
- restore one table after a mistaken deletion;
- explain what does not get into a dump (roles) and how a dump differs from a physical copy.

## The model: a photograph and an insurance policy

A **backup** is a set of data from which information can be restored on another server or after a failure. A **logical copy** describes a database as objects and data: `CREATE TABLE` commands and rows for `COPY`. A **physical copy** repeats the cluster files. An analogy: a logical copy is a blueprint of a building with a description of the furnishing, from which the building can be built anew even in another city; a physical one is a cast of the building itself. A copy from which no one has ever restored is only an assumption.

```mermaid
flowchart LR
  DB[(shop12)] -->|pg_dump| SQL["plain .sql: psql"]
  DB -->|"pg_dump -Fc"| CUS["custom .dump: pg_restore"]
  SQL --> NEW[(new database)]
  CUS --> NEW
  CUS -->|"--table=orders"| ONE[one table back]
```

## Why it matters

Disks fail, a migration drops the wrong thing, an application corrupts data. A [replica](../11-replication/basics.en.md) repeats the mistake, while a backup lets you go back. A backup you have never restored from is a guess.

| Kind | Tool | What it copies | Restore |
|---|---|---|---|
| Logical | `pg_dump` | one database as objects and data | selective, into another version |
| Physical | `pg_basebackup` | the whole cluster as files | whole, same major version |
| Continuous | physical + WAL archive | the cluster and all changes | to any point in time |

## The first dump

Inside the container (`docker exec -it learn-postgres sh`):

```bash
createdb -U postgres shop
psql -U postgres -d shop -c "CREATE TABLE c (id int PRIMARY KEY, name text);
  CREATE TABLE o (id int PRIMARY KEY, c int REFERENCES c);
  INSERT INTO c VALUES (1,'a'),(2,'b'); INSERT INTO o VALUES (1,1)"

pg_dump -U postgres -d shop -f /tmp/shop.sql        # plain SQL
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump   # custom format

createdb -U postgres restored
pg_restore -U postgres -d restored /tmp/shop.dump
psql -U postgres -d restored -c "SELECT count(*) FROM c"
```

```text
 count
-------
     2
```

Plain SQL is restored with `psql`, other formats with `pg_restore`:

```bash
createdb -U postgres restored_sql
psql -U postgres -d restored_sql -X -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop.sql
```

`ON_ERROR_STOP` stops at the first error, `--single-transaction` leaves no half result.

A dump is a consistent snapshot taken at start: it does not block reads or writes, but it does get in the way of operations that need an exclusive lock, such as many forms of `ALTER TABLE`.

## What a dump leaves out

`pg_dump` copies **one database**. Roles and tablespaces are cluster-wide:

```bash
pg_dumpall -U postgres --globals-only -f /tmp/globals.sql
```

That file contains password hashes, so keep it as a secret. A dump has no planner statistics: run `ANALYZE` after restoring.

## A scenario: a dump, a restore and a lost table

The script works in a PostgreSQL container (in the example `learn-pgrw`; substitute the name of your own container with PostgreSQL 17, the user `postgres`). It creates a database `shop12` with two related tables, takes a dump in two formats, reads the table of contents, restores into a new database, tries to restore plain SQL over a ready schema, then wipes the orders and returns them from the dump and checks that roles are not part of the dump. The results were obtained on PostgreSQL 17.12:

`dump.sh`:

```bash
#!/usr/bin/env bash
# Logical backup and restore inside a throwaway PostgreSQL container.
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
C=learn-pgrw
x() { docker exec "$C" "$@"; }
P="psql -U postgres -X"
x dropdb -U postgres --if-exists shop12 >/dev/null 2>&1; x dropdb -U postgres --if-exists restored12 >/dev/null 2>&1

x createdb -U postgres shop12
x $P -d shop12 -c "CREATE TABLE customers (id int PRIMARY KEY, name text);
                   CREATE TABLE orders (id int PRIMARY KEY, customer_id int REFERENCES customers);
                   INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
                   INSERT INTO orders VALUES (1,1),(2,2)"

echo "--- two formats"
x pg_dump -U postgres -d shop12 -f /tmp/shop12.sql
x pg_dump -U postgres -Fc -d shop12 -f /tmp/shop12.dump
echo "COPY blocks in the plain file:"; x grep -c '^COPY' /tmp/shop12.sql

echo "--- table of contents of the custom format"
x pg_restore -l /tmp/shop12.dump | grep -E 'TABLE|CONSTRAINT' | sed 's/^[0-9]*; [0-9]* [0-9]* //'

echo "--- restore into a new database"
x createdb -U postgres restored12
x pg_restore -U postgres -d restored12 /tmp/shop12.dump
x $P -d restored12 -c "SELECT count(*) AS customers FROM customers" -c "SELECT count(*) AS orders FROM orders"

echo "--- plain SQL: restore into a database that already has the objects"
x $P -d restored12 -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop12.sql 2>&1 | grep -E 'ERROR|already'

echo "--- a mistake, then recovery of one table"
x $P -d shop12 -c "DELETE FROM orders"
x $P -d shop12 -c "SELECT count(*) AS orders FROM orders"
x pg_restore -U postgres -d shop12 --data-only --table=orders --disable-triggers /tmp/shop12.dump
x $P -d shop12 -c "SELECT count(*) AS orders FROM orders"

echo "--- roles are not in the dump"
x $P -c "CREATE ROLE shopper12 LOGIN"
x pg_dumpall -U postgres --globals-only | grep -c 'shopper12'
x $P -c "DROP ROLE shopper12"

x dropdb -U postgres shop12; x dropdb -U postgres restored12
x rm -f /tmp/shop12.sql /tmp/shop12.dump
```

```text
CREATE TABLE
CREATE TABLE
INSERT 0 3
INSERT 0 2
--- two formats
COPY blocks in the plain file:
2
--- table of contents of the custom format
TABLE public customers postgres
TABLE public orders postgres
TABLE DATA public customers postgres
TABLE DATA public orders postgres
CONSTRAINT public customers customers_pkey postgres
CONSTRAINT public orders orders_pkey postgres
FK CONSTRAINT public orders orders_customer_id_fkey postgres
--- restore into a new database
 customers 
-----------
         3
(1 row)

 orders 
--------
      2
(1 row)

--- plain SQL: restore into a database that already has the objects
psql:/tmp/shop12.sql:33: ERROR:  relation "customers" already exists
--- a mistake, then recovery of one table
DELETE 2
 orders 
--------
      0
(1 row)

 orders 
--------
      2
(1 row)

--- roles are not in the dump
CREATE ROLE
2
DROP ROLE
```

### Walkthrough

- The plain SQL file has two `COPY` blocks — one per table; the custom format holds the same objects and `pg_restore -l` prints the table of contents: tables, data (`TABLE DATA`), constraints and the foreign key. The contents let you choose what to restore.
- In the new database `restored12` there were 3 customers and 2 orders: a full restore works.
- Reapplying plain SQL to a database with a ready schema stopped at the first error `relation "customers" already exists`: `ON_ERROR_STOP` and `--single-transaction` left nothing half done.
- After `DELETE FROM orders` there were 0 orders; `pg_restore --data-only --table=orders --disable-triggers` returned 2. The key `--disable-triggers` turns off foreign key checks during the load and requires superuser rights.
- `pg_dumpall --globals-only` found the role `shopper12` (two lines in the file: creation and parameters) although it is not part of the database dump.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a copy of one database, moving to another version | `pg_dump` | a physical copy: only the same major version |
| choosing a table when restoring | custom format + `pg_restore --table` | a plain SQL file |
| a copy of the whole cluster, large volumes | `pg_basebackup` + WAL archive | a dump: slow to restore |
| going back to a moment before a mistake | a physical copy + WAL archive (point-in-time recovery) | a dump alone: it is as of the start |
| roles and tablespaces | `pg_dumpall --globals-only` | `pg_dump` of one database |

Comparison with analogues: schema and data are versioned with migrations ([EF Core](../../../entity-framework-core/overview.en.md)) but migrations do not replace a copy of the data. Keeping copies and a disaster recovery plan are the subject of [system design](../../../system-design/modules/16-multi-region-and-dr/overview.en.md).

## Try it yourself

1. Run `pg_restore` of the same dump twice into one database. How many errors and what exit code?
2. Repeat the restore with the keys `--clean --if-exists`. What changes?
3. Why is it useful to run `ANALYZE` after restoring a dump?

<details>
<summary>Answers</summary>

1. Three errors (the table already exists, a duplicate key at `COPY`, a second primary key), the total `errors ignored on restore: 3` and exit code 1 (checked by running).
2. Objects are dropped before creation and the restore passes without errors (code 0, the same rows in the table).
3. Planner statistics are not in a dump and until autoanalyze collects them plans are built from inaccurate estimates (see [module 09](../09-performance-explain/basics.en.md)).

</details>

## Beginner mistakes

- ❌ Treating a replica as a backup → ✅ separate copies.
- ❌ A backup on the same disk → ✅ different storage.
- ❌ Never testing restores → ✅ regular trial restores.
- ❌ `cp` of a running server's data directory → ✅ `pg_basebackup`.

## Summary

- A logical copy (`pg_dump`) is a snapshot of one database as of the start; a physical one (`pg_basebackup`) copies the whole cluster.
- Plain SQL is restored by `psql`, other formats by `pg_restore`; the custom format lets you choose objects.
- `ON_ERROR_STOP` and `--single-transaction` do not leave a half restored database.
- Roles and tablespaces are in `pg_dumpall --globals-only` and not in a database dump; the file with password hashes is kept as a secret.
- A copy from which a restore was not checked is an assumption: a test restore must be done regularly.

**Next:** who may do what in a database — roles, privileges and connection protection in [module 13](../13-security/basics.en.md).

## Related materials

- [Replication](../11-replication/overview.en.md)
- [Multi-region and recovery](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [SQL Dump](https://www.postgresql.org/docs/17/backup-dump.html)
- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
