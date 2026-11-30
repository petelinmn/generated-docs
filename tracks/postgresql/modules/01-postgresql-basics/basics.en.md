---
title: "PostgreSQL basics: fundamentals"
lang: en
track: postgresql
kind: module
doc: basics
slug: 01-postgresql-basics
part: 1
tags: [postgresql, architecture, client-server, database, schema, table, psql]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# PostgreSQL basics: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** command line and Docker · **Time:** ~2 h

## Why it matters

PostgreSQL is a relational database management system: it stores data in tables, checks it against declared rules, and lets many programs work with it at once. An application never opens the database files itself — it connects to a server and sends SQL.

## Client and server

The server owns the data files, checks privileges, plans and runs queries. A client (`psql`, an application driver, a GUI tool) opens a connection, sends SQL and receives the result. By default the server listens on port 5432.

```mermaid
flowchart LR
    A[psql] -->|SQL| S[PostgreSQL server]
    B[application] -->|SQL| S
    S --> D[(data directory)]
```

## Running a local server

```bash
docker run -d --name learn-postgres \
  -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn \
  -p 127.0.0.1:5432:5432 postgres:17-alpine
docker exec -it learn-postgres psql -U postgres -d learn
```

Do not expose a server without passwords, TLS and network restrictions. The port is published on `127.0.0.1` only, so the container is not reachable from the local network. The password `learn` is for a disposable sandbox only. To stop and remove it: `docker rm -f learn-postgres` (the data goes away with the container).

All results in this module were produced on PostgreSQL 17.11.

## Cluster, database, schema, table

| Level | What it is |
|---|---|
| Database cluster | everything one server instance manages: several databases, shared roles, one data directory and one port |
| Database | an isolated set of objects; a connection is made to exactly one database |
| Schema | a namespace inside a database |
| Table | rows with named, typed columns |

"Cluster" here does not mean a group of servers.

A fresh cluster already contains `postgres` (the default database to connect to), `template1` (new databases are copied from it) and `template0` (a pristine template). The Docker image additionally created `learn` from the `POSTGRES_DB` variable.

## The first table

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

- `GENERATED ALWAYS AS IDENTITY` — the server assigns the numbers.
- `PRIMARY KEY` — the value is unique and not `NULL`.
- `RETURNING` — returns the inserted rows without a separate `SELECT`.

An unqualified name is looked up along `search_path`, which defaults to `"$user", public`. The schema `app` is not on it:

```sql
SELECT * FROM users;
-- ERROR:  relation "users" does not exist
SELECT * FROM app.users;   -- works
```

## Working in psql

| Command | Action |
|---|---|
| `\l` | list databases |
| `\c name` | connect to another database |
| `\dn` | list schemas |
| `\dt app.*` | tables of a schema |
| `\d app.users` | describe an object |
| `\conninfo` | where and as whom you are connected |
| `\i file.sql` | run a file |
| `\x` | expanded output |
| `\?`, `\h SELECT` | help on psql and on SQL |
| `\q` | quit |

An SQL command is sent once `;` is seen. If the prompt changes from `learn=#` to `learn-#`, `psql` is waiting for the rest. Backslash meta-commands are handled by `psql` itself, need no semicolon and do not work from application code.

## Groups of SQL commands

| Group | Commands |
|---|---|
| Data definition (DDL) | `CREATE`, `ALTER`, `DROP`, `TRUNCATE` |
| Data manipulation (DML) | `INSERT`, `UPDATE`, `DELETE`, `MERGE` |
| Queries | `SELECT`, `TABLE`, `VALUES` |
| Transactions | `BEGIN`, `COMMIT`, `ROLLBACK`, `SAVEPOINT` |
| Privileges | `GRANT`, `REVOKE` |

## Common beginner mistakes

- ❌ Treating a database and a schema as the same thing → ✅ a database contains schemas.
- ❌ Forgetting `;` and waiting for output → ✅ finish the command.
- ❌ Expecting a query in one database to see a table in another → ✅ connect to the right database, or keep the data in separate schemas of one database.
- ❌ Keeping data you need in a container without a volume → ✅ attach a volume.

## Related materials

- [Advanced theory](advanced.en.md)
- Next module: [02 · SQL queries](../02-sql-queries/overview.en.md)

## Sources

- [PostgreSQL 17: architectural fundamentals](https://www.postgresql.org/docs/17/tutorial-arch.html)
- [PostgreSQL 17: managing databases](https://www.postgresql.org/docs/17/managing-databases.html)
- [PostgreSQL 17: psql](https://www.postgresql.org/docs/17/app-psql.html)
