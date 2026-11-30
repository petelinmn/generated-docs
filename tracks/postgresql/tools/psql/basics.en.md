---
title: "psql: basics"
lang: en
track: postgresql
kind: library
doc: basics
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psql: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../../modules/01-postgresql-basics/basics.en.md) · **Time:** ~1 h

`psql` is the PostgreSQL console client, for interactive work and scripts.

## Connecting and first commands

Inside the container set `export PGUSER=postgres PGDATABASE=lab`, create the database with `createdb -U postgres lab` and a table:

```bash
psql -c "create table items(id int primary key, name text); insert into items values (1,'pen'),(2,'ink')"
psql -c "select * from items order by id"
```

```text
 id | name
----+------
  1 | pen
  2 | ink
(2 rows)
```

## Meta-commands

Backslash commands are run by `psql` itself, not the server:

| Command | Does |
|---|---|
| `\l`, `\c db` | databases, connect |
| `\dt`, `\d table` | tables, describe |
| `\x` | expanded output |
| `\timing` | execution time |
| `\conninfo` | where you are connected |
| `\?`, `\h SELECT` | help on psql and on SQL |
| `\q` | quit |

## Beginner mistakes

- ❌ Forgetting `;` and waiting for a result → ✅ a `-#` prompt means the command is unfinished.
- ❌ Using `\d` in an application → ✅ it exists only in `psql`.

## Related materials

- [PostgreSQL basics](../../modules/01-postgresql-basics/overview.en.md)

## Sources

- [psql](https://www.postgresql.org/docs/17/app-psql.html)
