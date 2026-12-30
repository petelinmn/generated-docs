---
title: "PostgreSQL"
lang: en
track: postgresql
kind: track
doc: overview
slug: postgresql
tags: [postgresql, sql, relational-database, transactions, indexes, ddl]
versions: "PostgreSQL 17+"
default_level: 4
status: verified
updated: 2026-12-29
---

# PostgreSQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PostgreSQL is an open-source object-relational database management system with SQL support, ACID transactions, and an extensive type system. The server stores data in tables, executes queries through a planner, checks integrity through constraints, and provides multiple transaction isolation levels.

PostgreSQL is suitable for OLTP applications, relational search, JSON documents, geospatial data, and analytics. This track starts with installation, SQL, and schema design, then covers queries, indexes, transactions, performance, and operations.

**Prerequisites:** SQL knowledge is not required; basic command-line reading and writing is sufficient.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Server | PostgreSQL 17 in Docker: `postgres:17-alpine` |
| Client | `psql`, run inside the container or as a local utility |
| Example language | SQL and Python 3.12+ with `psycopg` |
| Module code | at levels 5–6: `code/` with SQL examples, solutions, and pytest |
| Run SQL in the disposable server | `docker exec -i learn-postgres psql -U postgres -d learn < file.sql` |
| Run module tests | `uv run pytest` inside `code/` |

```bash
docker run -d --name learn-postgres \
  -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn \
  -p 5432:5432 postgres:17-alpine
docker exec -it learn-postgres psql -U postgres -d learn
```

> The `learn` password is only for a disposable local container. Do not publish the port or use these settings in production.

## Roadmap

The default detail level is **4** (theory and self-check).

### Part 1. Fundamentals

- [01 · PostgreSQL basics](modules/01-postgresql-basics/overview.en.md) — architecture, client/server, databases, schemas, tables, `psql`
- [02 · SQL queries](modules/02-sql-queries/overview.en.md) — `SELECT`, filtering, sorting, set-like row operations, aggregates
- [03 · Data modeling and DDL](modules/03-data-modeling-ddl/overview.en.md) — types, primary and foreign keys, constraints, DDL
- [04 · Joins and subqueries](modules/04-joins-and-subqueries/overview.en.md) — INNER, OUTER, CROSS, CTE, EXISTS

### Part 2. Advanced topics

- [05 · Indexes](modules/05-indexes/overview.en.md) — B-tree, Hash, GIN, GiST, BRIN, partial indexes
- [06 · Transactions](modules/06-transactions/overview.en.md) — ACID, isolation levels, locks, and MVCC
- [06a · MVCC and VACUUM](modules/06a-mvcc-and-vacuum/overview.en.md) — row versions, dead rows, autovacuum, HOT, freezing
- [07 · Views and functions](modules/07-views-functions/overview.en.md) — views, functions, triggers, procedural languages
- [08 · JSON and operators](modules/08-json-and-operators/overview.en.md) — `jsonb`, JSON indexes, operator classes
- [08a · Full-text search and extensions](modules/08a-full-text-search-and-extensions/overview.en.md) — `tsvector`, ranking, `pg_trgm`, `unaccent`, `citext`
- [09 · Performance and EXPLAIN](modules/09-performance-explain/overview.en.md) — query plans, statistics, VACUUM and ANALYZE

### Part 3. Expert topics

- [10 · Partitioning](modules/10-partitioning/overview.en.md) — declarative partitioning and inheritance
- [11 · Replication](modules/11-replication/overview.en.md) — streaming replication, WAL, logical replication
- [12 · Backups and recovery](modules/12-backups-and-recovery/overview.en.md) — pg_dump, pg_basebackup, PITR
- [13 · Security](modules/13-security/overview.en.md) — roles, privileges, RLS, SSL
- [14 · Operations and observability](modules/14-operations/overview.en.md) — configuration, logging, metrics, extensions

## Libraries and tools

- [psycopg](libraries/psycopg/overview.en.md) — PostgreSQL Python driver
- [SQLAlchemy](libraries/sqlalchemy/overview.en.md) — ORM and SQL toolkit
- [psql](tools/psql/overview.en.md) — interactive and batch SQL client
- [pg_dump](tools/pg-dump/overview.en.md) — logical backups
- [pgAdmin](tools/pgadmin/overview.en.md) — graphical administration

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Recipes

- [Pagination](recipes/pagination/overview.en.md) — keyset and offset pagination
- [Schema migrations](recipes/schema-migrations/overview.en.md) — safe changes and rollbacks
- [Transactional outbox](recipes/outbox/overview.en.md) — reliable event publication
- [Safe configuration](recipes/configuration/overview.en.md) — roles and connection strings

## Projects

- [Inventory service](projects/inventory-service/overview.en.md) — schema, queries, transactions, and backup

## Related tracks

- [Redis](../redis/overview.en.md) — a cache and fast structures in front of PostgreSQL
- [Python](../python/overview.en.md) — examples and clients
- [C# / .NET](../csharp/overview.en.md) — EF Core and databases
- [Kubernetes](../kubernetes/overview.en.md) — StatefulSets and operators
- [Linux](../linux/overview.en.md) — processes, networking, and diagnostics
- [ClickHouse](../clickhouse/overview.en.md) — a columnar DBMS for reports over large volumes
- [Database internals](../databases-internals/overview.en.md) — pages, WAL, MVCC, replication and sharding from the inside
- [Testing](../testing/overview.en.md)
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)

## Sources

- [PostgreSQL 17 documentation](https://www.postgresql.org/docs/17/index.html)
- [PostgreSQL tutorial](https://www.postgresql.org/docs/17/tutorial-sql.html)
- [PostgreSQL SQL commands](https://www.postgresql.org/docs/17/sql.html)
- [PostgreSQL EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
