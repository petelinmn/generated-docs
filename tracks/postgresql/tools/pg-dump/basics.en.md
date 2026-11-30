---
title: "pg_dump: basics"
lang: en
track: postgresql
kind: library
doc: basics
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pg_dump: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../../modules/01-postgresql-basics/basics.en.md) · **Time:** ~1 h

`pg_dump` exports one database. The overall backup picture is in [module 12](../../modules/12-backups-and-recovery/basics.en.md); here is how to work with the tool itself.

## Dump and restore

You need a `lab` database with an `items` table, as in [psql](../psql/basics.en.md).

```bash
export PGUSER=postgres PGDATABASE=lab
pg_dump -f lab.sql           # plain SQL: restore with psql
pg_dump -Fc -f lab.dump      # custom: restore with pg_restore
createdb lab_copy
pg_restore -d lab_copy lab.dump
```

## Beginner mistakes

- ❌ Restoring a custom archive with `psql` → ✅ `pg_restore`.
- ❌ Assuming a dump holds roles → ✅ `pg_dumpall --roles-only`.

## Related materials

- [Backups](../../modules/12-backups-and-recovery/overview.en.md)

## Sources

- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
