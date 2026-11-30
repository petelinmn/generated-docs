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
status: verified
updated: 2026-11-30
---

# Backups: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PostgreSQL basics](../01-postgresql-basics/basics.en.md) · **Time:** ~2 h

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

## Beginner mistakes

- ❌ Treating a replica as a backup → ✅ separate copies.
- ❌ A backup on the same disk → ✅ different storage.
- ❌ Never testing restores → ✅ regular trial restores.
- ❌ `cp` of a running server's data directory → ✅ `pg_basebackup`.

## Related materials

- [Replication](../11-replication/overview.en.md)
- [Multi-region and recovery](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [SQL Dump](https://www.postgresql.org/docs/17/backup-dump.html)
- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
