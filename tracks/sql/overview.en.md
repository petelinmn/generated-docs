---
title: "SQL"
lang: en
track: sql
kind: track
doc: overview
slug: sql
tags: [sql, relational, query, joins, window-functions]
versions: "SQL:2023, PostgreSQL 17"
default_level: 4
status: draft
updated: 2026-12-15
---

# SQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

SQL is a declarative query language for relational databases: you describe what data you need and the database decides how to get it. This general track covers what is shared by all databases: the data model, joins, aggregation, window functions, indexes, transactions and schema design. Examples run on PostgreSQL, and differences from other databases are collected in a separate module.

**Prerequisites:** none; it helps to be able to run a container ([Docker](../docker/overview.en.md)).

## Environment

| What | Tool |
|---|---|
| Database for examples | PostgreSQL 17 in the `postgres:17-alpine` container |
| Client | `psql` or any client that supports PostgreSQL |
| Module code | levels 1–4 without `code/`; SQL inside the documents |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The relational model](modules/01-relational-model/overview.en.md) — tables, keys, `NULL` and three-valued logic, normalisation in brief
- [02 · SELECT](modules/02-select/overview.en.md) — selecting, filtering, sorting, pagination, expressions
- [03 · Joins](modules/03-joins/overview.en.md) — inner, outer, cross, self join, semi and anti joins, common mistakes
- [04 · Aggregation](modules/04-aggregation/overview.en.md) — `GROUP BY`, `HAVING`, `FILTER`, `DISTINCT`, `GROUPING SETS`
- [05 · Data modification](modules/05-data-modification/overview.en.md) — `INSERT`, `UPDATE`, `DELETE`, `MERGE`, `RETURNING`, upsert
- [06 · Schema and constraints](modules/06-ddl-and-constraints/overview.en.md) — data types, `CREATE` and `ALTER`, primary and foreign keys, `UNIQUE`, `CHECK`

### Part 2. Advanced topics

- [07 · Subqueries and CTEs](modules/07-subqueries-and-cte/overview.en.md) — correlated subqueries, `EXISTS`, `WITH`, recursive CTEs
- [08 · Window functions](modules/08-window-functions/overview.en.md) — `OVER`, `PARTITION BY`, ranking, frames, `LAG` and `LEAD`
- [09 · Set operations and conditionals](modules/09-set-operations-and-conditionals/overview.en.md) — `UNION`, `INTERSECT`, `EXCEPT`, `CASE`, `COALESCE`, `LATERAL`
- [10 · Indexes](modules/10-indexes/overview.en.md) — B-tree, composite, covering, partial; when they do not help
- [11 · Query plans](modules/11-query-plans/overview.en.md) — `EXPLAIN`, cost, statistics, optimisation techniques
- [12 · Transactions and isolation](modules/12-transactions-and-isolation/overview.en.md) — ACID, anomalies, isolation levels, locks

### Part 3. Expert topics

- [13 · Schema design](modules/13-schema-design/overview.en.md) — normal forms, denormalisation, hierarchies and temporal data
- [14 · Advanced queries](modules/14-advanced-queries/overview.en.md) — gaps and islands, top-N per group, pivot, graphs
- [15 · Dialects](modules/15-dialects/overview.en.md) — differences between PostgreSQL, SQL Server, MySQL and SQLite, portable SQL
- [16 · SQL in applications](modules/16-sql-in-applications/overview.en.md) — parameters, ORM vs SQL, migrations, N+1, security

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Related tracks

- [PostgreSQL](../postgresql/overview.en.md) — the server and its features
- [Oracle Database](../oracle/overview.en.md) — the Oracle server
- [PL/SQL](../plsql/overview.en.md) — the Oracle procedural language
- [Microsoft SQL Server](../mssql/overview.en.md) — T-SQL
- [ClickHouse](../clickhouse/overview.en.md) — SQL for analytics
- [Database internals](../databases-internals/overview.en.md) — how a database executes queries
- [Entity Framework Core](../entity-framework-core/overview.en.md) — an ORM on top of SQL
- [Application security](../application-security/overview.en.md) — SQL injection
- [Glossary](glossary.en.md) — short explanations of concepts used in the track
- [MongoDB](../mongodb/overview.en.md)

## Sources

- [PostgreSQL documentation: SQL language](https://www.postgresql.org/docs/current/sql.html)
- [PostgreSQL documentation: Performance tips](https://www.postgresql.org/docs/current/performance-tips.html)
