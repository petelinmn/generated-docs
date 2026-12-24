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
status: draft
updated: 2026-11-30
---

# PostgreSQL basics: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** command line and Docker · **Time:** ~2 h

## What this module is about

The through domain of the track is an online shop: customers, orders and products. The module answers the questions with which any work with a relational database begins: how a program gets data, where a table is stored and how to find it. By the end of the module the reader can:

- explain how a client and a server exchange SQL commands;
- start a local server in a container and connect to it with `psql`;
- distinguish a cluster, a database, a schema and a table;
- create a schema and a table of the shop, insert rows and explain the error `relation does not exist`.

Working with containers is described in the [Docker track](../../../docker/overview.en.md); knowledge of SQL is not required.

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

## The model: the address of an object — database, schema, table

A PostgreSQL server resembles a building with separate halls. A **cluster** is the whole building: one server process, one port and one data directory. A **database** is a hall: a connection is opened to exactly one database. A **schema** is a shelf inside a hall with its own folders (tables). A **table** is a folder with rows of one kind. The full name of a table is `schema.table` (`shop.customers`); a short name is looked up by the server along the list of schemas `search_path`. **`psql`** is a console client that sends SQL and prints the answer.

```mermaid
flowchart TD
  C[cluster: one server, port 5432] --> DB1[database learn]
  C --> DB2[database postgres]
  DB1 --> S1[schema shop]
  DB1 --> S2[schema public]
  S1 --> T[table shop.customers]
```

## A scenario: the schema and the customers table of the shop

The script creates the schema `shop` and the table `shop.customers`, inserts two customers and shows how the short name `customers` is not found until the schema is added to `search_path`. The command `psql -a` prints the executed commands together with the answers. `SET client_min_messages` hides service notices; the results were obtained on PostgreSQL 17.12 in a `postgres:17-alpine` container:

`shop.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS shop CASCADE;
CREATE SCHEMA shop;
CREATE TABLE shop.customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
INSERT INTO shop.customers (name) VALUES ('Ada'), ('Linus') RETURNING *;
SELECT * FROM customers;
SELECT * FROM shop.customers;
SHOW search_path;
SET search_path = shop, public;
SELECT count(*) FROM customers;
\dt shop.*
\d shop.customers
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS shop CASCADE;
DROP SCHEMA
CREATE SCHEMA shop;
CREATE SCHEMA
CREATE TABLE shop.customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
CREATE TABLE
INSERT INTO shop.customers (name) VALUES ('Ada'), ('Linus') RETURNING *;
 id | name  
----+-------
  1 | Ada
  2 | Linus
(2 rows)

INSERT 0 2
SELECT * FROM customers;
ERROR:  relation "customers" does not exist
LINE 1: SELECT * FROM customers;
                      ^
SELECT * FROM shop.customers;
 id | name  
----+-------
  1 | Ada
  2 | Linus
(2 rows)

SHOW search_path;
   search_path   
-----------------
 "$user", public
(1 row)

SET search_path = shop, public;
SET
SELECT count(*) FROM customers;
 count 
-------
     2
(1 row)

\dt shop.*
           List of relations
 Schema |   Name    | Type  |  Owner   
--------+-----------+-------+----------
 shop   | customers | table | postgres
(1 row)

\d shop.customers
                        Table "shop.customers"
 Column |  Type  | Collation | Nullable |           Default            
--------+--------+-----------+----------+------------------------------
 id     | bigint |           | not null | generated always as identity
 name   | text   |           | not null | 
Indexes:
    "customers_pkey" PRIMARY KEY, btree (id)
```

### Walkthrough

- `INSERT … RETURNING *` returned the rows with numbers 1 and 2: the column `id` with `GENERATED ALWAYS AS IDENTITY` is filled by the server.
- `SELECT * FROM customers` gave `relation "customers" does not exist`: the search path `"$user", public` does not contain the schema `shop`. The table is in place and the name is incomplete; `SELECT * FROM shop.customers` works.
- `SET search_path = shop, public` added the schema to the path and the short name started to work. The setting lasts until the end of the session; for all new connections of a role it is spread by `ALTER ROLE … SET search_path` (checked by running).
- `\dt` and `\d` are `psql` commands: the list of tables of a schema and the description of a table with types, the `not null` constraint, the default value and the index of the primary key.

## When to use PostgreSQL

Suits: data with relationships and rules (orders, payments, accounting) when transactions and consistency matter, complex queries and extensibility (JSON, full-text search, geodata). Does not suit, take something else: a huge stream of simple writes and reads by key with horizontal scaling — key-value stores like [Redis](../../../redis/overview.en.md); analytics over billions of rows — column databases like [ClickHouse](../../../clickhouse/overview.en.md); text search with ranking — [OpenSearch](../../../opensearch/overview.en.md).

| Criterion | PostgreSQL | MySQL | SQLite | Redis |
|---|---|---|---|---|
| model | relational, extensible | relational | relational, embedded | key-value |
| server | a separate process | a separate process | a library in the application | a separate process |
| transactions | full, with isolation | full | full, one writer | limited |
| typical use | the main database of a service | web applications | local data, tests | a cache, queues |

Basic SQL of different DBMSs and dialects is covered by the [SQL track](../../../sql/overview.en.md).

## Try it yourself

1. Run `SELECT count(*) FROM customers` in a new connection after `SET search_path` in another. Will the table be found?
2. Run `ALTER ROLE postgres SET search_path = shop, public` and open a new connection. How does the answer change?
3. In which database will the table be if one connects to `postgres` and creates `shop.customers` there?

<details>
<summary>Answers</summary>

1. No: `SET` works only in its own session, in a new connection again `relation "customers" does not exist` (checked by running).
2. A new connection finds the table: the query returns `2` (checked). The setting is removed by `ALTER ROLE postgres RESET search_path`.
3. In the database `postgres`: this is another database of the cluster, the data of `learn` is not visible in it; a connection is always opened to exactly one database.

</details>

## Common beginner mistakes

- ❌ Treating a database and a schema as the same thing → ✅ a database contains schemas.
- ❌ Forgetting `;` and waiting for output → ✅ finish the command.
- ❌ Expecting a query in one database to see a table in another → ✅ connect to the right database, or keep the data in separate schemas of one database.
- ❌ Keeping data you need in a container without a volume → ✅ attach a volume.

## Summary

- A client (`psql`, an application driver) sends SQL to a server that owns the data files, checks privileges and executes queries.
- A cluster is one server with a port and a data directory; it has several databases, a database has schemas, a schema has tables.
- A connection is opened to one database; the full name of a table is `schema.table` and a short one is looked up by `search_path`.
- `RETURNING` returns inserted rows, `GENERATED ALWAYS AS IDENTITY` issues numbers and `PRIMARY KEY` guarantees uniqueness.
- `psql` commands with a backslash (`\dt`, `\d`) work only in the client.

**Next:** the table with customers is created but only the simplest queries select data from it so far. How to filter, sort and group rows — in [module 02](../02-sql-queries/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- Next module: [02 · SQL queries](../02-sql-queries/overview.en.md)

## Sources

- [PostgreSQL 17: architectural fundamentals](https://www.postgresql.org/docs/17/tutorial-arch.html)
- [PostgreSQL 17: managing databases](https://www.postgresql.org/docs/17/managing-databases.html)
- [PostgreSQL 17: psql](https://www.postgresql.org/docs/17/app-psql.html)
