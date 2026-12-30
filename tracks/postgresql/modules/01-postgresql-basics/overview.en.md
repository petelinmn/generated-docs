---
title: "PostgreSQL basics"
lang: en
track: postgresql
kind: module
doc: overview
slug: 01-postgresql-basics
part: 1
levels: [1, 2, 3, 4]
tags: [postgresql, architecture, client-server, database, schema, table, psql]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# PostgreSQL basics

🌐 [Русский](overview.ru.md) · **English**

## In short

PostgreSQL is a relational database with a client/server model. Programs connect to the server and send SQL; the server checks privileges, plans queries, and reads and changes data. One server instance manages a cluster of several databases; inside a database objects are arranged in schemas. This module covers the layout and the first steps: start a server, connect, create a table and understand where it ended up.

## Key ideas

- **Client and server are separate.** `psql` and drivers only send SQL and receive results.
- **Cluster, database, schema, table** are four levels. A connection is made to exactly one database.
- **Unqualified names are looked up along `search_path`**, `"$user", public` by default.
- **Unquoted names are folded to lower case**, so `snake_case` is convenient.
- **Most DDL is transactional**: creating a table can be rolled back.
- **An error aborts the whole transaction** unless a savepoint was set.
- **Each connection is a separate process**, so applications use a pool.

## Minimal example

```sql
CREATE SCHEMA app;
CREATE TABLE app.users (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
INSERT INTO app.users (name) VALUES ('Ada'), ('Linus') RETURNING *;
```

```text
 id | name
----+-------
  1 | Ada
  2 | Linus
(2 rows)
```

## When to use

- ✅ Several clients need shared access to data with transactions and constraints.
- ✅ You need SQL queries over related tables.
- ❌ An embedded single-user application without a server is simpler with SQLite.
- ❌ Do not expose the server port without configured passwords, TLS and network restrictions.

## Material levels

| Level | Contents |
|---|---|
| [1. Fundamentals](basics.en.md) | sandbox, cluster/database/schema, first table, psql |
| [2. Advanced theory](advanced.en.md) | identifiers, search_path, identity, transactional DDL, metadata |
| [3. Expert theory](expert.en.md) | processes and WAL, settings, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 01-postgresql-basics level 5` |
| 6. Tests | not created yet — `/learn postgresql 01-postgresql-basics level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: none.
- Next: [02 · SQL queries](../02-sql-queries/overview.en.md).
- Related track: [Python](../../../python/overview.en.md).
- [PostgreSQL replication](../11-replication/overview.en.md)
- [PostgreSQL backups](../12-backups-and-recovery/overview.en.md)
- [PostgreSQL security](../13-security/overview.en.md)
- [psql](../../tools/psql/overview.en.md)
- [pgAdmin](../../tools/pgadmin/overview.en.md)
- [SQL Server basics](../../../mssql/modules/01-mssql-basics/overview.en.md)
- A columnar alternative for analytics: [ClickHouse basics](../../../clickhouse/modules/01-clickhouse-basics/overview.en.md)
- [Oracle: architecture](../../../oracle/modules/01-architecture/overview.en.md)

## Sources

- [PostgreSQL 17: what is PostgreSQL](https://www.postgresql.org/docs/17/intro-whatis.html)
- [PostgreSQL 17: architectural fundamentals](https://www.postgresql.org/docs/17/tutorial-arch.html)
- [PostgreSQL 17: schemas](https://www.postgresql.org/docs/17/ddl-schemas.html)
